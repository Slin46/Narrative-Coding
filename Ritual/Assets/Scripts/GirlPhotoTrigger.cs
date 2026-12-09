using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class GirlPhotoTrigger : MonoBehaviour
{
    public PipesPhotoTrigger pipesPhoto;
    public NPCDialogueTrigger dialogueTrigger;
    public RectTransform photoImage;
    public CanvasGroup photoGroup;
    public GameObject photoPrompt;
    public float photoDisplayTime = 1.2f;
    [SerializeField] private BasementGirlFollower follower;

    private bool hasStarted;
    private bool waitingForPhoto;
    private bool photoCaptured;

    public bool PhotoFinished
    {
        get;
        private set;
    }
    public bool PhotoFailed
    {
        get;
        private set;
    }

    void Awake()
    {
        pipesPhoto.photoFlash.onPhotoTaken.AddListener(TakePhoto);
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
    }

    void Start()
    {
        if (follower != null && ClueBoardUI.eleventhClueUnlocked)
        {
            follower.RestoreFollowing(pipesPhoto.playerMovement);
        }
    }

    public void CompleteConversation()
    {
        pipesPhoto.clueBoard.UnlockEleventhClue();
        if (follower != null)
        {
            follower.BeginFollowing(pipesPhoto.playerMovement);
        }
    }

    void Update()
    {
        if (!hasStarted && ClueBoardUI.tenthClueUnlocked && !ClueBoardUI.eleventhClueUnlocked &&
            pipesPhoto.conversationTrigger.enabled && pipesPhoto.playerMovement.canMove &&
            Time.timeScale > 0f && pipesPhoto.playerMovement.transform.position.x <= transform.position.x)
        {
            dialogueTrigger.BeginConversation(pipesPhoto.playerMovement.GetComponent<Collider2D>());
        }
    }

    public void BeginPhoto()
    {
        if (hasStarted)
        {
            return;
        }

        hasStarted = true;
        StartCoroutine(RequestPhoto());
    }

    IEnumerator RequestPhoto()
    {
        pipesPhoto.SetControls(false);
        pipesPhoto.playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        yield return YarnTask.ToCoroutine(async () =>
        {
            await dialogueTrigger.dialogueRunner.StartDialogue("GirlEvidencePhoto");
            await dialogueTrigger.dialogueRunner.DialogueTask;
        });
        waitingForPhoto = true;
        pipesPhoto.photoFlash.SetAvailable(true);
    }

    void TakePhoto()
    {
        if (!waitingForPhoto || photoCaptured || Time.timeScale == 0f)
        {
            return;
        }

        pipesPhoto.photoFlash.SetAvailable(false);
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
