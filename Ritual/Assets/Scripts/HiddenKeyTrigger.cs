using System.Collections;
using Ritual.Tests;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

public sealed class HiddenKeyTrigger : MonoBehaviour
{
    [SerializeField] private ManagerRoomDialogue butcherConversation;
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private bool waitForFridgePhoto;
    [SerializeField] private GameObject notebookPanel;
    [SerializeField] private Button finishReadingButton;
    [SerializeField] private Button[] hudButtons;
    [SerializeField] private PhotoFlash photoFlash;
    [SerializeField] private Button cameraButton;
    [SerializeField] private Button clueButton;
    [SerializeField] private ButtonGlow cameraGlow;
    [SerializeField] private Canvas photoCanvas;
    [SerializeField] private RectTransform photoImage;
    [SerializeField] private CanvasGroup photoGroup;
    [SerializeField] private GameObject photoPrompt;
    [SerializeField] private float photoDisplayTime = 1.2f;
    [SerializeField] private Sprite puzzleBackground;
    [SerializeField] private Shader puzzleArtworkShader;
    [SerializeField] private Sprite bucket;
    [SerializeField] private Sprite wallet;
    [SerializeField] private Sprite[] bodyParts;

    private PlayerMovement player;
    private RitualTestScene panel;
    private StackSearchTest puzzle;
    private PauseMenuController pauseMenu;
    private ClueBoardUI clueBoard;
    private Collider2D openedFor;
    private bool readingNotebook;
    private bool controlsLocked;
    private bool[] buttonStates;
    private bool waitingForPhoto;
    private bool storingPhoto;

    private void Awake()
    {
        notebookPanel.SetActive(false);
        finishReadingButton.onClick.AddListener(FinishReading);
        photoFlash.onPhotoTaken.AddListener(TakePuzzlePhoto);
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
    }

    private void Update()
    {
        if (readingNotebook && Input.GetKeyDown(KeyCode.Escape))
        {
            FinishReading();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || openedFor != null || dialogueRunner.IsDialogueRunning ||
            (butcherConversation != null && !butcherConversation.Finished) ||
            (waitForFridgePhoto && !ClueBoardUI.thirteenthClueUnlocked) ||
            (puzzle != null && puzzle.Collected))
        {
            return;
        }

        if (!other.CompareTag("Player") || !other.TryGetComponent(out PlayerMovement movement) ||
            !movement.canMove)
        {
            return;
        }

        if (panel == null)
        {
            var panelObject = new GameObject("Butcher Room Puzzle");
            panelObject.transform.SetParent(transform, false);
            panel = panelObject.AddComponent<RitualTestScene>();
            puzzle = panel.InitializeSearchPanel(ClosePanel, OpenNotebook, puzzleBackground, bucket, wallet,
                bodyParts, puzzleArtworkShader);
            panel.UI.Root.GetComponent<Canvas>().sortingOrder = -1;
        }

        openedFor = other;
        player = movement;
        player.canMove = false;
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        }

        pauseMenu = FindFirstObjectByType<PauseMenuController>();
        clueBoard = FindFirstObjectByType<ClueBoardUI>();
        if (pauseMenu != null && pauseMenu.enabled)
        {
            pauseMenu.enabled = false;
        }
        else
        {
            pauseMenu = null;
        }

        if (clueBoard != null && clueBoard.enabled)
        {
            clueBoard.enabled = false;
        }
        else
        {
            clueBoard = null;
        }

