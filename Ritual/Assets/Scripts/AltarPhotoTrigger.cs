using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class AltarPhotoTrigger : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public Item_Cam_Rig cameraRig;
    public CinemachineCamera playerCamera;
    public CinemachineBrain cameraBrain;
    public PhotoFlash photoFlash;
    public ButtonGlow cameraGlow;
    public Button cameraButton;
    public Button clueButton;
    public Button pauseButton;
    public ClueBoardUI clueBoard;
    public PauseMenuController pauseMenu;
    public Canvas photoCanvas;
    public RectTransform photoImage;
    public CanvasGroup photoGroup;
    public GameObject photoPrompt;
    public float photoDisplayTime = 1.2f;

    private bool hasStarted;
    private bool waitingForPhoto;
    private bool photoCaptured;
    private bool photoFinished;

    void Awake()
    {
        dialogueRunner.AddCommandHandler("take_altar_photo", WaitForPhoto);
        photoFlash.onPhotoTaken.AddListener(TakePhoto);
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
    }

    async void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || hasStarted || ClueBoardUI.fourthClueUnlocked ||
            dialogueRunner.IsDialogueRunning || Time.timeScale == 0f)
        {
            return;
        }

        PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
        if (playerMovement == null || !playerMovement.canMove)
        {
            return;
        }

        PlayerCamera playerFollow = Camera.main.GetComponent<PlayerCamera>();
        SpriteRenderer playerSprite = playerMovement.GetComponent<SpriteRenderer>();
        bool spriteEnabled = playerSprite.enabled;
        bool pauseEnabled = pauseMenu.enabled;
        bool boardEnabled = clueBoard.enabled;
        bool cameraAvailable = cameraButton.interactable;
        bool clueAvailable = clueButton.interactable;
        bool pauseAvailable = pauseButton.interactable;
        hasStarted = true;
        playerMovement.canMove = false;
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        cameraButton.interactable = false;
        clueButton.interactable = false;
        pauseButton.interactable = false;
        photoCanvas.overrideSorting = true;

        try
        {
            playerCamera.transform.position = Camera.main.transform.position;
            playerFollow.enabled = false;
            cameraBrain.enabled = true;
            await YarnTask.WaitUntil(() => cameraBrain == null || cameraBrain.ActiveVirtualCamera == playerCamera);
            if (this == null)
            {
                return;
            }

            playerSprite.enabled = false;
            cameraRig.cam_move("item");
            await YarnTask.WaitUntil(() => cameraBrain == null ||
                (cameraBrain.ActiveVirtualCamera == cameraRig.item_cCam && !cameraBrain.IsBlending));
            if (this == null)
            {
                return;
            }

            await dialogueRunner.StartDialogue("ManagerAltar");
            await dialogueRunner.DialogueTask;
        }
        finally
        {
            if (this != null)
            {
                cameraGlow.glowEnabled = false;
                photoFlash.SetAvailable(false);
                photoPrompt.SetActive(false);
                cameraRig.cam_move("return");
                await YarnTask.WaitUntil(() => cameraBrain == null ||
                    (cameraBrain.ActiveVirtualCamera == playerCamera && !cameraBrain.IsBlending));

                if (this != null)
                {
                    cameraBrain.enabled = false;
                    playerFollow.enabled = true;
                    playerSprite.enabled = spriteEnabled;
                    playerMovement.canMove = true;
                    pauseMenu.enabled = pauseEnabled;
                    clueBoard.enabled = boardEnabled;
                    cameraButton.interactable = cameraAvailable;
                    clueButton.interactable = clueAvailable;
                    pauseButton.interactable = pauseAvailable;
                    photoCanvas.overrideSorting = false;
                }
            }
        }
    }

    IEnumerator WaitForPhoto()
    {
        waitingForPhoto = true;
        cameraButton.interactable = true;
        cameraGlow.glowEnabled = true;
        photoFlash.SetAvailable(true);
        photoPrompt.SetActive(false);

        while (!photoFinished)
        {
            yield return null;
        }

        waitingForPhoto = false;
    }

    void TakePhoto()
    {
        if (!waitingForPhoto || photoCaptured)
        {
            return;
        }

        photoCaptured = true;
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
        cameraButton.interactable = false;
        photoPrompt.SetActive(false);
        StartCoroutine(ShowPhoto());
    }

    IEnumerator ShowPhoto()
    {
        yield return PhotoClueAnimation.Show(photoImage, photoGroup, clueButton,
            photoCanvas, photoDisplayTime, clueBoard.UnlockFourthClue);
        photoFinished = true;
    }

    void OnDestroy()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.RemoveCommandHandler("take_altar_photo");
        }

        if (photoFlash != null)
        {
            photoFlash.onPhotoTaken.RemoveListener(TakePhoto);
        }
    }
}
