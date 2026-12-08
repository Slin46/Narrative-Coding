using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneManagerScript : MonoBehaviour
{
    public GuestHouseEnter exitDoor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetProgress()
    {
        BedTrigger.canSleep = false;
        BedTrigger.hasSlept = false;
        VillageOpening.hasVisited = false;
        PhoneTrigger.hasEntered = false;
        EndingScores.Reset();
        BasementGirlFollower.HasStayedBehind = false;
        GameSave.TempleAltarPuzzleSolved = false;
        ClueBoardUI.firstClueUnlocked = false;
        ClueBoardUI.secondClueUnlocked = false;
        ClueBoardUI.thirdClueUnlocked = false;
        ClueBoardUI.fourthClueUnlocked = false;
        ClueBoardUI.fifthClueUnlocked = false;
        ClueBoardUI.sixthClueUnlocked = false;
        ClueBoardUI.seventhClueUnlocked = false;
        ClueBoardUI.eighthClueUnlocked = false;
        ClueBoardUI.ninthClueUnlocked = false;
        ClueBoardUI.tenthClueUnlocked = false;
        ClueBoardUI.eleventhClueUnlocked = false;
        ClueBoardUI.twelfthClueUnlocked = false;
        ClueBoardUI.thirteenthClueUnlocked = false;
        ClueBoardUI.fourteenthClueUnlocked = false;
        ClueBoardUI.fifteenthClueUnlocked = false;
        ClueBoardUI.sixteenthClueUnlocked = false;
        ClueBoardUI.hasUnreadClue = false;
        ClueNotification.Hide();
    }

    void Awake()
    {
        if ((gameObject.scene.name == "Office" && !GameSave.IsRestoring) || gameObject.scene.name == "StartScene")
        {
            ResetProgress();
        }
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "StartScene" || gameObject.name != "SceneManager")
        {
            return;
        }

        GameObject resumeObject = GameObject.Find("resume game");
        if (resumeObject == null)
        {
            return;
        }

        Button resumeButton = resumeObject.GetComponent<Button>();
        resumeButton.interactable = GameSave.HasSave();
        resumeButton.onClick.AddListener(ContinueGame);
    }

    public void NewGame()
    {
        ResetProgress();
        //press new game button will load build index 1
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene("ContentWarning");
    }

    public void QuitGame()
    {
        //press quit button will close game 
        Application.Quit();
        Debug.Log("Application Closing...");
    }
    public void NextScene()
    {
        if (exitDoor != null)
        {
            if (!exitDoor.canEnter) return;
            if (SceneManager.GetActiveScene().name != "Office")
                GameAudio.PlayEffect(SceneManager.GetActiveScene().name == "GuestHouse" && exitDoor.destinationSceneName == "GuestRoom" ? "Stairs" : "Door");
            SceneManager.LoadScene(exitDoor.destinationSceneName);
            return;
        }

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex + 1);
    }

    public void ReturnToGuestRoom()
    {
        BedTrigger.canSleep = true;
        SceneManager.LoadScene("GuestRoom");
    }

    public void ReturnToMainMenu()
    {
        //press return to main menu button will load main menu scene and pause audio and set time scale to 1
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(0);
    }

    public void ContinueGame()
    {
        GameSave.ContinueGame();
    }
}
