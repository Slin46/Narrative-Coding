using UnityEngine;
using UnityEngine.UI;

public class ButtonGlow : MonoBehaviour
{
    public Button sourceButton;
    public RawImage glowImage;
    public float glowOpacity = 0.5f;
    public bool glowEnabled = true;

    public void Awake()
    {
        if (glowImage != null)
        {
            Color color = glowImage.color;
            color.a = 0f;
            glowImage.color = color;
        }
    }

    public void Update()
    {
        if (sourceButton != null && glowImage != null)
        {
            bool available = glowEnabled && sourceButton.isActiveAndEnabled && sourceButton.IsInteractable();
            Color color = glowImage.color;
            color.a = Mathf.MoveTowards(color.a, available ? glowOpacity : 0f, Time.unscaledDeltaTime * 3f);
            glowImage.color = color;
        }
    }

    public void OnDisable()
    {
        if (glowImage != null)
        {
            Color color = glowImage.color;
            color.a = 0f;
            glowImage.color = color;
        }
    }
}
