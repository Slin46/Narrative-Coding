using UnityEngine;
using UnityEngine.UI;

public class ClueBoardUI : MonoBehaviour
{
    public static bool firstClueUnlocked;
    public static bool secondClueUnlocked;
    public static bool thirdClueUnlocked;
    public static bool fourthClueUnlocked;
    public static bool fifthClueUnlocked;
    public static bool sixthClueUnlocked;
    public static bool seventhClueUnlocked;
    public static bool eighthClueUnlocked;
    public static bool ninthClueUnlocked;
    public static bool tenthClueUnlocked;
    public static bool eleventhClueUnlocked;
    public static bool twelfthClueUnlocked;
    public static bool thirteenthClueUnlocked;
    public static bool fourteenthClueUnlocked;

    [SerializeField] private GameObject boardPanel;
    [SerializeField] private Button boardButton;
    [SerializeField] private GameObject firstClue;
    [SerializeField] private GameObject secondClue;
    [SerializeField] private GameObject thirdClue;
    [SerializeField] private GameObject fourthClue;
    [SerializeField] private GameObject fifthClue;
    [SerializeField] private GameObject sixthClue;
    [SerializeField] private GameObject seventhClue;
    [SerializeField] private GameObject eighthClue;
    [SerializeField] private GameObject ninthClue;
    [SerializeField] private GameObject tenthClue;
    [SerializeField] private GameObject eleventhClue;
    [SerializeField] private GameObject twelfthClue;
    [SerializeField] private GameObject thirteenthClue;
    [SerializeField] private GameObject fourteenthClue;

    private bool audioWasPaused;

    public bool IsOpen => boardPanel.activeSelf;

    private void Awake()
    {
        boardPanel.SetActive(false);
        firstClue.SetActive(firstClueUnlocked);
        secondClue.SetActive(secondClueUnlocked);
        thirdClue.SetActive(thirdClueUnlocked);
        fourthClue.SetActive(fourthClueUnlocked);
        fifthClue.SetActive(fifthClueUnlocked);
        sixthClue.SetActive(sixthClueUnlocked);
        seventhClue.SetActive(seventhClueUnlocked);
        eighthClue.SetActive(eighthClueUnlocked);
        ninthClue.SetActive(ninthClueUnlocked);
        tenthClue.SetActive(tenthClueUnlocked);
        eleventhClue.SetActive(eleventhClueUnlocked);
        twelfthClue.SetActive(twelfthClueUnlocked);
        thirteenthClue.SetActive(thirteenthClueUnlocked);
        fourteenthClue.SetActive(fourteenthClueUnlocked);
        boardButton.onClick.AddListener(ToggleBoard);
        boardButton.transform.SetAsLastSibling();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleBoard();
        }
    }

    private void ToggleBoard()
    {
        if (boardPanel.activeSelf)
        {
            CloseBoard();
        }
        else
        {
            OpenBoard();
        }
    }

    private void OpenBoard()
    {
        PauseMenuController pauseMenu = FindFirstObjectByType<PauseMenuController>();
        if (pauseMenu != null && pauseMenu.IsOpen)
        {
            return;
        }

        audioWasPaused = AudioListener.pause;
        AudioListener.pause = true;
        Time.timeScale = 0f;
        firstClue.SetActive(firstClueUnlocked);
        secondClue.SetActive(secondClueUnlocked);
        thirdClue.SetActive(thirdClueUnlocked);
        fourthClue.SetActive(fourthClueUnlocked);
        fifthClue.SetActive(fifthClueUnlocked);
        sixthClue.SetActive(sixthClueUnlocked);
        seventhClue.SetActive(seventhClueUnlocked);
        eighthClue.SetActive(eighthClueUnlocked);
        ninthClue.SetActive(ninthClueUnlocked);
        tenthClue.SetActive(tenthClueUnlocked);
        eleventhClue.SetActive(eleventhClueUnlocked);
        twelfthClue.SetActive(twelfthClueUnlocked);
        thirteenthClue.SetActive(thirteenthClueUnlocked);
        fourteenthClue.SetActive(fourteenthClueUnlocked);
        boardPanel.SetActive(true);
        boardButton.transform.SetAsLastSibling();
    }

    public void UnlockFirstClue()
    {
        firstClueUnlocked = true;
        firstClue.SetActive(true);
    }

    public void UnlockSecondClue()
    {
        secondClueUnlocked = true;
        secondClue.SetActive(true);
    }

    public void UnlockThirdClue()
    {
        thirdClueUnlocked = true;
        thirdClue.SetActive(true);
    }

    public void UnlockFourthClue()
    {
        fourthClueUnlocked = true;
        fourthClue.SetActive(true);
    }

    public void UnlockFifthClue()
    {
        fifthClueUnlocked = true;
        fifthClue.SetActive(true);
    }

    public void UnlockSixthClue()
    {
        sixthClueUnlocked = true;
        sixthClue.SetActive(true);
    }

    public void UnlockSeventhClue()
    {
        seventhClueUnlocked = true;
        seventhClue.SetActive(true);
    }

    public void UnlockEighthClue()
    {
        eighthClueUnlocked = true;
        eighthClue.SetActive(true);
    }

    public void UnlockNinthClue()
    {
        ninthClueUnlocked = true;
        ninthClue.SetActive(true);
    }

    public void UnlockTenthClue()
    {
        tenthClueUnlocked = true;
        tenthClue.SetActive(true);
    }

    public void UnlockEleventhClue()
    {
        eleventhClueUnlocked = true;
        eleventhClue.SetActive(true);
    }

    public void UnlockTwelfthClue()
    {
        twelfthClueUnlocked = true;
        twelfthClue.SetActive(true);
    }

    public void UnlockThirteenthClue()
    {
        thirteenthClueUnlocked = true;
        thirteenthClue.SetActive(true);
    }

    public void UnlockFourteenthClue()
    {
        fourteenthClueUnlocked = true;
        fourteenthClue.SetActive(true);
    }

    private void CloseBoard()
    {
        boardPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = audioWasPaused;
    }
}
