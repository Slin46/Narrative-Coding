using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

public class EndingSceneController : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string dialogueNode;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Image secondEndingImage;
    [SerializeField] private KaiEndingIntro kaiIntro;

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        endingPanel.SetActive(false);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private IEnumerator Start()
    {
        // Hide the persistent prompt after any clue board has initialized in Awake.
        ClueNotification.Hide();

        if (secondEndingImage != null)
        {
            yield return new WaitForSecondsRealtime(1f);
            secondEndingImage.enabled = true;
            secondEndingImage.canvasRenderer.SetAlpha(0f);
            const float transitionSeconds = 2f;
            secondEndingImage.CrossFadeAlpha(1f, transitionSeconds, true);
            yield return new WaitForSecondsRealtime(transitionSeconds);
            secondEndingImage.canvasRenderer.SetAlpha(1f);
        }

        if (kaiIntro != null)
            yield return kaiIntro.Play();

        PlayEndingDialogue();
    }

    private async void PlayEndingDialogue()
    {
        try
        {
            await dialogueRunner.StartDialogue(dialogueNode);
            await dialogueRunner.DialogueTask;
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception, this);
        }
        finally
        {
            if (this != null)
            {
                endingPanel.SetActive(true);
            }
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("StartScene");
    }
}
