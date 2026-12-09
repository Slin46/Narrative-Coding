using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

/// <summary>
/// Adds Ritual's speaker styling to the existing Yarn presenters in every scene.
/// Yarn still owns text, typewriting, input, choices and dialogue cancellation.
/// </summary>
[DisallowMultipleComponent]
public sealed class DialogueSpeakerStyle : DialoguePresenterBase
{
    public static readonly Color TextColor = Hex("2D2925");
    private static readonly Color NameTextColor = Hex("FFF8E9");

    private LinePresenter linePresenter;
    private RectTransform panel;
    private Image background;
    private Image nameBox;
    private TMP_Text nameText;
    private string currentText = "";
    private float measuredWidth = -1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Subscribe()
    {
        SceneManager.sceneLoaded -= StyleScene;
        SceneManager.sceneLoaded += StyleScene;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StyleInitialScene()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            StyleScene(SceneManager.GetSceneAt(i), LoadSceneMode.Additive);
    }

    private static void StyleScene(Scene scene, LoadSceneMode mode)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (DialogueRunner runner in root.GetComponentsInChildren<DialogueRunner>(true))
                Install(runner);
    }

    public static void Install(DialogueRunner runner)
    {
        var presenters = new List<DialoguePresenterBase>(runner.DialoguePresenters);
        var styles = new List<DialoguePresenterBase>();
        foreach (DialoguePresenterBase presenter in presenters)
        {
            if (presenter is LinePresenter line && line.lineText != null && line.canvasGroup != null)
            {
                var style = line.GetComponent<DialogueSpeakerStyle>();
                if (style == null) style = line.gameObject.AddComponent<DialogueSpeakerStyle>();
                style.Configure(line);
                if (!presenters.Contains(style)) styles.Add(style);
            }
            else if (presenter is OptionsPresenter options)
            {
                var style = options.GetComponent<DialogueOptionsStyle>();
                if (style == null) style = options.gameObject.AddComponent<DialogueOptionsStyle>();
                style.Configure(options);
                if (!presenters.Contains(style)) styles.Add(style);
            }
        }

        // Set color and side before Yarn starts fading in the corresponding line.
        styles.AddRange(presenters);
        runner.DialoguePresenters = styles;
    }

    private void Configure(LinePresenter presenter)
    {
        if (linePresenter != null) return;
        linePresenter = presenter;
        panel = (RectTransform)presenter.canvasGroup.transform;
        Canvas canvas = panel.GetComponentInParent<Canvas>();
        // Above the camera HUD (0), below the pause/clue overlay (10).
        if (canvas != null) canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, 5);
        foreach (LayoutGroup layout in panel.GetComponents<LayoutGroup>()) layout.enabled = false;
        foreach (ContentSizeFitter fitter in panel.GetComponents<ContentSizeFitter>()) fitter.enabled = false;
        PositionPanel(panel);

        background = StyleBackground(panel);
        nameBox = CreateNameBox(panel, presenter.lineText.font, out nameText);
        if (presenter.characterNameText != null) presenter.characterNameText.gameObject.SetActive(false);
        presenter.characterNameText = nameText;
        presenter.characterNameContainer = nameBox.gameObject;
        presenter.showCharacterNameInLine = false;

        TMP_Text body = presenter.lineText;
        StyleText(body, 34);
        body.canvasRenderer.SetColor(Color.white);
        body.alignment = TextAlignmentOptions.TopLeft;
        Stretch(body.rectTransform, Vector2.zero, Vector2.one,
            new Vector2(38, 52), new Vector2(-38, -30));

        // Restyle Yarn's existing button; its handler and onClick listeners stay untouched.
        Button next = panel.GetComponentInChildren<Button>(true);
        if (next != null)
        {
            var holder = next.transform.parent as RectTransform;
            if (holder != null && holder != panel)
                Stretch(holder, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var rect = (RectTransform)next.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(-26, 14);
            rect.sizeDelta = new Vector2(48, 36);
            if (next.targetGraphic is Image buttonImage)
            {
                buttonImage.sprite = null;
                buttonImage.color = Color.clear;
            }
            TMP_Text label = CreateText("Next arrow", rect, body.font, 30);
            label.text = ">";
            label.alignment = TextAlignmentOptions.Center;
            Stretch(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        ApplySpeaker("Lin");
        presenter.canvasGroup.alpha = 0;
        // The transparent line panel must not intercept clicks on other game UI.
        presenter.canvasGroup.blocksRaycasts = false;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        ApplySpeaker(line.CharacterName);
        currentText = line.TextWithoutCharacterName.Text;
        ResizeForText();
        linePresenter.canvasGroup.blocksRaycasts = true;
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueStartedAsync() => YarnTask.CompletedTask;

    public override YarnTask OnDialogueCompleteAsync()
    {
        linePresenter.canvasGroup.blocksRaycasts = false;
        return YarnTask.CompletedTask;
    }

    private void LateUpdate()
    {
        if (panel == null) return;
        if (!Mathf.Approximately(measuredWidth, panel.rect.width)) ResizeForText();
        linePresenter.canvasGroup.blocksRaycasts = linePresenter.canvasGroup.alpha > 0.01f;
    }

    private void ResizeForText()
    {
        measuredWidth = panel.rect.width;
        float height = linePresenter.lineText.GetPreferredValues(currentText,
            Mathf.Max(100, measuredWidth - 76), Mathf.Infinity).y;
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(176, height + 86));
    }

    private void ApplySpeaker(string speaker)
    {
        background.color = PanelColorFor(speaker);
        SetNameBox(nameBox, nameText, speaker);
    }

    public static Color PanelColorFor(string speaker)
    {
        // Tint toward white to keep the speaker's hue while separating the
        // lighter dialogue surface from the darker, solid name box.
        Color color = Color.Lerp(AccentFor(speaker), Color.white, 0.62f);
        color.a = 0.5f;
        return color;
    }

    public static bool IsPlayer(string speaker) =>
        string.Equals(speaker?.Trim(), "Lin", StringComparison.OrdinalIgnoreCase);

    public static Color AccentFor(string speaker)
    {
        switch (speaker?.Trim().ToLowerInvariant())
        {
            case "lin": return Hex("83704F");
            case "kai": return Hex("637777");
            case "girl": return Hex("707B65");
            case "lady":
            case "old lady":
            case "host": return Hex("8B705E");
            case "butcher": return Hex("88645D");
            case "entity": return Hex("796A80");
            case "villager":
            case "villager 1":
            case "villager, above": return Hex("7F785F");
            case "villager 2": return Hex("807268");
            case "caller": return Hex("6D7771");
            case "loudspeaker": return Hex("777A6A");
            case "another voice": return Hex("7A6F68");
            case "narrator":
            case null:
            case "": return Hex("787269");
            default:
                // Stable, restrained hues for any new Yarn speaker names.
                uint hash = 2166136261;
                foreach (char c in speaker.Trim().ToLowerInvariant()) hash = (hash ^ c) * 16777619;
                return Color.HSVToRGB((hash % 360) / 360f, 0.18f, 0.49f);
        }
    }

    public static void PositionPanel(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0.1f, 0);
        rect.anchorMax = new Vector2(0.9f, 0);
        rect.pivot = new Vector2(0.5f, 0);
        rect.anchoredPosition = new Vector2(0, 64);
        rect.sizeDelta = new Vector2(0, 176);
    }

    public static Image StyleBackground(RectTransform root)
    {
        Transform existing = root.Find("Background");
        Image image = existing != null ? existing.GetComponent<Image>() : null;
        if (image == null) image = CreateImage("Background", root, PanelColorFor("Lin"));
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = PanelColorFor("Lin");
        image.raycastTarget = false;
        image.transform.SetAsFirstSibling();
        Stretch(image.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        // Shadow/outline meshes duplicate the filled rectangle underneath it,
        // making a nominal 50% alpha background much more opaque.
        foreach (Shadow effect in image.GetComponents<Shadow>()) effect.enabled = false;
        return image;
    }

    public static Image CreateNameBox(RectTransform parent, TMP_FontAsset font, out TMP_Text label)
    {
        Image box = CreateImage("Speaker name box", parent, AccentFor("Lin"));
        label = CreateText("Speaker name", box.rectTransform, font, 26);
        label.color = NameTextColor;
        label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        label.characterSpacing = 4;
        label.alignment = TextAlignmentOptions.Center;
        Stretch(label.rectTransform, Vector2.zero, Vector2.one,
            new Vector2(22, 4), new Vector2(-22, -4));
        return box;
    }

    public static void SetNameBox(Image box, TMP_Text label, string speaker)
    {
        bool hasName = !string.IsNullOrWhiteSpace(speaker);
        box.gameObject.SetActive(hasName);
        if (!hasName) return;
        label.text = speaker;
        // The small name box is opaque; only the separate dialogue background is translucent.
        box.color = AccentFor(speaker);
        bool narrator = string.Equals(speaker.Trim(), "Narrator", StringComparison.OrdinalIgnoreCase);
        float side = narrator ? 0.5f : IsPlayer(speaker) ? 0 : 1;
        RectTransform rect = box.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(side, 1);
        rect.pivot = new Vector2(side, 0);
        // Sit across the top edge like a tab, rather than entirely above the panel.
        rect.anchoredPosition = new Vector2(side == 0 ? 24 : side == 1 ? -24 : 0, -18);
        rect.sizeDelta = new Vector2(Mathf.Max(174, label.GetPreferredValues(speaker).x + 52), 44);
    }

    public static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().ignoreLayout = true;
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static TMP_Text CreateText(string name, Transform parent, TMP_FontAsset font, float size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TMP_Text text = go.GetComponent<TMP_Text>();
        text.font = font;
        StyleText(text, size);
        return text;
    }

    public static void StyleText(TMP_Text text, float size)
    {
        text.fontSize = size;
        text.enableAutoSizing = false;
        text.color = TextColor;
        text.fontStyle = FontStyles.Normal;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Overflow;
        text.margin = Vector4.zero;
        text.raycastTarget = false;
    }

    public static void Stretch(RectTransform rect, Vector2 min, Vector2 max, Vector2 insetMin, Vector2 insetMax)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = insetMin;
        rect.offsetMax = insetMax;
    }

    private static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString("#" + value, out Color color);
        return color;
    }
}
