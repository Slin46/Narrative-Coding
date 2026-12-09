using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSave
{
    private const string SceneKey = "Save.Scene";
    private const string PositionXKey = "Save.PositionX";
    private const string PositionYKey = "Save.PositionY";
    private const string PositionZKey = "Save.PositionZ";
    private const string FirstClueKey = "Save.FirstClue";
    private const string SecondClueKey = "Save.SecondClue";
    private const string ThirdClueKey = "Save.ThirdClue";
    private const string FourthClueKey = "Save.FourthClue";
    private const string FifthClueKey = "Save.FifthClue";
    private const string SixthClueKey = "Save.SixthClue";
    private const string SeventhClueKey = "Save.SeventhClue";
    private const string EighthClueKey = "Save.EighthClue";
    private const string NinthClueKey = "Save.NinthClue";
    private const string TenthClueKey = "Save.TenthClue";
    private const string EleventhClueKey = "Save.EleventhClue";
    private const string TwelfthClueKey = "Save.TwelfthClue";
    private const string ThirteenthClueKey = "Save.ThirteenthClue";
    private const string FourteenthClueKey = "Save.FourteenthClue";
    private const string FifteenthClueKey = "Save.FifteenthClue";
    private const string SixteenthClueKey = "Save.SixteenthClue";
    private const string UnreadClueKey = "Save.UnreadClue";
    private const string EndingChoicesKey = "Save.EndingChoices";
    private const string SleptKey = "Save.Slept";
    private const string GirlStayedBehindKey = "Save.GirlStayedBehind";
    private const string TempleAltarPuzzleKey = "Save.TempleAltarPuzzleSolved";

    private static Vector3 savedPosition;
    private static bool shouldRestorePosition;
    public static bool TempleAltarPuzzleSolved
    {
        get; set;
    }

    public static bool IsRestoring
    {
        get
        {
            return shouldRestorePosition;
        }
    }

    public static bool HasSave()
    {
        return PlayerPrefs.HasKey(SceneKey);
    }

    public static void Save(string sceneName, Vector3 playerPosition)
    {
        PlayerPrefs.SetString(SceneKey, sceneName);
        PlayerPrefs.SetFloat(PositionXKey, playerPosition.x);
        PlayerPrefs.SetFloat(PositionYKey, playerPosition.y);
        PlayerPrefs.SetFloat(PositionZKey, playerPosition.z);
        PlayerPrefs.SetInt(FirstClueKey, ClueBoardUI.firstClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(SecondClueKey, ClueBoardUI.secondClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(ThirdClueKey, ClueBoardUI.thirdClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(FourthClueKey, ClueBoardUI.fourthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(FifthClueKey, ClueBoardUI.fifthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(SixthClueKey, ClueBoardUI.sixthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(SeventhClueKey, ClueBoardUI.seventhClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(EighthClueKey, ClueBoardUI.eighthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(NinthClueKey, ClueBoardUI.ninthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(TenthClueKey, ClueBoardUI.tenthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(EleventhClueKey, ClueBoardUI.eleventhClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(TwelfthClueKey, ClueBoardUI.twelfthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(ThirteenthClueKey, ClueBoardUI.thirteenthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(FourteenthClueKey, ClueBoardUI.fourteenthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(FifteenthClueKey, ClueBoardUI.fifteenthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(SixteenthClueKey, ClueBoardUI.sixteenthClueUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(UnreadClueKey, ClueBoardUI.hasUnreadClue ? 1 : 0);
        PlayerPrefs.SetString(EndingChoicesKey, EndingScores.Serialize());
        PlayerPrefs.SetInt(SleptKey, BedTrigger.hasSlept ? 1 : 0);
        PlayerPrefs.SetInt(GirlStayedBehindKey, BasementGirlFollower.HasStayedBehind ? 1 : 0);
        PlayerPrefs.SetInt(TempleAltarPuzzleKey, TempleAltarPuzzleSolved ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ContinueGame()
    {
        if (!HasSave())
        {
            return;
        }

        savedPosition = new Vector3(
            PlayerPrefs.GetFloat(PositionXKey),
            PlayerPrefs.GetFloat(PositionYKey),
            PlayerPrefs.GetFloat(PositionZKey));

        ClueBoardUI.firstClueUnlocked = PlayerPrefs.GetInt(FirstClueKey, 0) == 1;
        ClueBoardUI.secondClueUnlocked = PlayerPrefs.GetInt(SecondClueKey, 0) == 1;
        ClueBoardUI.thirdClueUnlocked = PlayerPrefs.GetInt(ThirdClueKey, 0) == 1;
        ClueBoardUI.fourthClueUnlocked = PlayerPrefs.GetInt(FourthClueKey, 0) == 1;
        ClueBoardUI.fifthClueUnlocked = PlayerPrefs.GetInt(FifthClueKey, 0) == 1;
        ClueBoardUI.sixthClueUnlocked = PlayerPrefs.GetInt(SixthClueKey, 0) == 1;
        ClueBoardUI.seventhClueUnlocked = PlayerPrefs.GetInt(SeventhClueKey, 0) == 1;
        ClueBoardUI.eighthClueUnlocked = PlayerPrefs.GetInt(EighthClueKey, 0) == 1;
        ClueBoardUI.ninthClueUnlocked = PlayerPrefs.GetInt(NinthClueKey, 0) == 1;
        ClueBoardUI.tenthClueUnlocked = PlayerPrefs.GetInt(TenthClueKey, 0) == 1;
        ClueBoardUI.eleventhClueUnlocked = PlayerPrefs.GetInt(EleventhClueKey, 0) == 1;
        ClueBoardUI.twelfthClueUnlocked = PlayerPrefs.GetInt(TwelfthClueKey, 0) == 1;
        ClueBoardUI.thirteenthClueUnlocked = PlayerPrefs.GetInt(ThirteenthClueKey, 0) == 1;
        ClueBoardUI.fourteenthClueUnlocked = PlayerPrefs.GetInt(FourteenthClueKey, 0) == 1;
        ClueBoardUI.fifteenthClueUnlocked = PlayerPrefs.GetInt(FifteenthClueKey, 0) == 1;
        ClueBoardUI.sixteenthClueUnlocked = PlayerPrefs.GetInt(SixteenthClueKey, 0) == 1;
        ClueBoardUI.hasUnreadClue = PlayerPrefs.GetInt(UnreadClueKey, 0) == 1;
        EndingScores.Restore(PlayerPrefs.GetString(EndingChoicesKey, ""));
        BedTrigger.hasSlept = PlayerPrefs.GetInt(SleptKey, ClueBoardUI.sixthClueUnlocked ? 1 : 0) == 1;
        BedTrigger.canSleep = ClueBoardUI.fifthClueUnlocked && !BedTrigger.hasSlept;
        BasementGirlFollower.HasStayedBehind = PlayerPrefs.GetInt(GirlStayedBehindKey,
            ClueBoardUI.fourteenthClueUnlocked ? 1 : 0) == 1;
        TempleAltarPuzzleSolved = PlayerPrefs.GetInt(TempleAltarPuzzleKey, 0) == 1;
        shouldRestorePosition = true;
        SceneManager.sceneLoaded += RestorePlayerPosition;
        SceneManager.LoadScene(PlayerPrefs.GetString(SceneKey));
    }

    private static void RestorePlayerPosition(Scene scene, LoadSceneMode mode)
    {
        if (!shouldRestorePosition)
        {
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = savedPosition;
        }

        shouldRestorePosition = false;
        SceneManager.sceneLoaded -= RestorePlayerPosition;
    }
}