        buttonStates = new bool[hudButtons.Length];
        for (int i = 0; i < hudButtons.Length; i++)
        {
            buttonStates[i] = hudButtons[i].interactable;
            hudButtons[i].interactable = false;
        }
        controlsLocked = true;
        panel.gameObject.SetActive(true);
        puzzle.inputLocked = !ClueBoardUI.fourteenthClueUnlocked;
        puzzle.Refresh();
        if (puzzle.inputLocked)
        {
            BeginPuzzlePhoto().Forget();
        }
    }

    private async YarnTask BeginPuzzlePhoto()
    {
        waitingForPhoto = true;

        try
        {
            await dialogueRunner.StartDialogue("ButcherPuzzleOpening");
            await dialogueRunner.DialogueTask;
            if (this == null || !isActiveAndEnabled || !waitingForPhoto)
            {
                return;
            }

            photoCanvas.overrideSorting = true;
            cameraButton.interactable = true;
            cameraGlow.glowEnabled = true;
            photoFlash.SetAvailable(true);
            photoPrompt.SetActive(false);
        }
        catch (System.Exception exception)
        {
            if (this != null)
            {
                waitingForPhoto = false;
                ClosePanel();
                Debug.LogException(exception, this);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == openedFor)
        {
            openedFor = null;
        }
    }

    private void ClosePanel()
    {
        if (waitingForPhoto || storingPhoto)
        {
            return;
        }

        panel.gameObject.SetActive(false);
        RestoreControls();
    }

    private void TakePuzzlePhoto()
    {
        if (!waitingForPhoto || storingPhoto || Time.timeScale == 0f)
        {
            return;
        }

        waitingForPhoto = false;
        storingPhoto = true;
        cameraGlow.glowEnabled = false;
        photoFlash.SetAvailable(false);
        cameraButton.interactable = false;
        photoPrompt.SetActive(false);
        StartCoroutine(StorePuzzlePhoto());
    }

    private IEnumerator StorePuzzlePhoto()
    {
        yield return PhotoClueAnimation.Show(photoImage, photoGroup, clueButton,
            photoCanvas, photoDisplayTime, clueBoard.UnlockFourteenthClue);
        storingPhoto = false;
        photoCanvas.overrideSorting = false;
        puzzle.inputLocked = false;
        puzzle.Refresh();
    }

    private void OpenNotebook()
    {
        panel.gameObject.SetActive(false);
        readingNotebook = true;
        notebookPanel.SetActive(true);
        GameAudio.PlayEffect("Book");
    }

    public void FinishReading()
    {
        if (!readingNotebook)
        {
            return;
        }

        readingNotebook = false;
        notebookPanel.SetActive(false);
        if (clueBoard != null)
        {
            clueBoard.UnlockFifteenthClue();
        }
        ReturnToVillage().Forget();
    }

    private void RestoreControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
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

        for (int i = 0; i < hudButtons.Length; i++)
        {
            if (hudButtons[i] != null)
            {
                hudButtons[i].interactable = buttonStates[i];
            }
        }
    }

    private async YarnTask ReturnToVillage()
    {
        panel.gameObject.SetActive(false);
        try
        {
            await dialogueRunner.StartDialogue("ButcherNotebookFound");
            await dialogueRunner.DialogueTask;
            SceneManager.LoadScene("Village");
        }
        catch (System.Exception exception)
        {
            ClosePanel();
            Debug.LogException(exception, this);
        }
    }

    private void OnDisable()
    {
        if (waitingForPhoto || storingPhoto)
        {
            StopAllCoroutines();
            waitingForPhoto = false;
            storingPhoto = false;
            cameraGlow.glowEnabled = false;
            photoFlash.SetAvailable(false);
            photoPrompt.SetActive(false);
            photoImage.gameObject.SetActive(false);
            photoCanvas.overrideSorting = false;
        }

        if (readingNotebook)
        {
            readingNotebook = false;
            if (notebookPanel != null)
            {
                notebookPanel.SetActive(false);
            }
        }
        if (panel != null && panel.gameObject.activeSelf)
        {
            ClosePanel();
        }

        RestoreControls();
        openedFor = null;
    }

    private void OnDestroy()
    {
        if (photoFlash != null)
        {
            photoFlash.onPhotoTaken.RemoveListener(TakePuzzlePhoto);
        }
    }
}
