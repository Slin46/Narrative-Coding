using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] private float fadeDuration = 1f;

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
        bool leaving = false;
        try
        {
            if (!EndingScores.HasChoice("temple_sacrifice"))
            {
                await dialogueRunner.StartDialogue("FinalTempleThought");
                await dialogueRunner.DialogueTask;
            }

            if (this == null || !isActiveAndEnabled)
            {
                return;
            }

            fadeImage.gameObject.SetActive(true);
            float timer = 0f;
            while (this != null && isActiveAndEnabled && timer < fadeDuration)
            {
                timer += Time.unscaledDeltaTime;
                Color color = fadeImage.color;
                color.a = Mathf.Clamp01(timer / fadeDuration);
                fadeImage.color = color;
                await YarnTask.Yield();
            }

            if (this != null && isActiveAndEnabled)
            {
                SceneManager.LoadScene("TempleMain");
                leaving = true;
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception, this);
        }
        finally
        {
            if (this != null && !leaving)
            {
                fadeImage.gameObject.SetActive(false);
                RestoreControls();
            }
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
