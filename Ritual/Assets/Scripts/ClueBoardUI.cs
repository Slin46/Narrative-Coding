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
    public static bool fifteenthClueUnlocked;
    public static bool sixteenthClueUnlocked;
    public static bool hasUnreadClue;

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
    [SerializeField] private GameObject fifteenthClue;
    [SerializeField] private GameObject sixteenthClue;

    private bool audioWasPaused;
    private ButtonGlow boardGlow;

    public bool IsOpen => boardPanel.activeSelf;

    private void Awake()
    {
        boardPanel.SetActive(false);
        boardGlow = boardButton.GetComponent<ButtonGlow>();
        boardGlow.glowEnabled = hasUnreadClue;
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
        fifteenthClue.SetActive(fifteenthClueUnlocked);
        sixteenthClue.SetActive(sixteenthClueUnlocked);
        boardButton.onClick.AddListener(ToggleBoard);
        boardButton.transform.SetAsLastSibling();
        if (hasUnreadClue)
        {
            ClueNotification.Show((RectTransform)boardButton.transform);
        }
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
        if (!enabled)
        {
            return;
        }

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
        fifteenthClue.SetActive(fifteenthClueUnlocked);
        sixteenthClue.SetActive(sixteenthClueUnlocked);
        boardPanel.SetActive(true);
        boardButton.transform.SetAsLastSibling();
    }

    public void ReadClue()
    {
        hasUnreadClue = false;
        boardGlow.glowEnabled = false;
        ClueNotification.Hide();
    }

    public void UnlockFirstClue()
    {
        if (!firstClueUnlocked)
        {
            NotifyNewClue();
        }
        firstClueUnlocked = true;
        firstClue.SetActive(true);
    }

    public void UnlockSecondClue()
    {
        if (!secondClueUnlocked)
        {
            NotifyNewClue();
        }
        secondClueUnlocked = true;
        secondClue.SetActive(true);
    }

    public void UnlockThirdClue()
    {
        if (!thirdClueUnlocked)
        {
            NotifyNewClue();
        }
        thirdClueUnlocked = true;
        thirdClue.SetActive(true);
    }

    public void UnlockFourthClue()
    {
        if (!fourthClueUnlocked)
        {
            NotifyNewClue();
        }
        fourthClueUnlocked = true;
        fourthClue.SetActive(true);
    }

    public void UnlockFifthClue()
    {
        if (!fifthClueUnlocked)
        {
            NotifyNewClue();
        }
        fifthClueUnlocked = true;
        fifthClue.SetActive(true);
    }

    public void UnlockSixthClue()
    {
        if (!sixthClueUnlocked)
        {
            NotifyNewClue();
        }
        sixthClueUnlocked = true;
        sixthClue.SetActive(true);
    }

    public void UnlockSeventhClue()
    {
        if (!seventhClueUnlocked)
        {
            NotifyNewClue();
        }
        seventhClueUnlocked = true;
        seventhClue.SetActive(true);
    }

    public void UnlockEighthClue()
    {
        if (!eighthClueUnlocked)
        {
            NotifyNewClue();
        }
        eighthClueUnlocked = true;
        eighthClue.SetActive(true);
    }

    public void UnlockNinthClue()
    {
        if (!ninthClueUnlocked)
        {
            NotifyNewClue();
        }
        ninthClueUnlocked = true;
        ninthClue.SetActive(true);
    }

    public void UnlockTenthClue()
    {
        if (!tenthClueUnlocked)
        {
            NotifyNewClue();
        }
        tenthClueUnlocked = true;
        tenthClue.SetActive(true);
    }

    public void UnlockEleventhClue()
    {
        if (!eleventhClueUnlocked)
        {
            NotifyNewClue();
        }
        eleventhClueUnlocked = true;
        eleventhClue.SetActive(true);
    }

    public void UnlockTwelfthClue()
    {
        if (!twelfthClueUnlocked)
        {
            NotifyNewClue();
        }
        twelfthClueUnlocked = true;
        twelfthClue.SetActive(true);
    }

    public void UnlockThirteenthClue()
    {
        if (!thirteenthClueUnlocked)
        {
            NotifyNewClue();
        }
        thirteenthClueUnlocked = true;
        thirteenthClue.SetActive(true);
    }

    public void UnlockFourteenthClue()
    {
        if (!fourteenthClueUnlocked)
        {
            NotifyNewClue();
        }
        fourteenthClueUnlocked = true;
        fourteenthClue.SetActive(true);
    }

    public void UnlockFifteenthClue()
    {
        if (!fifteenthClueUnlocked)
        {
            NotifyNewClue();
        }
        fifteenthClueUnlocked = true;
        fifteenthClue.SetActive(true);
    }

    public void UnlockSixteenthClue()
    {
        if (!sixteenthClueUnlocked)
        {
            NotifyNewClue();
        }
        sixteenthClueUnlocked = true;
        sixteenthClue.SetActive(true);
    }

    private void NotifyNewClue()
    {
        hasUnreadClue = true;
        boardGlow.glowEnabled = hasUnreadClue;
        ClueNotification.Show((RectTransform)boardButton.transform);
    }

    private void CloseBoard()
    {
        boardPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = audioWasPaused;
    }
}
