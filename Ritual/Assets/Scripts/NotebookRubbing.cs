using TMPro;
using UnityEngine;

public sealed class NotebookRubbing : MonoBehaviour
{
    [SerializeField] private Texture2D pencilCursor;
    [SerializeField, Min(1f)] private float brushRadius = 24f;

    private bool[] revealed;
    private bool hasPreviousPoint;
    private Vector2 previousPoint;
    private bool cursorWasVisible;
    private CursorLockMode previousLock;
    private TextMeshProUGUI notebookText;
    private Canvas canvas;
    private bool cursorChanged;

    private void OnEnable()
    {
        // Resolve the actual page text each time the existing panel opens.
        var textObject = transform.Find("Notebook Text");
        if (textObject == null || !textObject.TryGetComponent(out notebookText))
        {
            Debug.LogError("Notebook Panel requires a Notebook Text child with TextMeshProUGUI.", this);
            return;
        }

        canvas = GetComponentInParent<Canvas>();
        notebookText.OnPreRenderText += HideUnrevealedLetters;
        notebookText.ForceMeshUpdate();
        cursorWasVisible = Cursor.visible;
        previousLock = Cursor.lockState;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Cursor.SetCursor(pencilCursor, new Vector2(2, 29), CursorMode.Auto);
        cursorChanged = true;
    }

    private void OnDisable()
    {
        if (notebookText != null)
            notebookText.OnPreRenderText -= HideUnrevealedLetters;
        hasPreviousPoint = false;
        if (!cursorChanged)
            return;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.lockState = previousLock;
        Cursor.visible = cursorWasVisible;
        cursorChanged = false;
    }

    private void Update()
    {
        if (canvas == null || notebookText == null || revealed == null)
            return;

        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 point = Input.mousePosition;
        var page = (RectTransform)transform;
        if (!Input.GetMouseButton(0) ||
            !RectTransformUtility.RectangleContainsScreenPoint(page, point, camera))
        {
            hasPreviousPoint = false;
            return;
        }

        Vector2 start = hasPreviousPoint ? previousPoint : point;
        Vector2 stroke = point - start;
        float strokeLengthSquared = stroke.sqrMagnitude;
        float radiusSquared = Mathf.Pow(brushRadius * canvas.scaleFactor, 2);
        var info = notebookText.textInfo;
        bool changed = false;
        for (int i = 0; i < info.characterCount; i++)
        {
            var glyph = info.characterInfo[i];
            if (!glyph.isVisible || revealed[i])
                continue;

            Vector3 localCenter = (glyph.bottomLeft + glyph.topRight) * .5f;
            Vector2 center = RectTransformUtility.WorldToScreenPoint(camera, notebookText.transform.TransformPoint(localCenter));
            float distanceAlongStroke = strokeLengthSquared > 0f
                ? Mathf.Clamp01(Vector2.Dot(center - start, stroke) / strokeLengthSquared)
                : 0f;
            if ((center - (start + stroke * distanceAlongStroke)).sqrMagnitude > radiusSquared)
                continue;

            revealed[i] = true;
            changed = true;
        }

        if (changed)
            notebookText.ForceMeshUpdate();
        previousPoint = point;
        hasPreviousPoint = true;
    }

    private void HideUnrevealedLetters(TMP_TextInfo info)
    {
        if (revealed == null || revealed.Length != info.characterCount)
            revealed = new bool[info.characterCount];

        for (int i = 0; i < info.characterCount; i++)
        {
            var glyph = info.characterInfo[i];
            if (!glyph.isVisible || revealed[i])
                continue;

            var colors = info.meshInfo[glyph.materialReferenceIndex].colors32;
            for (int vertex = glyph.vertexIndex; vertex < glyph.vertexIndex + 4; vertex++)
                colors[vertex].a = 0;
        }
    }
}
