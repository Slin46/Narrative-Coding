using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class FinalPuzzlePanel : MonoBehaviour
{
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private Button closeButton;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private ClueBoardUI clueBoard;
    [SerializeField] private PauseMenuController pauseMenu;
    [SerializeField] private Button[] hudButtons;
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private Image fadeImage;

    public Transform statueThoughtPoint;
    public GuestHouseEnter exitDoor;

    private bool statueThoughtPlayed;
    private bool isOpen;
    private bool controlsLocked;
    private bool movementWasEnabled;
    private bool boardWasEnabled;
    private bool pauseWasEnabled;
    private bool[] buttonStates;

    private void Awake()
    {
        puzzlePanel.SetActive(false);
        fadeImage.gameObject.SetActive(false);
        closeButton.onClick.AddListener(ClosePanel);
        exitDoor.canEnter = false;
    }

    private void Start()
    {
        if (!ClueBoardUI.sixteenthClueUnlocked)
        {
            OpenPanel();
        }
        else
        {
            LockControls();
            PlayThought().Forget();
        }
    }

    private void LateUpdate()
    {
        if (!isOpen && !controlsLocked && !statueThoughtPlayed && playerMovement.canMove &&
            Time.timeScale > 0f && playerMovement.transform.position.x >= statueThoughtPoint.position.x)
        {
            statueThoughtPlayed = true;
            LockControls();
            PlayStatueThought().Forget();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    private void OpenPanel()
    {
        isOpen = true;
        LockControls();
        puzzlePanel.SetActive(true);
        clueBoard.UnlockSixteenthClue();
        GameAudio.PlayUI();
    }

    private void LockControls()
    {
        controlsLocked = true;
        if (playerMovement != null)
        {
            movementWasEnabled = playerMovement.canMove;
            playerMovement.canMove = false;
            playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        boardWasEnabled = clueBoard.enabled;
        pauseWasEnabled = pauseMenu.enabled;
        clueBoard.enabled = false;
        pauseMenu.enabled = false;
        buttonStates = new bool[hudButtons.Length];
        for (int i = 0; i < hudButtons.Length; i++)
        {
            buttonStates[i] = hudButtons[i].interactable;
            hudButtons[i].interactable = false;
        }
    }

    public void ClosePanel()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;
        puzzlePanel.SetActive(false);
        PlayThought().Forget();
    }

    private async YarnTask PlayThought()
    {
        try
        {
            if (!EndingScores.HasChoice("temple_sacrifice"))
            {
                await dialogueRunner.StartDialogue("FinalTempleThought");
                await dialogueRunner.DialogueTask;
            }
        }
        finally
        {
            if (this != null) RestoreControls();
        }
    }

    private async YarnTask PlayStatueThought()
    {
        try
        {
            await dialogueRunner.StartDialogue("MovingStatues");
            await dialogueRunner.DialogueTask;
            if (this != null) exitDoor.CanEnter();
        }
        finally
        {
            if (this != null) RestoreControls();
        }
    }

    private void RestoreControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
        if (playerMovement != null) playerMovement.canMove = movementWasEnabled;
        if (clueBoard != null) clueBoard.enabled = boardWasEnabled;
        if (pauseMenu != null) pauseMenu.enabled = pauseWasEnabled;
        for (int i = 0; i < hudButtons.Length; i++)
        {
            if (hudButtons[i] != null) hudButtons[i].interactable = buttonStates[i];
        }
    }

    private void OnDisable()
    {
        isOpen = false;
        puzzlePanel.SetActive(false);
        RestoreControls();
    }
}
