using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TempleAltarPuzzle : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private EntityEndingController ending;
    [SerializeField] private Texture2D photograph;
    [SerializeField] private Sprite incense;
    [SerializeField] private Shader visionShader;
    [SerializeField] private float blackoutDuration = 3f;
    [SerializeField] private float solvedDisplayTime = 2.2f;

    private enum Phase { Exploring, Blackout, Turning, Reveal, Dialogue }

    private static readonly int SceneMode = Shader.PropertyToID("_SceneMode");
    private static readonly int Amount = Shader.PropertyToID("_Amount");
    private static readonly int Blackout = Shader.PropertyToID("_Blackout");
    private static readonly int Elapsed = Shader.PropertyToID("_Elapsed");
    private static readonly int PhotoAspect = Shader.PropertyToID("_PhotoAspect");
    private static readonly int Spin = Shader.PropertyToID("_Spin");
    private const float FullTurn = 360f;
    private static readonly Color Parchment = new Color(.86f, .75f, .59f);

    private Phase phase;
    private bool playerNearby;
    private bool previousCursorVisibility;
    private bool ownsCursor;
    private bool controlsLocked;
    private float turn;
    private float previousAngle;
    private bool hasAngle;
    private float elapsed;
    private RenderTexture capture;
    private RenderTexture priorTarget;
    private Material sceneVision;
    private Material photoVision;
    private RectTransform canvas;
    private RawImage screen;
    private RawImage artwork;
    private Image incenseCursor;
    private TMP_Text prompt;
    private TMP_Text instruction;
    private bool[] uiStates;
    private Behaviour[] menus;

    private void Awake()
    {
        sceneVision = new Material(visionShader);
        sceneVision.SetFloat(SceneMode, 1f);
        photoVision = new Material(visionShader);
        photoVision.SetFloat(PhotoAspect, (float)photograph.width / photograph.height);
        BuildPresentation();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player.gameObject) playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == player.gameObject) playerNearby = false;
    }

    private void Update()
    {
        if (phase == Phase.Exploring)
        {
            bool ready = playerNearby && player.canMove && Time.timeScale > 0f;
            prompt.gameObject.SetActive(ready);
            if (ready && Input.GetKeyDown(KeyCode.W)) BeginVision();
            return;
        }

        if (phase == Phase.Blackout || phase == Phase.Turning)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                StopAllCoroutines();
                ClearPresentation();
                UnlockControls();
                phase = Phase.Exploring;
                return;
            }
        }

        if (phase == Phase.Turning) TrackPointer();
    }

    private void BeginVision()
    {
        phase = Phase.Blackout;
        prompt.gameObject.SetActive(false);
        player.canMove = false;
        if (player.TryGetComponent(out Rigidbody2D body)) body.linearVelocity = Vector2.zero;
        controlsLocked = true;

        var pauseMenus = FindObjectsByType<PauseMenuController>(FindObjectsInactive.Exclude);
        var clueBoards = FindObjectsByType<ClueBoardUI>(FindObjectsInactive.Exclude);
        menus = new Behaviour[pauseMenus.Length + clueBoards.Length];
        pauseMenus.CopyTo(menus, 0);
        clueBoards.CopyTo(menus, pauseMenus.Length);
        uiStates = new bool[menus.Length];
        for (int i = 0; i < menus.Length; i++)
        {
            uiStates[i] = menus[i].enabled;
            menus[i].enabled = false;
        }

        float captureScale = Mathf.Min(1f, 1600f / Mathf.Max(Screen.width, Screen.height));
        capture = new RenderTexture(Mathf.Max(1, Mathf.RoundToInt(Screen.width * captureScale)),
            Mathf.Max(1, Mathf.RoundToInt(Screen.height * captureScale)), 24);
        capture.Create();
        priorTarget = sceneCamera.targetTexture;
        sceneCamera.targetTexture = capture;
        screen.texture = capture;
        screen.material = sceneVision;
        screen.color = Color.white;
        sceneVision.SetFloat(Amount, 0f);
        sceneVision.SetFloat(Blackout, 0f);
        screen.gameObject.SetActive(true);
        StartCoroutine(FadeIntoPuzzle());
    }

    private IEnumerator FadeIntoPuzzle()
    {
        float duration = Mathf.Max(.01f, blackoutDuration);
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            float progress = Mathf.Clamp01(time / duration);
            sceneVision.SetFloat(Amount, progress);
            sceneVision.SetFloat(Blackout, Mathf.SmoothStep(0f, 1f, progress));
            sceneVision.SetFloat(Elapsed, time);
            yield return null;
        }

        ReleaseCapture();
        screen.texture = Texture2D.whiteTexture;
        screen.material = null;
        screen.color = Color.black;
        yield return new WaitForSecondsRealtime(.18f);

        turn = 0f;
        hasAngle = false;
        elapsed = 0f;
        photoVision.SetFloat(Amount, 1f);
        photoVision.SetFloat(Elapsed, 0f);
        photoVision.SetFloat(Spin, 0f);
        artwork.material = photoVision;
        artwork.color = Color.white;
        artwork.gameObject.SetActive(true);
        instruction.gameObject.SetActive(true);
        previousCursorVisibility = Cursor.visible;
        ownsCursor = true;
        Cursor.visible = false;
        phase = Phase.Turning;
        TrackPointer();
        incenseCursor.gameObject.SetActive(true);
    }

    private void TrackPointer()
    {
        elapsed += Time.unscaledDeltaTime;
        float diameter = Mathf.Min(canvas.rect.height * .71f, canvas.rect.width * .84f);
        artwork.rectTransform.sizeDelta = new Vector2(diameter, diameter);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, Input.mousePosition, null, out var pointer);
        incenseCursor.rectTransform.anchoredPosition = pointer;

        ReadRotation(pointer, diameter);
        float remaining = 1f - Mathf.Clamp01(Mathf.Abs(turn) / FullTurn);
        photoVision.SetFloat(Amount, remaining);
        photoVision.SetFloat(Elapsed, elapsed);
        photoVision.SetFloat(Spin, turn * Mathf.Deg2Rad);
        if (remaining <= 0f)
        {
            phase = Phase.Reveal;
            StartCoroutine(ShowSolvedPhoto());
        }
    }

    private void ReadRotation(Vector2 pointer, float diameter)
    {
        float radius = pointer.magnitude / diameter;
        if (radius >= .20f && radius <= .62f)
        {
            float angle = Mathf.Atan2(pointer.y, pointer.x) * Mathf.Rad2Deg;
            float change = Mathf.DeltaAngle(previousAngle, angle);
            if (hasAngle && Mathf.Abs(change) <= 60f) turn += change;
            previousAngle = angle;
            hasAngle = true;
        }
        else
        {
            hasAngle = false;
        }
    }

    private IEnumerator ShowSolvedPhoto()
    {
        instruction.gameObject.SetActive(false);
        RestoreCursor();
        incenseCursor.gameObject.SetActive(false);
        artwork.material = null;
        float aspect = (float)photograph.width / photograph.height;
        float height = Mathf.Min(canvas.rect.height * .86f, canvas.rect.width * .94f / aspect);
        artwork.rectTransform.sizeDelta = new Vector2(height * aspect, height);
        yield return new WaitForSecondsRealtime(solvedDisplayTime);

        artwork.gameObject.SetActive(false);
        const float returnDuration = .4f;
        for (float time = 0f; time < returnDuration; time += Time.unscaledDeltaTime)
        {
            screen.color = new Color(0f, 0f, 0f, 1f - time / returnDuration);
            yield return null;
        }

        ClearPresentation();
        phase = Phase.Dialogue;
        ending.BeginEncounter();
    }

    private void BuildPresentation()
    {
        var overlay = new GameObject("Altar Vision Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        overlay.transform.SetParent(transform, false);
        var display = overlay.GetComponent<Canvas>();
        display.renderMode = RenderMode.ScreenSpaceOverlay;
        display.sortingOrder = 200;
        var scaler = overlay.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvas = overlay.GetComponent<RectTransform>();

        screen = AddGraphic<RawImage>("Vision Blackout", new Vector2(.5f, .5f));
        screen.rectTransform.anchorMin = Vector2.zero;
        screen.rectTransform.anchorMax = Vector2.one;
        screen.rectTransform.sizeDelta = Vector2.zero;
        screen.raycastTarget = true;
        artwork = AddGraphic<RawImage>("Altar Photograph", new Vector2(.5f, .5f));
        artwork.texture = photograph;
        incenseCursor = AddGraphic<Image>("Incense Cursor", new Vector2(.5f, .5f));
        incenseCursor.sprite = incense;
        // The ember in the incense sprite is the pointer tip.
        incenseCursor.rectTransform.pivot = new Vector2(.81f, .92f);
        incenseCursor.rectTransform.sizeDelta = new Vector2(130f, 130f * incense.rect.height / incense.rect.width);

        prompt = AddLabel("Altar Prompt", "Press W to look at the altar", 100f);
        instruction = AddLabel("Rotation Instructions",
            "Circle the image clockwise or counterclockwise  •  Esc to back out", 55f);
        ClearPresentation();
    }

    private T AddGraphic<T>(string objectName, Vector2 anchor) where T : Graphic
    {
        var item = new GameObject(objectName, typeof(RectTransform));
        var rect = (RectTransform)item.transform;
        rect.SetParent(canvas, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        var graphic = item.AddComponent<T>();
        graphic.raycastTarget = false;
        return graphic;
    }

    private TMP_Text AddLabel(string objectName, string text, float bottom)
    {
        var label = AddGraphic<TextMeshProUGUI>(objectName, new Vector2(.5f, 0f));
        label.rectTransform.anchoredPosition = new Vector2(0f, bottom);
        label.rectTransform.sizeDelta = new Vector2(720f, 62f);
        label.text = text;
        label.fontSize = 23f;
        label.color = Parchment;
        label.alignment = TextAlignmentOptions.Center;
        return label;
    }

    private void RestoreCursor()
    {
        if (!ownsCursor) return;
        Cursor.visible = previousCursorVisibility;
        ownsCursor = false;
    }

    private void ReleaseCapture()
    {
        if (capture == null) return;
        if (sceneCamera != null && sceneCamera.targetTexture == capture) sceneCamera.targetTexture = priorTarget;
        capture.Release();
        Destroy(capture);
        capture = null;
    }

    private void ClearPresentation()
    {
        ReleaseCapture();
        RestoreCursor();
        screen.gameObject.SetActive(false);
        artwork.gameObject.SetActive(false);
        incenseCursor.gameObject.SetActive(false);
        prompt.gameObject.SetActive(false);
        instruction.gameObject.SetActive(false);
    }

    private void UnlockControls()
    {
        if (!controlsLocked) return;
        controlsLocked = false;
        if (player != null) player.canMove = true;
        for (int i = 0; i < menus.Length; i++)
        {
            if (menus[i] != null) menus[i].enabled = uiStates[i];
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (screen != null) ClearPresentation();
        UnlockControls();
        phase = Phase.Exploring;
    }

    private void OnDestroy()
    {
        Destroy(sceneVision);
        Destroy(photoVision);
    }
}
