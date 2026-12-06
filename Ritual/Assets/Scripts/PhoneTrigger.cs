using UnityEngine;
using Yarn.Unity;
using Ritual.Tests;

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

    [SerializeField] private Texture2D telephoneArt;
    [SerializeField] private Texture2D[] numberKeys;
    [SerializeField] private Texture2D playKey;
    [SerializeField] private Texture2D stopKey;
    [SerializeField] private Texture2D submitKey;

    private MorsePuzzleTest puzzle;
    private bool playerNearby;
    private AudioSource phoneAudio;
    private bool phoneAnswered;

    async void Start()
    {
        phoneAudio = gameObject.AddComponent<AudioSource>();
        phoneAudio.clip = Resources.Load<AudioClip>("Phone");
        phoneAudio.playOnAwake = false;
        phoneAudio.loop = true;
        phoneAudio.volume = 0.25f;
        exitDoor.canEnter = false;
        puzzle = morsePanel.InitializeMorsePanel(telephoneArt, numberKeys, playKey, stopKey, submitKey);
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

        interactPrompt.SetActive(hideConversation.Finished && playerMovement.canMove && !puzzle.Solved);

        if (hideConversation.Finished && playerNearby && playerMovement.canMove && Time.timeScale > 0f &&
            !puzzle.Solved && Input.GetKeyDown(KeyCode.W))
        {
            OpenPanel();
        }

        if (morsePanel.gameObject.activeSelf && puzzle.Solved)
        {
            RunConversation().Forget();
        }
    }

    void LateUpdate()
    {
        if (morsePanel.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            morsePanel.gameObject.SetActive(false);
            playerMovement.canMove = true;
            pauseMenu.enabled = true;
            clueBoard.enabled = true;
        }
    }

    void OpenPanel()
    {
        phoneAnswered = true;
        phoneAudio.Stop();
        playerMovement.canMove = false;
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        interactPrompt.SetActive(false);
        morsePanel.gameObject.SetActive(true);
    }

    async YarnTask RunConversation()
    {
        morsePanel.gameObject.SetActive(false);
        await dialogueRunner.StartDialogue(conversation);
        await dialogueRunner.DialogueTask;
        clueBoard.UnlockSeventhClue();
        playerMovement.canMove = true;
        pauseMenu.enabled = true;
        clueBoard.enabled = true;
        exitDoor.CanEnter();
    }
}
