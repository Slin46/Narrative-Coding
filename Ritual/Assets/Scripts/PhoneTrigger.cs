using UnityEngine;
using Yarn.Unity;
using Ritual.Tests;
using UnityEngine.UI;

public class PhoneTrigger : MonoBehaviour
{
    public static bool hasEntered;

    public RitualTestScene morsePanel;
    public GameObject interactPrompt;
    public PlayerMovement playerMovement;
    public PauseMenuController pauseMenu;
    public ClueBoardUI clueBoard;
    public DialogueRunner dialogueRunner;
    public ManagerRoomDialogue hideConversation;
    public GuestHouseEnter exitDoor;
    public string conversation = "CallersOtherVillage";
    public Button[] hudButtons;

    [SerializeField] private Texture2D telephoneArt;
    [SerializeField] private Texture2D[] numberKeys;
    [SerializeField] private Texture2D playKey;
    [SerializeField] private Texture2D stopKey;
    [SerializeField] private Texture2D submitKey;

    private MorsePuzzleTest puzzle;
    private bool playerNearby;
    private AudioSource phoneAudio;
    private bool phoneAnswered;
    private bool phoneIntroduced;
    private bool isOpening;
    private bool messagePlaying;
    private bool controlsLocked;
    private bool[] buttonStates;

    async void Start()
    {
        phoneAudio = gameObject.AddComponent<AudioSource>();
        phoneAudio.clip = Resources.Load<AudioClip>("Phone");
        phoneAudio.playOnAwake = false;
        phoneAudio.loop = true;
        phoneAudio.volume = 0.25f;
        exitDoor.canEnter = ClueBoardUI.seventhClueUnlocked;
        phoneAnswered = ClueBoardUI.seventhClueUnlocked;
        puzzle = morsePanel.InitializeMorsePanel(telephoneArt, numberKeys, playKey, stopKey, submitKey);
        morsePanel.UI.Root.GetComponent<Canvas>().sortingOrder = -1;
        morsePanel.gameObject.SetActive(false);
        interactPrompt.SetActive(false);

        if (!hasEntered && !ClueBoardUI.sixthClueUnlocked)
        {
            hasEntered = true;
            bool movementWasEnabled = playerMovement.canMove;
            playerMovement.canMove = false;
            playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            try
            {
                await dialogueRunner.StartDialogue("RadioRoomOpening");
                await dialogueRunner.DialogueTask;
            }
            finally
            {
                if (playerMovement != null)
                {
                    playerMovement.canMove = movementWasEnabled;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    void Update()
    {
        if (hideConversation.Finished && !phoneAnswered && Time.timeScale > 0f && phoneAudio.clip != null && !phoneAudio.isPlaying)
        {
            phoneAudio.Play();
        }

        if (hideConversation.Finished && !phoneIntroduced && !phoneAnswered &&
            playerMovement.canMove && !dialogueRunner.IsDialogueRunning && Time.timeScale > 0f)
        {
            IntroducePhone().Forget();
        }

        interactPrompt.SetActive(hideConversation.Finished && phoneIntroduced && playerNearby &&
            playerMovement.canMove && !puzzle.Solved && !ClueBoardUI.seventhClueUnlocked);

        if (hideConversation.Finished && playerNearby && playerMovement.canMove && Time.timeScale > 0f &&
            phoneIntroduced && !puzzle.Solved && !ClueBoardUI.seventhClueUnlocked && Input.GetKeyDown(KeyCode.W))
        {
            OpenPanel();
        }

        if (morsePanel.gameObject.activeSelf && puzzle.Solved && !isOpening && !messagePlaying)
        {
            RunConversation().Forget();
        }
    }

    void LateUpdate()
    {
        if (morsePanel.gameObject.activeSelf && !isOpening && !messagePlaying && Input.GetKeyDown(KeyCode.Escape))
        {
            morsePanel.gameObject.SetActive(false);
            RestoreControls();
        }
    }

    async void OpenPanel()
    {
        if (isOpening || messagePlaying || dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        bool firstAnswer = !phoneAnswered;
        isOpening = true;
        phoneAnswered = true;
        phoneAudio.Stop();
        LockControls();
        interactPrompt.SetActive(false);
        morsePanel.gameObject.SetActive(true);
        CanvasGroup group = morsePanel.UI.Root.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = morsePanel.UI.Root.gameObject.AddComponent<CanvasGroup>();
        }

        group.interactable = false;
        try
        {
            if (firstAnswer)
            {
                await dialogueRunner.StartDialogue("RadioPhoneAnswer");
                await dialogueRunner.DialogueTask;
            }
        }
        finally
        {
            if (this != null)
            {
                group.interactable = true;
                isOpening = false;
            }
        }
    }

    async YarnTask RunConversation()
    {
        messagePlaying = true;
        morsePanel.gameObject.SetActive(false);
        try
        {
            await dialogueRunner.StartDialogue(conversation);
            await dialogueRunner.DialogueTask;
            if (this == null)
            {
                return;
            }

            clueBoard.UnlockSeventhClue();
            exitDoor.CanEnter();
        }
        finally
        {
            if (this != null)
            {
                RestoreControls();
                messagePlaying = false;
            }
        }
    }

    async YarnTask IntroducePhone()
    {
        phoneIntroduced = true;
        LockControls();
        try
        {
            await dialogueRunner.StartDialogue("RadioPhoneRinging");
            await dialogueRunner.DialogueTask;
        }
        finally
        {
            if (this != null)
            {
                RestoreControls();
            }
        }
    }

    void LockControls()
    {
        if (controlsLocked)
        {
            return;
        }

        controlsLocked = true;
        playerMovement.canMove = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        buttonStates = new bool[hudButtons.Length];
        for (int i = 0; i < hudButtons.Length; i++)
        {
            buttonStates[i] = hudButtons[i].interactable;
            hudButtons[i].interactable = false;
        }
    }

    void RestoreControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
        playerMovement.canMove = true;
        pauseMenu.enabled = true;
        clueBoard.enabled = true;
        for (int i = 0; i < hudButtons.Length; i++)
        {
            hudButtons[i].interactable = buttonStates[i];
        }
    }
}
