using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class BedTrigger : MonoBehaviour
{
    public static bool canSleep;
    public static bool hasSlept;
    public GameObject nextMorningPanel;
    public PauseMenuController pauseMenu;
    public GuestHouseEnter exitDoor;
    public float panelTime = 3f;
    public DialogueRunner dialogueRunner;
    public GameObject sleepPrompt;
    public Button[] hudButtons;

    private PlayerMovement nearbyPlayer;
    private bool sleeping;

    void Awake()
    {
        nextMorningPanel.SetActive(false);
        sleepPrompt.SetActive(false);
    }

    void Start()
    {
        if (hasSlept)
        {
            exitDoor.destinationSceneName = "Village";
            exitDoor.CanEnter();
        }
        else if (canSleep || ClueBoardUI.fifthClueUnlocked)
        {
            canSleep = true;
            exitDoor.destinationSceneName = "Village";
            exitDoor.canEnter = false;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nearbyPlayer = other.GetComponent<PlayerMovement>();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() == nearbyPlayer)
        {
            nearbyPlayer = null;
        }
    }

    void Update()
    {
        bool available = canSleep && !sleeping && nearbyPlayer != null && nearbyPlayer.canMove &&
            Time.timeScale > 0f && !dialogueRunner.IsDialogueRunning;
        sleepPrompt.SetActive(available);
        if (available && Input.GetKeyDown(KeyCode.W))
        {
            Sleep();
        }
    }

    public async void Sleep()
    {
        if (!canSleep || sleeping || nearbyPlayer == null || !nearbyPlayer.canMove ||
            Time.timeScale == 0f || dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        sleeping = true;
        sleepPrompt.SetActive(false);
        PlayerMovement player = nearbyPlayer;
        ClueBoardUI board = FindFirstObjectByType<ClueBoardUI>();
        bool pauseEnabled = pauseMenu.enabled;
        bool boardEnabled = board.enabled;
        bool[] buttonStates = new bool[hudButtons.Length];
        for (int i = 0; i < hudButtons.Length; i++)
        {
            buttonStates[i] = hudButtons[i].interactable;
            hudButtons[i].interactable = false;
        }
        player.canMove = false;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        pauseMenu.enabled = false;
        board.enabled = false;

        try
        {
            await FadeNight(0f, 1f);
            await dialogueRunner.StartDialogue("GuestRoomNight");
            await dialogueRunner.DialogueTask;
            await FadeNight(1f, 0f);
            if (this == null)
            {
                return;
            }

            nextMorningPanel.SetActive(false);
            await dialogueRunner.StartDialogue("GuestRoomMorning");
            await dialogueRunner.DialogueTask;
            if (this == null)
            {
                return;
            }

            canSleep = false;
            hasSlept = true;
            VillageOpening.hasVisited = true;
            exitDoor.CanEnter();
        }
        finally
        {
            if (this != null)
            {
                nextMorningPanel.SetActive(false);
                player.canMove = true;
                pauseMenu.enabled = pauseEnabled;
                board.enabled = boardEnabled;
                for (int i = 0; i < hudButtons.Length; i++)
                {
                    hudButtons[i].interactable = buttonStates[i];
                }

                sleeping = false;
            }
        }
    }

    private async YarnTask FadeNight(float from, float to)
    {
        Image image = nextMorningPanel.GetComponent<Image>();
        nextMorningPanel.SetActive(true);
        float timer = 0f;
        float duration = Mathf.Max(0.1f, panelTime / 3f);
        while (this != null && timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            image.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, timer / duration));
            await YarnTask.Yield();
        }
    }
}
