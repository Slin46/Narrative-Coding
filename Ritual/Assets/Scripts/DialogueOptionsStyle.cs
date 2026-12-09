using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

/// <summary>Styles Yarn's existing choice pool without changing choice selection.</summary>
[DisallowMultipleComponent]
public sealed class DialogueOptionsStyle : DialoguePresenterBase
{
    private OptionsPresenter optionsPresenter;
    private CanvasGroup group;
    private TMP_Text lastLine;
    private TMP_Text speakerLabel;
    private Image speakerBox;
    private string choicePrompt;
    private readonly List<OptionItem> items = new List<OptionItem>();
    private readonly Dictionary<OptionItem, ChoiceAppearance> appearances = new Dictionary<OptionItem, ChoiceAppearance>();

    private sealed class ChoiceAppearance
    {
        public TMP_Text text;
        public Image background;
        public Image indicator;
    }

    public void Configure(OptionsPresenter presenter)
    {
        if (optionsPresenter != null) return;
        optionsPresenter = presenter;
        group = presenter.GetComponent<CanvasGroup>();
        var panel = (RectTransform)presenter.transform;
        DialogueSpeakerStyle.PositionPanel(panel);
        DialogueSpeakerStyle.StyleBackground(panel);
        var layout = presenter.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            layout.padding = new RectOffset(28, 28, 28, 24);
            layout.spacing = 10;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        Transform last = presenter.transform.Find("Last Line");
        if (last != null) lastLine = last.GetComponent<TMP_Text>();
        TMP_FontAsset font = lastLine != null ? lastLine.font : TMP_Settings.defaultFontAsset;
        speakerBox = DialogueSpeakerStyle.CreateNameBox(panel, font, out speakerLabel);
        if (lastLine != null)
        {
            DialogueSpeakerStyle.StyleText(lastLine, 30);
            lastLine.alignment = TextAlignmentOptions.TopLeft;
            lastLine.margin = new Vector4(10, 0, 10, 12);
        }
        ShowChoiceSpeaker();
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        string speaker = line.CharacterName;
        string text = line.TextWithoutCharacterName.Text;
        choicePrompt = !string.IsNullOrWhiteSpace(speaker) && !DialogueSpeakerStyle.IsPlayer(speaker)
            ? speaker + ": " + text : text;
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueStartedAsync()
    {
        choicePrompt = null;
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueCompleteAsync() => YarnTask.CompletedTask;

    private void ShowChoiceSpeaker()
    {
        // Choices always belong to the player. Keep any preceding NPC line attributed.
        DialogueSpeakerStyle.SetNameBox(speakerBox, speakerLabel, "Lin");
    }

    private void LateUpdate()
    {
        if (group == null || group.alpha <= 0) return;
        if (lastLine != null && lastLine.gameObject.activeSelf && choicePrompt != null && lastLine.text != choicePrompt)
        {
            // Yarn's stock last-line view omits the name, which would misattribute an NPC prompt to Lin.
            lastLine.text = choicePrompt;
        }

        items.Clear();
        optionsPresenter.GetComponentsInChildren(false, items);
        foreach (OptionItem item in items)
        {
            if (!appearances.TryGetValue(item, out ChoiceAppearance appearance))
            {
                TMP_Text text = item.GetComponentInChildren<TMP_Text>(true);
                if (text == null) continue;
                DialogueSpeakerStyle.StyleText(text, 32);
                text.margin = new Vector4(42, 10, 18, 10);
                var layout = item.GetComponent<LayoutElement>();
                if (layout == null) layout = item.gameObject.AddComponent<LayoutElement>();
                layout.minHeight = 62;
                // The stock OptionItem puts TMP on its root. A child image would
                // paint OVER that text; an ignored layout sibling goes behind it.
                Image background = DialogueSpeakerStyle.CreateImage("Choice highlight", item.transform.parent, Color.clear);
                background.transform.SetSiblingIndex(item.transform.GetSiblingIndex());
                Transform indicator = item.transform.Find("Selection Indicator");
                appearance = new ChoiceAppearance
                {
                    text = text,
                    background = background,
                    indicator = indicator != null ? indicator.GetComponent<Image>() : null
                };
                appearances.Add(item, appearance);
            }

            bool selected = item.IsHighlighted;
            bool available = item.IsInteractable();
            RectTransform source = (RectTransform)item.transform;
            RectTransform highlight = appearance.background.rectTransform;
            highlight.anchorMin = source.anchorMin;
            highlight.anchorMax = source.anchorMax;
            highlight.pivot = source.pivot;
            highlight.anchoredPosition = source.anchoredPosition;
            highlight.sizeDelta = source.sizeDelta;
            appearance.background.gameObject.SetActive(true);
            Color textColor = DialogueSpeakerStyle.TextColor;
            if (!available) textColor.a = 0.5f;
            appearance.text.color = textColor;
            if (appearance.indicator != null)
            {
                appearance.indicator.color = DialogueSpeakerStyle.TextColor;
                appearance.indicator.gameObject.SetActive(selected && available);
            }
            appearance.background.color = selected && available
                ? new Color(1, 1, 1, 0.14f)
                : Color.clear;
        }

        foreach (var pair in appearances)
            if (pair.Key == null || !pair.Key.gameObject.activeInHierarchy)
                pair.Value.background.gameObject.SetActive(false);
    }
}
