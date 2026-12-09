using UnityEngine;
using Yarn.Unity;

public class VillageOpening : MonoBehaviour
{
    public static bool hasVisited;
    public GameObject openingPanel;
    public GameObject openingBackground;
    public GameObject controlsPrompt;
    public GameObject controlsPanel;
    public DialogueRunner dialogueRunner;
    public PlayerMovement playerMovement;
    public GuestHouseEnter guestHouseDoor;
    public GuestHouseEnter radioRoomDoor;
    public GuestHouseEnter farmDoor;
    public GuestHouseEnter templeDoor;
    public Transform farmReturnSpawn;
    public SceneManagerScript sceneManager;

    private bool waitingForControls;

    void Awake()
    {
        hasVisited = hasVisited || ClueBoardUI.fifthClueUnlocked;
        bool firstVisit = !hasVisited && farmDoor == null;

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        if (controlsPrompt != null)
        {
            controlsPrompt.SetActive(false);
        }

        guestHouseDoor.canEnter = false;
        radioRoomDoor.canEnter = false;
        if (templeDoor != null)
        {
            templeDoor.canEnter = false;
        }

        sceneManager.exitDoor = guestHouseDoor;
        openingBackground.SetActive(!hasVisited && farmDoor == null);

        if (ClueBoardUI.fifteenthClueUnlocked && templeDoor != null && farmReturnSpawn != null)
        {
            hasVisited = true;
            dialogueRunner.autoStart = false;
            openingBackground.SetActive(false);
            sceneManager.exitDoor = templeDoor;
            playerMovement.transform.SetPositionAndRotation(farmReturnSpawn.position, farmReturnSpawn.rotation);
            playerMovement.canMove = true;
            if (Camera.main != null)
            {
                Vector3 position = Camera.main.transform.position;
                position.x = farmReturnSpawn.position.x;
                Camera.main.transform.position = position;
            }
            openingPanel.SetActive(false);
            templeDoor.CanEnter();
            return;
        }

        if (farmDoor != null)
        {
            farmDoor.canEnter = false;
            dialogueRunner.startNode = "Act2Village";
            sceneManager.exitDoor = farmDoor;
            playerMovement.transform.SetPositionAndRotation(
                radioRoomDoor.spawnPoint.position, radioRoomDoor.spawnPoint.rotation);
        }
        else if (hasVisited)
        {
            dialogueRunner.startNode = "VillageReturn";
            sceneManager.exitDoor = radioRoomDoor;
            playerMovement.transform.SetPositionAndRotation(
                guestHouseDoor.spawnPoint.position, guestHouseDoor.spawnPoint.rotation);
        }

        hasVisited = true;
        waitingForControls = firstVisit && controlsPanel != null;
        dialogueRunner.autoStart = true;
        openingPanel.SetActive(true);
        playerMovement.canMove = false;
        dialogueRunner.onDialogueComplete.AddListener(ClosePanel);
    }

    public void DismissControls()
    {
        if (!waitingForControls || controlsPanel == null || !controlsPanel.activeSelf || Time.timeScale == 0f)
        {
            return;
        }

        waitingForControls = false;
        controlsPanel.SetActive(false);
        EnableExploration();
    }

    void ClosePanel()
    {
        if (dialogueRunner.startNode == "VillageOpening")
        {
            ClueBoardUI clueBoard = FindFirstObjectByType<ClueBoardUI>();
            if (clueBoard != null)
            {
                clueBoard.UnlockFirstClue();
            }
        }

        openingPanel.SetActive(false);
        dialogueRunner.onDialogueComplete.RemoveListener(ClosePanel);

        if (waitingForControls)
        {
            controlsPanel.SetActive(true);
            return;
        }

        EnableExploration();
    }

    private void EnableExploration()
    {
        if (controlsPrompt != null)
        {
            controlsPrompt.SetActive(sceneManager.exitDoor == guestHouseDoor);
        }
        playerMovement.canMove = true;
        sceneManager.exitDoor.CanEnter();
    }
}
