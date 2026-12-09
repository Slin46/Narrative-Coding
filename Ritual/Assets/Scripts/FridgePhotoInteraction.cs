using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Yarn.Unity;

public class FridgePhotoInteraction : MonoBehaviour
{
    public Collider2D targetCollider;
    public ManagerRoomDialogue butcherConversation;
    public PlayerMovement playerMovement;
    public DialogueRunner dialogueRunner;
    public string conversation = "FridgeOpening";
    public GameObject fridgePanel;
    public GameObject interactionPrompt;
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
    public float inspectDistance = 4f;

    private bool isOpen;
    private bool waitingForPhoto;
    private bool photoCaptured;
    private bool photoFinished;

    public bool CanInteract => !isOpen && !ClueBoardUI.thirteenthClueUnlocked &&
        (butcherConversation.Finished || ClueBoardUI.twelfthClueUnlocked) &&
        (butcherConversation.butcherHiding == null || butcherConversation.butcherHiding.Safe) &&
        playerMovement.canMove && !dialogueRunner.IsDialogueRunning &&
        !clueBoard.IsOpen && !pauseMenu.IsOpen && Time.timeScale > 0f &&
        Vector2.Distance(targetCollider.ClosestPoint(playerMovement.transform.position),
            playerMovement.transform.position) <= inspectDistance;

    void Awake()
    {
        photoFlash.onPhotoTaken.AddListener(TakePhoto);
        fridgePanel.SetActive(false);
        interactionPrompt.SetActive(false);
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
    }

    void Update()
    {
        interactionPrompt.SetActive(CanInteract);

        Mouse mouse = Mouse.current;
        if (!CanInteract || mouse == null || !mouse.leftButton.wasPressedThisFrame ||
            (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
        {
            return;
        }

        Camera camera = Camera.main;
        if (camera != null && targetCollider.OverlapPoint(camera.ScreenToWorldPoint(mouse.position.ReadValue())))
        {
            OpenFridge();
        }
    }

    public async void OpenFridge()
    {
        if (!CanInteract)
        {
            return;
        }

        bool pauseEnabled = pauseMenu.enabled;
        bool boardEnabled = clueBoard.enabled;
        bool cameraAvailable = cameraButton.interactable;
        bool clueAvailable = clueButton.interactable;
        bool pauseAvailable = pauseButton.interactable;
        isOpen = true;
        waitingForPhoto = false;
        photoCaptured = false;
        photoFinished = false;
        playerMovement.canMove = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        cameraButton.interactable = false;
        clueButton.interactable = false;
        pauseButton.interactable = false;
        interactionPrompt.SetActive(false);
        fridgePanel.SetActive(true);
        photoCanvas.overrideSorting = true;
        GameAudio.PlayUI();

        try
        {
            await dialogueRunner.StartDialogue(conversation);
            await dialogueRunner.DialogueTask;
            if (this == null)
            {
                return;
            }

            waitingForPhoto = true;
            cameraButton.interactable = true;
            cameraGlow.glowEnabled = true;
            photoFlash.SetAvailable(true);
            photoPrompt.SetActive(false);
            await YarnTask.WaitUntil(() => this == null || photoFinished);
        }
        finally
        {
            if (this != null)
            {
                waitingForPhoto = false;
                cameraGlow.glowEnabled = false;
                photoFlash.SetAvailable(false);
                photoPrompt.SetActive(false);
                fridgePanel.SetActive(false);
                photoImage.gameObject.SetActive(false);
                photoCanvas.overrideSorting = false;
                playerMovement.canMove = true;
                pauseMenu.enabled = pauseEnabled;
                clueBoard.enabled = boardEnabled;
                cameraButton.interactable = cameraAvailable;
                clueButton.interactable = clueAvailable;
                pauseButton.interactable = pauseAvailable;
                isOpen = false;
            }
        }
    }

    void TakePhoto()
    {
        if (!isOpen || !waitingForPhoto || photoCaptured || Time.timeScale == 0f)
        {
            return;
        }

        photoCaptured = true;
        waitingForPhoto = false;
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
        cameraButton.interactable = false;
        photoPrompt.SetActive(false);
        StartCoroutine(StorePhoto());
    }

    IEnumerator StorePhoto()
    {
        yield return PhotoClueAnimation.Show(photoImage, photoGroup, clueButton,
            photoCanvas, photoDisplayTime, clueBoard.UnlockThirteenthClue);
        photoFinished = true;
    }

    void OnDestroy()
    {
        if (photoFlash != null)
        {
            photoFlash.onPhotoTaken.RemoveListener(TakePhoto);
        }
    }
}
