using UnityEngine;
using Yarn.Unity;

public class NotebookTrigger : MonoBehaviour
{
    public GameObject notebookPanel;
    public PauseMenuController pauseMenu;
    public GuestHouseEnter exitDoor;
    public DialogueRunner dialogueRunner;

    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private ClueBoardUI clueBoard;

    private Collider2D nearbyPlayerCollider;
    private PlayerMovement nearbyPlayer;
    private PlayerMovement playerMovement;
    private bool pauseWasEnabled;
    private bool clueBoardWasEnabled;
    private bool hasOpened;
    private bool isThinking;
    private bool hasRead;
    private NotebookRubbing rubbing;

    void Awake()
    {
        notebookPanel.SetActive(false);
        interactionPrompt.SetActive(false);
        rubbing = notebookPanel.GetComponentInChildren<NotebookRubbing>(true);
        rubbing.Revealed += ReadRevealedWriting;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out nearbyPlayer))
        {
            nearbyPlayerCollider = other;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == nearbyPlayerCollider)
        {
            nearbyPlayerCollider = null;
            nearbyPlayer = null;
        }
    }

    void LateUpdate()
    {
        if (notebookPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseNotebook();
            }

            return;
        }

        bool canOpen = nearbyPlayer != null && nearbyPlayer.canMove &&
            Time.timeScale > 0f && !dialogueRunner.IsDialogueRunning;
        if (canOpen && Input.GetKeyDown(KeyCode.W))
        {
            OpenNotebook();
            return;
        }

        if (interactionPrompt.activeSelf != canOpen)
        {
            interactionPrompt.SetActive(canOpen);
        }
    }

    private async void OpenNotebook()
    {
        playerMovement = nearbyPlayer;
        playerMovement.canMove = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        pauseWasEnabled = pauseMenu.enabled;
        clueBoardWasEnabled = clueBoard.enabled;
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        interactionPrompt.SetActive(false);
        notebookPanel.transform.SetAsLastSibling();
        notebookPanel.SetActive(true);
        if (ClueBoardUI.thirdClueUnlocked)
        {
            rubbing.RevealAll();
        }

        if (!hasOpened && !ClueBoardUI.thirdClueUnlocked)
        {
            hasOpened = true;
            isThinking = true;
            rubbing.enabled = false;

            try
            {
                await dialogueRunner.StartDialogue("NotebookOpening");
                await dialogueRunner.DialogueTask;
            }
            finally
            {
                if (this != null)
                {
                    isThinking = false;
                    rubbing.enabled = true;
                }
            }
        }
    }

    public async void CloseNotebook()
    {
        if (!notebookPanel.activeSelf || isThinking)
        {
            return;
        }

        notebookPanel.SetActive(false);

        try
        {
            if (!rubbing.IsRevealed)
            {
                return;
            }

            clueBoard.UnlockThirdClue();
            if (exitDoor.destinationSceneName == "ManagerRoom")
            {
                exitDoor.CanEnter();
            }

            if (!hasRead && exitDoor.destinationSceneName == "ManagerRoom")
            {
                hasRead = true;
                await dialogueRunner.StartDialogue("NotebookThought");
                await dialogueRunner.DialogueTask;
            }
        }
        finally
        {
            if (playerMovement != null)
            {
                playerMovement.canMove = true;
            }

            if (pauseMenu != null)
            {
                pauseMenu.enabled = pauseWasEnabled;
            }

            if (clueBoard != null)
            {
                clueBoard.enabled = clueBoardWasEnabled;
            }
        }
    }

    private async void ReadRevealedWriting()
    {
        if (ClueBoardUI.thirdClueUnlocked || isThinking)
        {
            return;
        }

        isThinking = true;
        rubbing.enabled = false;
        try
        {
            await dialogueRunner.StartDialogue("NotebookRevealed");
            await dialogueRunner.DialogueTask;
        }
        finally
        {
            if (this != null)
            {
                isThinking = false;
                rubbing.enabled = true;
            }
        }
    }

    void OnDestroy()
    {
        if (rubbing != null)
        {
            rubbing.Revealed -= ReadRevealedWriting;
        }
    }
}
