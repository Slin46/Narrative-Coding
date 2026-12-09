using UnityEngine;
using UnityEngine.UI;

public sealed class TelephoneKeyButton : Button
{
    private RawImage face;
    private RawImage shadow;
    private Vector2 startPose;
    private Vector2 endPose;
    private Color startColor;
    private Color endColor;
    private float startShadow;
    private float endShadow;
    private float elapsed;
    private float duration;
    private bool springBack;

    public void SetArtwork(RawImage keyFace, RawImage keyShadow)
    {
        face = keyFace;
        shadow = keyShadow;
        targetGraphic = face;
        transition = Transition.None;
        DoStateTransition(currentSelectionState, true);
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        if (face == null)
        {
            return;
        }

        bool pressed = state == SelectionState.Pressed;
        bool highlighted = state == SelectionState.Highlighted || state == SelectionState.Selected;
        bool disabled = state == SelectionState.Disabled;
        var faceTransform = face.rectTransform;
        startPose = new Vector2(faceTransform.anchoredPosition.y, faceTransform.localScale.x);
        startColor = face.color;
        startShadow = shadow.color.a;
        endPose = pressed ? new Vector2(-5f, .94f) : new Vector2(highlighted ? 1f : 0f, 1f);
        endColor = pressed ? new Color(.74f, .66f, .57f) :
            highlighted ? new Color(1f, .96f, .87f) : disabled ? Color.gray : Color.white;
        endShadow = pressed ? .18f : .48f;
        springBack = !pressed && startPose.y < -1f;
        duration = instant ? 0f : pressed ? .045f : springBack ? .13f : .08f;
        elapsed = 0f;
        if (instant)
        {
            ApplyPose(1f, 1f);
        }
    }

    private void Update()
    {
        if (elapsed >= duration)
        {
            return;
        }

        elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, duration);
        float t = elapsed / duration;
        float remaining = 1f - t;
        float eased = 1f - remaining * remaining * remaining;
        float motion = springBack ? eased + 1.5f * t * remaining * remaining : eased;
        ApplyPose(motion, eased);
    }

    private void ApplyPose(float motion, float fade)
    {
        Vector2 pose = Vector2.LerpUnclamped(startPose, endPose, motion);
        face.rectTransform.anchoredPosition = new Vector2(0f, pose.x);
        face.rectTransform.localScale = new Vector3(pose.y, pose.y, 1f);
        face.color = Color.Lerp(startColor, endColor, fade);
        shadow.color = new Color(.075f, .035f, .025f, Mathf.Lerp(startShadow, endShadow, fade));
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        DoStateTransition(SelectionState.Normal, true);
    }
}
