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

    private PlayerMovement player;
    private RitualTestScene panel;
    private StackSearchTest puzzle;
    private PauseMenuController pauseMenu;
    private ClueBoardUI clueBoard;
    private Collider2D openedFor;
    private bool readingNotebook;
    private bool controlsLocked;
    private bool[] buttonStates;

    private void Awake()
    {
        notebookPanel.SetActive(false);
        finishReadingButton.onClick.AddListener(FinishReading);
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
        if (!isActiveAndEnabled || openedFor != null ||
            (butcherConversation != null && !butcherConversation.Finished) ||
            (waitForFridgePhoto && !ClueBoardUI.thirteenthClueUnlocked) ||
            (puzzle != null && puzzle.Collected))
            return;

        if (!other.CompareTag("Player") || !other.TryGetComponent(out PlayerMovement movement) ||
            !movement.canMove)
            return;

        if (panel == null)
        {
            var panelObject = new GameObject("Notebook Pages Search");
            panelObject.transform.SetParent(transform, false);
            panel = panelObject.AddComponent<RitualTestScene>();
            puzzle = panel.InitializeSearchPanel(ClosePanel, OpenNotebook, notebookPages: true);
        }

        openedFor = other;
        player = movement;
        player.canMove = false;
        if (other.attachedRigidbody != null)
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        pauseMenu = FindFirstObjectByType<PauseMenuController>();
        clueBoard = FindFirstObjectByType<ClueBoardUI>();
        if (pauseMenu != null && pauseMenu.enabled) pauseMenu.enabled = false;
        else pauseMenu = null;
        if (clueBoard != null && clueBoard.enabled) clueBoard.enabled = false;
        else clueBoard = null;
        buttonStates = new bool[hudButtons.Length];
        for (int i = 0; i < hudButtons.Length; i++)
        {
            buttonStates[i] = hudButtons[i].interactable;
            hudButtons[i].interactable = false;
        }
        controlsLocked = true;
        panel.gameObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == openedFor)
            openedFor = null;
    }

    private void ClosePanel()
    {
        panel.gameObject.SetActive(false);
        RestoreControls();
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
            clueBoard.UnlockFourteenthClue();
        }
        ContinueToTemple().Forget();
    }

    private void RestoreControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
        if (player != null) player.canMove = true;
        if (pauseMenu != null) pauseMenu.enabled = true;
        if (clueBoard != null) clueBoard.enabled = true;
        for (int i = 0; i < hudButtons.Length; i++)
        {
            if (hudButtons[i] != null) hudButtons[i].interactable = buttonStates[i];
        }
    }

    private async YarnTask ContinueToTemple()
    {
        panel.gameObject.SetActive(false);
        try
        {
            await dialogueRunner.StartDialogue("ButcherNotebookFound");
            await dialogueRunner.DialogueTask;
            SceneManager.LoadScene("Temple");
        }
        catch (System.Exception exception)
        {
            ClosePanel();
            Debug.LogException(exception, this);
        }
    }

    private void OnDisable()
    {
        if (readingNotebook)
        {
            readingNotebook = false;
            if (notebookPanel != null) notebookPanel.SetActive(false);
        }
        if (panel != null && panel.gameObject.activeSelf)
            ClosePanel();
        RestoreControls();
        openedFor = null;
    }
}
