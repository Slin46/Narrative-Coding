using UnityEngine;
using UnityEngine.UI;

public class FinalPuzzlePanel : MonoBehaviour
{
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private Button closeButton;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private ClueBoardUI clueBoard;
    [SerializeField] private PauseMenuController pauseMenu;
    [SerializeField] private Button[] hudButtons;

    private bool isOpen;
    private bool movementWasEnabled;
    private bool boardWasEnabled;
    private bool pauseWasEnabled;
    private bool[] buttonStates;

    private void Awake()
    {
        puzzlePanel.SetActive(false);
        closeButton.onClick.AddListener(ClosePanel);
    }

    private void Start()
    {
        if (!ClueBoardUI.sixteenthClueUnlocked)
        {
            OpenPanel();
        }
    }

    private void LateUpdate()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    private void OpenPanel()
    {
        isOpen = true;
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

        puzzlePanel.SetActive(true);
        clueBoard.UnlockSixteenthClue();
        GameAudio.PlayUI();
    }

    public void ClosePanel()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;
        puzzlePanel.SetActive(false);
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
        ClosePanel();
    }
}
