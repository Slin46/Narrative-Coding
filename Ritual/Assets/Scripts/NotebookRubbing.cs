using UnityEngine;
using UnityEngine.UI;

public sealed class NotebookRubbing : MonoBehaviour
{
    [SerializeField] private Image pencil;
    [SerializeField] private Image leftPageInk;
    [SerializeField] private Image rightPageInk;
    [SerializeField] private Shader revealShader;
    [SerializeField, Min(1f)] private float brushRadius = 24f;

    private const int MaskWidth = 384;
    private const int MaskHeight = 216;
    private const float ArtworkWidth = 1920f;

    private RectTransform page;
    private Camera uiCamera;
    private Texture2D revealMask;
    private Material inkMaterial;
    private Color32[] maskPixels;
    private Vector2 previousPoint;
    private bool hasPreviousPoint;
    private bool cursorWasVisible;
    private CursorLockMode previousLock;
    private bool ownsCursor;
    private int revealedPixels;

    public bool IsRevealed
    {
        get;
        private set;
    }
    public event System.Action Revealed;

    private void OnEnable()
    {
        if (revealMask == null)
        {
            page = (RectTransform)transform;
            Canvas canvas = GetComponentInParent<Canvas>();
            uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            revealMask = new Texture2D(MaskWidth, MaskHeight, TextureFormat.RGBA32, false, true)
            {
                name = "Notebook reveal mask",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            maskPixels = new Color32[MaskWidth * MaskHeight];
            UploadMask();

            inkMaterial = new Material(revealShader);
            inkMaterial.SetTexture("_RevealMask", revealMask);
            leftPageInk.material = inkMaterial;
            rightPageInk.material = inkMaterial;
        }

        cursorWasVisible = Cursor.visible;
        previousLock = Cursor.lockState;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
        ownsCursor = true;
        pencil.gameObject.SetActive(true);
        MovePencil(out _);
    }

    private void OnDisable()
    {
        hasPreviousPoint = false;
        pencil.gameObject.SetActive(false);
        if (!ownsCursor)
        {
            return;
        }

        Cursor.lockState = previousLock;
        Cursor.visible = cursorWasVisible;
        ownsCursor = false;
    }

    private void OnDestroy()
    {
        Destroy(inkMaterial);
        Destroy(revealMask);
    }

    private void OnApplicationFocus(bool focused)
    {
        hasPreviousPoint = false;
    }

    private void Update()
    {
        if (!MovePencil(out Vector2 localPoint) || !Application.isFocused || !Input.GetMouseButton(0))
        {
            hasPreviousPoint = false;
            return;
        }

        Rect rect = page.rect;
        Vector2 uv = Rect.PointToNormalized(rect, localPoint);

        if (!rect.Contains(localPoint) || uv.x < 0.21f || uv.x > 0.83f || uv.y < 0.19f || uv.y > 0.90f)
        {
            hasPreviousPoint = false;
            return;
        }

        Vector2 point = new Vector2(uv.x * MaskWidth, uv.y * MaskHeight);
        if (hasPreviousPoint && (point - previousPoint).sqrMagnitude > 0f)
        {
            RevealStroke(previousPoint, point);
        }

        previousPoint = point;
        hasPreviousPoint = true;
    }

    private bool MovePencil(out Vector2 localPoint)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(page, Input.mousePosition, uiCamera, out localPoint))
        {
            return false;
        }

        pencil.rectTransform.localPosition = localPoint;
        return true;
    }

    private void RevealStroke(Vector2 start, Vector2 end)
    {
        float radius = brushRadius * MaskWidth / ArtworkWidth;
        float radiusSquared = radius * radius;
        Vector2 stroke = end - start;
        float strokeLengthSquared = stroke.sqrMagnitude;
        int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(start.x, end.x) - radius));
        int maxX = Mathf.Min(MaskWidth - 1, Mathf.CeilToInt(Mathf.Max(start.x, end.x) + radius));
        int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(start.y, end.y) - radius));
        int maxY = Mathf.Min(MaskHeight - 1, Mathf.CeilToInt(Mathf.Max(start.y, end.y) + radius));

        bool changed = false;
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int index = y * MaskWidth + x;
                if (maskPixels[index].a == 255)
                {
                    continue;
                }

                Vector2 pixel = new Vector2(x + 0.5f, y + 0.5f);
                float alongStroke = Mathf.Clamp01(Vector2.Dot(pixel - start, stroke) / strokeLengthSquared);
                if ((pixel - (start + stroke * alongStroke)).sqrMagnitude <= radiusSquared)
                {
                    maskPixels[index].a = 255;
                    revealedPixels++;
                    changed = true;
                }
            }
        }

        if (changed)
        {
            UploadMask();
        }

        if (!IsRevealed && revealedPixels >= MaskWidth * MaskHeight * 0.62f * 0.71f * 0.65f)
        {
            RevealAll();
        }
    }

    public void RevealAll()
    {
        if (IsRevealed || maskPixels == null)
        {
            return;
        }

        for (int i = 0; i < maskPixels.Length; i++)
        {
            maskPixels[i].a = 255;
        }

        UploadMask();
        IsRevealed = true;
        Revealed?.Invoke();
    }

    private void UploadMask()
    {
        revealMask.SetPixels32(maskPixels);
        revealMask.Apply(false);
    }
}
