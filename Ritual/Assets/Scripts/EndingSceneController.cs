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

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        endingPanel.SetActive(false);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private async void Start()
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
