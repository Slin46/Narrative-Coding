using System.Collections;
using UnityEngine;

public class GirlPhotoTrigger : MonoBehaviour
{
    public PipesPhotoTrigger pipesPhoto;
    public NPCDialogueTrigger dialogueTrigger;
    public RectTransform photoImage;
    public CanvasGroup photoGroup;
    public GameObject photoPrompt;
    public float photoTime = 10f;
    public float photoDisplayTime = 1.2f;

    private bool hasStarted;
    private bool waitingForPhoto;
    private bool photoCaptured;
    private float timeLeft;

    public bool PhotoFinished { get; private set; }
    public bool PhotoFailed { get; private set; }

    void Awake()
    {
        pipesPhoto.photoFlash.onPhotoTaken.AddListener(TakePhoto);
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
    }

    void Update()
    {
        if (!hasStarted && ClueBoardUI.tenthClueUnlocked && !ClueBoardUI.eleventhClueUnlocked &&
            pipesPhoto.conversationTrigger.enabled && pipesPhoto.playerMovement.canMove &&
            Time.timeScale > 0f && pipesPhoto.playerMovement.transform.position.x <= transform.position.x)
        {
            dialogueTrigger.BeginConversation(pipesPhoto.playerMovement.GetComponent<Collider2D>());
        }

        if (!waitingForPhoto)
        {
            return;
        }

        bool playing = Time.timeScale > 0f;
        pipesPhoto.cameraGlow.glowEnabled = playing;
        photoPrompt.SetActive(playing);
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            waitingForPhoto = false;
            PhotoFailed = true;
            pipesPhoto.cameraGlow.glowEnabled = false;
            photoPrompt.SetActive(false);
            StartCoroutine(pipesPhoto.RestartScene());
        }
    }

    public void BeginPhoto()
    {
        if (hasStarted)
        {
            return;
        }

        hasStarted = true;
        waitingForPhoto = true;
        timeLeft = photoTime;
        pipesPhoto.cameraGlow.glowEnabled = true;
        photoPrompt.SetActive(true);
    }

    void TakePhoto()
    {
        if (!waitingForPhoto || photoCaptured || Time.timeScale == 0f)
        {
            return;
        }

        photoCaptured = true;
        waitingForPhoto = false;
        pipesPhoto.cameraGlow.glowEnabled = false;
        photoPrompt.SetActive(false);
        StartCoroutine(StorePhoto());
    }

    IEnumerator StorePhoto()
    {
        pipesPhoto.SetControls(false);
        pipesPhoto.photoCanvas.overrideSorting = true;
        yield return PhotoClueAnimation.Show(photoImage, photoGroup, pipesPhoto.clueButton,
            pipesPhoto.photoCanvas, photoDisplayTime, null);
        pipesPhoto.photoCanvas.overrideSorting = false;
        pipesPhoto.SetControls(true);
        PhotoFinished = true;
    }

    void OnDestroy()
    {
        if (pipesPhoto != null && pipesPhoto.photoFlash != null)
        {
            pipesPhoto.photoFlash.onPhotoTaken.RemoveListener(TakePhoto);
        }
    }
}
