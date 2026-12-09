using Ritual.Tests;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

public class EntityEndingController : MonoBehaviour
{
    public enum EndingVersion
    {
        StoryChoices,
        EndingOne,
        EndingTwo
    }

    [SerializeField] private EndingVersion endingVersion;
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private PlayerMovement player;

    private bool isRunning;
    private bool playerNearby;
    private bool playerWasMovable;
    private GameObject interactionPrompt;
    private Behaviour[] lockedMenus;
    private string endingScene;

    private void Awake()
    {
        dialogueRunner.AddCommandHandler<string>("ending_outcome", SelectOutcome);
        fadeImage.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (playOnStart)
        {
            BeginEncounter();
        }
        else if (player != null)
        {
            var ui = gameObject.AddComponent<TestUI>();
            ui.Initialize(false);
            ui.Root.GetComponent<Canvas>().sortingOrder = 90;
            var label = ui.Label(ui.Root, "Press W to look at the altar", 0, 0, 720f, 55f, 23);
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 70f);
            label.alignment = TMPro.TextAlignmentOptions.Center;
            interactionPrompt = label.gameObject;
            interactionPrompt.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (player != null && other.gameObject == player.gameObject)
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (player != null && other.gameObject == player.gameObject)
        {
            playerNearby = false;
        }
    }

    private void Update()
    {
        if (interactionPrompt == null)
        {
            return;
        }

        bool ready = playerNearby && player.canMove && !isRunning && !dialogueRunner.IsDialogueRunning &&
                    Time.timeScale > 0f;
        interactionPrompt.SetActive(ready);
        if (ready && Input.GetKeyDown(KeyCode.W))
        {
            BeginEncounter();
        }
    }

    public void BeginEncounter()
    {
        var version = endingVersion == EndingVersion.StoryChoices
            ? (EndingScores.GetEnding() == 1 ? EndingVersion.EndingOne : EndingVersion.EndingTwo)
            : endingVersion;
        if (version == EndingVersion.EndingOne)
        {
            BeginEndingOne();
        }
        else if (version == EndingVersion.EndingTwo)
        {
            BeginEndingTwo();
        }
    }

    public void BeginEndingOne()
    {
        PlayEnding("EntityEndingOne").Forget();
    }

    public void BeginEndingTwo()
    {
        PlayEnding("EntityEndingTwo").Forget();
    }

    private void SelectOutcome(string outcome)
    {
        if (outcome == "villagers")
        {
            endingScene = "EndingVillageSacrifice";
        }
        else if (outcome == "kai")
        {
            endingScene = "EndingKaiSacrifice";
        }
        else if (outcome == "office")
        {
            endingScene = "EndingOffice";
        }
        else
        {
            throw new System.ArgumentException("Unknown ending outcome: " + outcome);
        }
    }

    private async YarnTask PlayEnding(string node)
    {
        if (isRunning || dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        isRunning = true;
        LockControls();
        endingScene = null;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        try
        {
            await dialogueRunner.StartDialogue(node);
            await dialogueRunner.DialogueTask;
            if (this == null || dialogueRunner == null || fadeImage == null ||
                !Application.isPlaying || !isActiveAndEnabled)
            {
                return;
            }

            if (string.IsNullOrEmpty(endingScene))
            {
                throw new System.InvalidOperationException("The entity conversation did not select an ending.");
            }

            fadeImage.gameObject.SetActive(true);
            float timer = 0f;
            while (this != null && fadeImage != null && timer < fadeDuration)
            {
                timer += Time.unscaledDeltaTime;
                Color color = fadeImage.color;
                color.a = Mathf.Clamp01(timer / fadeDuration);
                fadeImage.color = color;
                await YarnTask.Yield();
            }

            if (this != null)
            {
                SceneManager.LoadScene(endingScene);
            }
        }
        catch (System.Exception exception)
        {
            if (this != null && dialogueRunner != null && fadeImage != null &&
                Application.isPlaying && isActiveAndEnabled)
            {
                isRunning = false;
                UnlockControls();
                fadeImage.gameObject.SetActive(false);
                Debug.LogException(exception, this);
            }
        }
    }

    private void LockControls()
    {
        if (player == null)
        {
            return;
        }

        playerWasMovable = player.canMove;
        player.canMove = false;
        if (player.TryGetComponent(out Rigidbody2D body))
        {
            body.linearVelocity = Vector2.zero;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        var menus = new System.Collections.Generic.List<Behaviour>();
        foreach (var menu in FindObjectsByType<PauseMenuController>(FindObjectsInactive.Exclude))
        {
            if (menu.isActiveAndEnabled)
            {
                menus.Add(menu);
            }
        }

        foreach (var board in FindObjectsByType<ClueBoardUI>(FindObjectsInactive.Exclude))
        {
            if (board.isActiveAndEnabled)
            {
                menus.Add(board);
            }
        }

        lockedMenus = menus.ToArray();
        foreach (var menu in lockedMenus)
        {
            menu.enabled = false;
        }
    }

    private void UnlockControls()
    {
        if (lockedMenus == null)
        {
            return;
        }

        if (player != null)
        {
            player.canMove = playerWasMovable;
        }

        foreach (var menu in lockedMenus)
        {
            if (menu != null)
            {
                menu.enabled = true;
            }
        }

        lockedMenus = null;
    }

    private void OnDisable()
    {
        UnlockControls();
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.RemoveCommandHandler("ending_outcome");
        }
    }
}
