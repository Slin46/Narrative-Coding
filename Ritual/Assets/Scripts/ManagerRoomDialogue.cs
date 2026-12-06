using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using Yarn.Unity;

public class ManagerRoomDialogue : MonoBehaviour
{
    public GameObject hidePrompt;
    public PlayerMovement playerMovement;
    public DialogueRunner dialogueRunner;
    public SceneManagerScript sceneManager;
    public Item_Cam_Rig cameraRig;
    public CinemachineCamera playerCamera;
    public CinemachineBrain cameraBrain;
    public float waitTime = 10f;
    public bool waitForAltarPhoto;
    public string conversation = "ManagerRoomConversation";
    public bool returnToGuestRoom = true;
    public Transform leavingNPC;
    public Transform npcExit;
    public float npcWalkSpeed = 3f;
    public bool Finished { get; private set; }

    IEnumerator Start()
    {
        hidePrompt.SetActive(false);
        if (waitForAltarPhoto)
        {
            yield return new WaitUntil(() => ClueBoardUI.fourthClueUnlocked &&
                playerMovement.canMove && !dialogueRunner.IsDialogueRunning);
        }
        yield return new WaitForSeconds(waitTime);
        yield return new WaitUntil(() => playerMovement.canMove && !dialogueRunner.IsDialogueRunning);
        hidePrompt.SetActive(true);
        yield return new WaitUntil(() => Time.timeScale > 0f && playerMovement.canMove &&
            !dialogueRunner.IsDialogueRunning && Input.GetKeyDown(KeyCode.S));
        hidePrompt.SetActive(false);
        RunConversation().Forget();
    }

    async YarnTask RunConversation()
    {
        Animator animator = playerMovement.GetComponent<Animator>();
        PlayerCamera playerFollow = Camera.main.GetComponent<PlayerCamera>();
        playerMovement.canMove = false;
        playerMovement.enabled = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsCrouching", true);

        try
        {
            if (cameraRig != null)
            {
                playerCamera.transform.position = Camera.main.transform.position;
                playerFollow.enabled = false;
                cameraBrain.enabled = true;
                await YarnTask.WaitUntil(() => cameraBrain.ActiveVirtualCamera == playerCamera);
                cameraRig.cam_move("item");
            }

            await dialogueRunner.StartDialogue(conversation);
            await dialogueRunner.DialogueTask;

            if (conversation == "ManagerRoomConversation")
            {
                ClueBoardUI clueBoard = FindFirstObjectByType<ClueBoardUI>();
                if (clueBoard != null)
                {
                    clueBoard.UnlockFifthClue();
                }
            }
            else if (conversation == "RadioRoomConversation")
            {
                ClueBoardUI clueBoard = FindFirstObjectByType<ClueBoardUI>();
                if (clueBoard != null)
                {
                    clueBoard.UnlockSixthClue();
                }
            }
            else if (conversation == "Butcher")
            {
                ClueBoardUI clueBoard = FindFirstObjectByType<ClueBoardUI>();
                if (clueBoard != null)
                {
                    clueBoard.UnlockTwelfthClue();
                }
            }

            if (leavingNPC != null && npcExit != null)
            {
                while (leavingNPC != null && Vector3.Distance(leavingNPC.position, npcExit.position) > 0.01f)
                {
                    leavingNPC.position = Vector3.MoveTowards(leavingNPC.position, npcExit.position, npcWalkSpeed * Time.deltaTime);
                    await YarnTask.Yield();
                }

                if (leavingNPC != null)
                {
                    leavingNPC.gameObject.SetActive(false);
                }
            }
        }
        finally
        {
            if (cameraRig != null)
            {
                cameraRig.cam_move("return");
                await YarnTask.WaitUntil(() => cameraBrain == null ||
                    (cameraBrain.ActiveVirtualCamera == playerCamera && !cameraBrain.IsBlending));

                if (cameraBrain != null)
                {
                    cameraBrain.enabled = false;
                }

                if (playerFollow != null)
                {
                    playerFollow.enabled = true;
                }
            }

            if (playerMovement != null)
            {
                animator.SetBool("IsCrouching", false);
                playerMovement.canMove = true;
                playerMovement.enabled = true;
            }
        }

        Finished = true;

        if (this != null && returnToGuestRoom)
        {
            sceneManager.ReturnToGuestRoom();
        }
    }
}
