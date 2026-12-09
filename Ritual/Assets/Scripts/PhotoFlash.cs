using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PhotoFlash : MonoBehaviour
{
    public UnityEvent onPhotoTaken = new UnityEvent();

    [SerializeField] private Button cameraButton;
    [SerializeField] private Image flashImage;
    [SerializeField] private float flashInTime = 0.04f;
    [SerializeField] private float flashOutTime = 0.18f;

    private Coroutine flashRoutine;
    private CanvasGroup cameraGroup;
    private ButtonGlow cameraGlow;
    public bool PhotoRequired
    {
        get;
        private set;
    }

    private void Awake()
    {
        SetFlashAlpha(0f);
        cameraButton.onClick.AddListener(TakePhoto);
        cameraGroup = cameraButton.GetComponent<CanvasGroup>();
        if (cameraGroup == null)
        {
            cameraGroup = cameraButton.gameObject.AddComponent<CanvasGroup>();
        }

        cameraGlow = cameraButton.GetComponent<ButtonGlow>();
        SetAvailable(false);
    }

    public void SetAvailable(bool available)
    {
        PhotoRequired = available;
        cameraButton.interactable = available;
        if (cameraGlow != null)
        {
            cameraGlow.glowEnabled = available;
        }
    }

    private void LateUpdate()
    {
        bool available = PhotoRequired && cameraButton.interactable && Time.timeScale > 0f;
        cameraGroup.alpha = available ? 1f : 0.5f;
        cameraGroup.interactable = available;
        cameraGroup.blocksRaycasts = available;
        if (cameraGlow != null)
        {
            cameraGlow.glowEnabled = available;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            TakePhoto();
        }
    }

    public void TakePhoto()
    {
        if (!PhotoRequired || Time.timeScale <= 0f || !cameraButton.IsInteractable())
        {
            return;
        }

        GameAudio.PlayEffect("Camera");
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(Flash());
        onPhotoTaken.Invoke();
    }

    private IEnumerator Flash()
    {
        yield return Fade(0f, 1f, flashInTime);
        yield return Fade(1f, 0f, flashOutTime);
        flashRoutine = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            SetFlashAlpha(Mathf.Lerp(from, to, timer / duration));
            yield return null;
        }

        SetFlashAlpha(to);
    }

    private void SetFlashAlpha(float alpha)
    {
        Color color = flashImage.color;
        color.a = alpha;
        flashImage.color = color;
    }
}
