using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TempleAltarPuzzle : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private Texture2D photograph;
    [SerializeField] private Sprite incense;
    [SerializeField] private Shader visionShader;
    [SerializeField] private float blackoutDuration = 3f;
    [SerializeField] private float solvedDisplayTime = 2.2f;

    private enum Phase
    {
        Idle, Retry, Blackout, Turning, Reveal, Complete
    }

    private static readonly int SceneMode = Shader.PropertyToID("_SceneMode");
    private static readonly int Amount = Shader.PropertyToID("_Amount");
    private static readonly int Blackout = Shader.PropertyToID("_Blackout");
    private static readonly int Elapsed = Shader.PropertyToID("_Elapsed");
    private static readonly int PhotoAspect = Shader.PropertyToID("_PhotoAspect");
    private static readonly int RingAngles = Shader.PropertyToID("_RingAngles");
    private static readonly int RingRadii = Shader.PropertyToID("_RingRadii");
    private static readonly int ActiveRing = Shader.PropertyToID("_ActiveRing");
    private static readonly int RingProgress = Shader.PropertyToID("_RingProgress");
    private const float FullTurn = 360f;
    private const float PlantedIncenseScale = 1.7f;
    private static readonly float[] Radii = { .5f, .345f, .195f, 0f };
    private static readonly float[] StartingAngles = { -1.65f, 2.2f, -2.65f };
    private static readonly string[] RingNames = { "Outer ring", "Middle ring", "Inner circle" };
    private static readonly Color Parchment = new Color(.86f, .75f, .59f);

    private Phase phase;
    private System.Action onSolved;
    private bool previousCursorVisibility;
    private bool ownsCursor;
    private bool controlsLocked;
    private int activeRing;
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
    private readonly Image[] plantedIncense = new Image[3];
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
        photoVision.SetVector(RingRadii, new Vector4(Radii[0], Radii[1], Radii[2], Radii[3]));
        BuildPresentation();
    }

    public void BeginAtEntry(System.Action completed)
    {
        if (phase != Phase.Idle)
        {
            return;
        }

        onSolved = completed;
        BeginVision();
    }

    private void Update()
    {
        if (phase == Phase.Retry)
        {
            bool ready = player.canMove && Time.timeScale > 0f;
            prompt.gameObject.SetActive(ready);
            if (ready && Input.GetKeyDown(KeyCode.W))
            {
                BeginVision();
            }

            return;
        }

        if (phase == Phase.Blackout || phase == Phase.Turning)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                StopAllCoroutines();
                ClearPresentation();
                UnlockControls();
                phase = Phase.Retry;
                return;
            }
        }

        if (phase == Phase.Turning)
        {
            TrackPointer();
        }
    }

    private void BeginVision()
    {
        phase = Phase.Blackout;
        prompt.gameObject.SetActive(false);
        player.canMove = false;
        if (player.TryGetComponent(out Rigidbody2D body))
        {
            body.linearVelocity = Vector2.zero;
        }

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

        activeRing = 0;
        ResetRingGesture();
        elapsed = 0f;
        photoVision.SetFloat(Amount, 1f);
        photoVision.SetFloat(Elapsed, 0f);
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
        photoVision.SetFloat(Elapsed, elapsed);
        if (turn >= FullTurn - .001f)
        {
            StartCoroutine(PlantIncense(activeRing));
            activeRing++;
            if (activeRing == plantedIncense.Length)
            {
                phase = Phase.Reveal;
                StartCoroutine(ShowSolvedPhoto());
                return;
            }
            ResetRingGesture();
        }

        var angles = Vector4.zero;
        float progress = Mathf.Clamp01(turn / FullTurn);
        for (int i = activeRing; i < StartingAngles.Length; i++)
        {
            angles[i] = StartingAngles[i] * (i == activeRing ? 1f - progress : 1f);
        }

        photoVision.SetVector(RingAngles, angles);
        photoVision.SetFloat(ActiveRing, activeRing);
        photoVision.SetFloat(RingProgress, progress);
    }

    private void ReadRotation(Vector2 pointer, float diameter)
    {
        float radius = pointer.magnitude / diameter;
        float inner = Mathf.Max(.055f, Radii[activeRing + 1]);
        float outer = Radii[activeRing] + (activeRing == 0 ? .025f : 0f);
        if (radius >= inner && radius <= outer)
        {
            float angle = Mathf.Atan2(pointer.y, pointer.x) * Mathf.Rad2Deg;
            float change = Mathf.DeltaAngle(previousAngle, angle);
            if (hasAngle && Mathf.Abs(change) <= 60f)
            {
                float direction = Mathf.Sign(StartingAngles[activeRing]);
                turn = Mathf.Clamp(turn + change * direction, 0f, FullTurn);
            }
            previousAngle = angle;
            hasAngle = true;
        }
        else
        {
            hasAngle = false;
        }
    }

    private void ResetRingGesture()
    {
        turn = 0f;
        hasAngle = false;
        string direction = StartingAngles[activeRing] < 0f ? "clockwise" : "counterclockwise";
        instruction.text = $"{RingNames[activeRing]}: circle {direction} once ({activeRing + 1}/3)\nEsc to back out";
    }

    private IEnumerator PlantIncense(int index)
    {
        RectTransform stick = plantedIncense[index].rectTransform;
        var rest = new Vector2((index - 1f) * 26f * PlantedIncenseScale, 38f);
        var lifted = rest + Vector2.up * 52f;
        stick.anchoredPosition = lifted;
        stick.gameObject.SetActive(true);
        const float duration = .32f;
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            float progress = Mathf.Clamp01(time / duration);
            stick.anchoredPosition = Vector2.LerpUnclamped(lifted, rest, progress * progress);
            yield return null;
        }
        stick.anchoredPosition = rest;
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
        yield return new WaitForSecondsRealtime(1.15f);
        const float returnDuration = .4f;
        for (float time = 0f; time < returnDuration; time += Time.unscaledDeltaTime)
        {
            float opacity = 1f - time / returnDuration;
            screen.color = new Color(0f, 0f, 0f, opacity);
            foreach (var stick in plantedIncense)
            {
                stick.color = new Color(1f, 1f, 1f, opacity);
            }

            yield return null;
        }

        ClearPresentation();
        UnlockControls();
        phase = Phase.Complete;
        var completed = onSolved;
        onSolved = null;
        completed?.Invoke();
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
        float incenseAspect = incense.rect.height / incense.rect.width;
        float stickAngle = 90f - Mathf.Atan2(.82f * incenseAspect, .62f) * Mathf.Rad2Deg;
        for (int i = 0; i < plantedIncense.Length; i++)
        {
            var stick = AddGraphic<Image>("Planted Incense " + (i + 1), new Vector2(.5f, 0f));
            stick.sprite = incense;
            stick.rectTransform.pivot = new Vector2(.19f, .10f);
            float width = 143f * PlantedIncenseScale;
            stick.rectTransform.sizeDelta = new Vector2(width, width * incenseAspect);
            stick.rectTransform.localRotation = Quaternion.Euler(0f, 0f, stickAngle);
            plantedIncense[i] = stick;
        }
        incenseCursor = AddGraphic<Image>("Incense Cursor", new Vector2(.5f, .5f));
        incenseCursor.sprite = incense;

        incenseCursor.rectTransform.pivot = new Vector2(.81f, .92f);
        incenseCursor.rectTransform.sizeDelta = new Vector2(130f, 130f * incense.rect.height / incense.rect.width);

        prompt = AddLabel("Altar Prompt", "Press W to return to the vision", 100f);
        instruction = AddLabel("Rotation Instructions", "", 55f);
        instruction.rectTransform.anchorMin = instruction.rectTransform.anchorMax = new Vector2(.5f, 1f);
        instruction.rectTransform.anchoredPosition = new Vector2(0f, -48f);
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
        if (!ownsCursor)
        {
            return;
        }

        Cursor.visible = previousCursorVisibility;
        ownsCursor = false;
    }

    private void ReleaseCapture()
    {
        if (capture == null)
        {
            return;
        }

        if (sceneCamera != null && sceneCamera.targetTexture == capture)
        {
            sceneCamera.targetTexture = priorTarget;
        }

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
        foreach (var stick in plantedIncense)
        {
            stick.gameObject.SetActive(false);
            stick.color = Color.white;
        }
        prompt.gameObject.SetActive(false);
        instruction.gameObject.SetActive(false);
    }

    private void UnlockControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
        if (player != null)
        {
            player.canMove = true;
        }

        for (int i = 0; i < menus.Length; i++)
        {
            if (menus[i] != null)
            {
                menus[i].enabled = uiStates[i];
            }
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (screen != null)
        {
            ClearPresentation();
        }

        UnlockControls();
        phase = Phase.Idle;
        onSolved = null;
    }

    private void OnDestroy()
    {
        Destroy(sceneVision);
        Destroy(photoVision);
    }
}
