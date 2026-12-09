using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class AshcanTrigger : MonoBehaviour
{
    [SerializeField] private Canvas panel;
    [SerializeField] private Image background;
    [SerializeField] private Image ashcan;
    [SerializeField] private Sprite info;
    [SerializeField] private Material glowTemplate;
    [SerializeField] private TMP_Text monologue;
    [SerializeField] private TMP_Text hint;

    private const string ExamineHint = "Click the pinned record to inspect it  •  Esc to close";
    private PlayerMovement player;
    private PauseMenuController pauseMenu;
    private ClueBoardUI clueBoard;
    private Collider2D activeCollider;
    private Collider2D dismissedCollider;
    private GameObject detailView;
    private RectTransform detailPaper;
    private ButtonGlow hoverGlow;
    private Material glowMaterial;
    private bool hasShown;

    private void Awake()
    {
        if (panel == null || ashcan == null || info == null || glowTemplate == null ||
            background == null || monologue == null || hint == null)
        {
            Debug.LogError("Assign the ashcan panel, record, glow and text references.", this);
            enabled = false;
            return;
        }
        if (!panel.TryGetComponent<GraphicRaycaster>(out _))
        {
            panel.gameObject.AddComponent<GraphicRaycaster>();
        }

        background.raycastTarget = true;
        BuildInspection();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || player != null || hasShown || other == dismissedCollider ||
            !other.CompareTag("Player") ||
            !other.TryGetComponent(out PlayerMovement movement) || !movement.canMove)
        {
            return;
        }

        player = movement;
        activeCollider = other;
        player.canMove = false;
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        }

        pauseMenu = FindAnyObjectByType<PauseMenuController>();
        if (pauseMenu != null && pauseMenu.enabled)
        {
            pauseMenu.enabled = false;
        }
        else
        {
            pauseMenu = null;
        }

        clueBoard = FindAnyObjectByType<ClueBoardUI>();
        if (clueBoard != null && clueBoard.enabled)
        {
            clueBoard.enabled = false;
        }
        else
        {
            clueBoard = null;
        }

        ResetInspection();
        panel.gameObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == dismissedCollider)
        {
            dismissedCollider = null;
        }
    }

    private void LateUpdate()
    {
        if (player != null && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    private void BuildInspection()
    {
        RectTransform urn = ashcan.rectTransform;
        urn.anchorMin = urn.anchorMax = new Vector2(.5f, .5f);
        urn.anchoredPosition = new Vector2(0f, 35f);
        urn.sizeDelta = new Vector2(510f * ashcan.sprite.rect.width / ashcan.sprite.rect.height, 510f);

        float aspect = info.rect.width / info.rect.height;
        const float noteHeight = 212f;
        var note = AddImage("Pinned Offering Record", urn, info, new Vector2(44f, -138f),
            new Vector2(noteHeight * aspect, noteHeight));
        note.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -7f);
        note.raycastTarget = true;
        var shadow = note.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(.07f, .035f, .02f, .82f);
        shadow.effectDistance = new Vector2(5f, -6f);
        var button = note.gameObject.AddComponent<Button>();
        button.targetGraphic = note;
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(OpenRecord);

        var halo = CreateRect("Record Hover Glow", note.rectTransform, Vector2.zero, note.rectTransform.sizeDelta * 1.22f)
            .gameObject.AddComponent<RawImage>();
        halo.texture = info.texture;
        halo.color = new Color(1f, .75f, .37f, 0f);
        halo.raycastTarget = false;
        halo.rectTransform.SetAsFirstSibling();
        glowMaterial = new Material(glowTemplate);
        glowMaterial.SetVector("_SpriteRect", new Vector4(0f, 0f, 1f, 1f));
        glowMaterial.SetVector("_Expansion", new Vector4(1.22f, 1.22f, 0f, 0f));
        halo.material = glowMaterial;
        hoverGlow = note.gameObject.AddComponent<ButtonGlow>();
        hoverGlow.sourceButton = button;
        hoverGlow.glowImage = halo;
        hoverGlow.glowOpacity = .68f;
        hoverGlow.glowEnabled = false;

        var events = note.gameObject.AddComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => hoverGlow.glowEnabled = true);
        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => hoverGlow.glowEnabled = false);
        events.triggers.Add(enter);
        events.triggers.Add(exit);

        var pin = AddImage("Pin", note.rectTransform, null, new Vector2(1f, noteHeight * .443f), new Vector2(8f, 7f));
        pin.color = new Color(.28f, .18f, .10f);
        pin.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 24f);
        AddImage("Pin Highlight", pin.rectTransform, null, new Vector2(-1f, 1.5f), new Vector2(4f, 2f)).color =
            new Color(.67f, .48f, .27f);

        var shade = AddImage("Record Detail", (RectTransform)panel.transform, null, Vector2.zero, Vector2.zero);
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        shade.color = new Color(.027f, .02f, .017f, .88f);
        shade.raycastTarget = true;
        detailView = shade.gameObject;
        detailPaper = AddImage("Full Offering Record", shade.rectTransform, info, new Vector2(0f, 35f),
            new Vector2(480f * aspect, 480f)).rectTransform;

        monologue.transform.SetAsLastSibling();
        monologue.fontSize = 25f;
        hint.transform.SetAsLastSibling();
        ResetInspection();
    }

    private void OpenRecord()
    {
        if (player == null || detailView.activeSelf)
        {
            return;
        }

        GameAudio.PlayUI();
        hasShown = true;
        hoverGlow.glowEnabled = false;
        detailView.SetActive(true);
        StartCoroutine(ZoomRecord());
        monologue.text = "<i>Lin</i>\nWait... isn't this my personal information? Have they been watching me all along?!";
        monologue.gameObject.SetActive(true);
        hint.text = "Esc to close";
    }

    private IEnumerator ZoomRecord()
    {
        const float duration = .23f;
        for (float elapsed = 0f; elapsed < duration && detailView.activeSelf; elapsed += Time.unscaledDeltaTime)
        {
            float scale = Mathf.SmoothStep(.86f, 1f, elapsed / duration);
            detailPaper.localScale = Vector3.one * scale;
            yield return null;
        }
        detailPaper.localScale = Vector3.one;
    }

    private void ResetInspection()
    {
        hoverGlow.glowEnabled = false;
        detailView.SetActive(false);
        monologue.gameObject.SetActive(false);
        hint.text = ExamineHint;
    }

    private static Image AddImage(string name, RectTransform parent, Sprite sprite, Vector2 position, Vector2 size)
    {
        var image = CreateRect(name, parent, position, size).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform CreateRect(string name, RectTransform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private void OnDisable()
    {
        ClosePanel();
    }

    private void ClosePanel()
    {
        if (activeCollider != null)
        {
            dismissedCollider = activeCollider;
        }

        activeCollider = null;
        if (panel != null)
        {
            panel.gameObject.SetActive(false);
        }

        if (player != null)
        {
            player.canMove = true;
        }

        if (pauseMenu != null)
        {
            pauseMenu.enabled = true;
        }

        if (clueBoard != null)
        {
            clueBoard.enabled = true;
        }

        player = null;
        pauseMenu = null;
        clueBoard = null;
    }

    private void OnDestroy()
    {
        if (glowMaterial != null)
        {
            Destroy(glowMaterial);
        }
    }
}
