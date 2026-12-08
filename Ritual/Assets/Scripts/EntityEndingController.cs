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

    private bool isRunning;
    private string endingScene;

    private void Awake()
    {
        dialogueRunner.AddCommandHandler<string>("ending_outcome", SelectOutcome);
        fadeImage.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (playOnStart) BeginEncounter();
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
                fadeImage.gameObject.SetActive(false);
                Debug.LogException(exception, this);
            }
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
