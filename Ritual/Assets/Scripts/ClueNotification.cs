using UnityEngine;

public class ClueNotification : MonoBehaviour
{
    [SerializeField] private GameObject messagePanel;

    private static ClueNotification instance;
    private RectTransform clueButton;
    private Canvas buttonCanvas;
    private readonly Vector3[] buttonCorners = new Vector3[4];

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void LateUpdate()
    {
        if (messagePanel.activeSelf)
        {
            PositionMessage();
        }
    }

    public static void Show(RectTransform button)
    {
        if (instance == null)
        {
            instance = Instantiate(Resources.Load<ClueNotification>("ClueNotification"));
        }

        instance.clueButton = button;
        instance.buttonCanvas = button.GetComponentInParent<Canvas>();
        instance.messagePanel.SetActive(true);
        instance.PositionMessage();
    }

    public static void Hide()
    {
        if (instance == null)
        {
            return;
        }

        instance.messagePanel.SetActive(false);
    }

    private void PositionMessage()
    {
        if (clueButton == null || buttonCanvas == null)
        {
            return;
        }

        clueButton.GetWorldCorners(buttonCorners);
        Camera camera = buttonCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : buttonCanvas.worldCamera;
        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(camera, buttonCorners[0]);
        RectTransform canvasRect = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 position);
        ((RectTransform)messagePanel.transform).anchoredPosition = new Vector2(24f, position.y - canvasRect.rect.yMax - 12f);
    }
}
