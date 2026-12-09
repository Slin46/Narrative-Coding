using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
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
    public ButcherHiding butcherHiding;
    public bool Finished
    {
        get;
        private set;
    }
    public Slider crouchTimer;
    public CanvasGroup caughtPanel;
    public float crouchTime = 5f;

    [SerializeField] private SpriteRenderer curtainShadow;
    [SerializeField] private AudioClip approachingFootsteps;

    private const float PeakFootstepVolume = 0.8f;
    private AudioSource approachAudio;
    private bool running;
    private bool failed;

    public bool Failed => failed || (butcherHiding != null && butcherHiding.Failed);

    IEnumerator Start()
    {
        hidePrompt.SetActive(false);
        if (crouchTimer != null)
        {
            crouchTimer.gameObject.SetActive(false);
        }

        if (caughtPanel != null)
        {
            caughtPanel.gameObject.SetActive(false);
        }

        SetApproachProgress(0f);
        if ((conversation == "ManagerRoomConversation" && ClueBoardUI.fifthClueUnlocked) ||
            (conversation == "RadioRoomConversation" && ClueBoardUI.sixthClueUnlocked))
        {
            Finished = true;
            if (returnToGuestRoom)
            {
                BedTrigger.canSleep = !BedTrigger.hasSlept;
                sceneManager.exitDoor.CanEnter();
            }
            yield break;
        }
        if (butcherHiding != null)
        {
            if (ClueBoardUI.twelfthClueUnlocked)
            {
                leavingNPC.gameObject.SetActive(false);
                Finished = true;
                butcherHiding.AllowStand();
            }
            yield break;
        }
        if (waitForAltarPhoto)
        {
            yield return new WaitUntil(() => ClueBoardUI.fourthClueUnlocked &&
                playerMovement.canMove && !dialogueRunner.IsDialogueRunning);
        }
        if (curtainShadow != null || approachingFootsteps != null)
        {
            yield return PlayApproach();
        }
        else
        {
            yield return new WaitForSeconds(waitTime);
        }

        yield return new WaitUntil(() => playerMovement.canMove && !dialogueRunner.IsDialogueRunning);
        SetApproachProgress(1f);
        hidePrompt.SetActive(true);
        crouchTimer.gameObject.SetActive(true);
        float remaining = crouchTime;
        while (remaining > 0f && !running)
        {
            crouchTimer.value = remaining / crouchTime;
            if (Time.timeScale > 0f && playerMovement.canMove &&
                !dialogueRunner.IsDialogueRunning && Input.GetKeyDown(KeyCode.S))
            {
                BeginConversation();
                yield break;
            }
            remaining -= Time.deltaTime;
            yield return null;
        }
        if (!running)
        {
            FailEncounter();
        }
    }

    IEnumerator PlayApproach()
    {
        if (approachingFootsteps != null)
        {
            approachAudio = gameObject.AddComponent<AudioSource>();
            approachAudio.playOnAwake = false;
            approachAudio.clip = approachingFootsteps;
            approachAudio.loop = true;
            approachAudio.spatialBlend = 0f;
            approachAudio.pitch = 0.85f;
            approachAudio.volume = 0f;
            approachAudio.Play();
        }

        float elapsed = 0f;
        while (elapsed < waitTime)
        {
            SetApproachProgress(elapsed / waitTime);
            yield return null;
            elapsed += Time.deltaTime;
        }
    }

    void SetApproachProgress(float progress)
    {
        if (curtainShadow != null)
        {
            Color color = curtainShadow.color;
            color.a = Mathf.SmoothStep(0f, 1f, progress);
            curtainShadow.color = color;
            curtainShadow.enabled = progress > 0f;
        }

        if (approachAudio != null)
        {
            approachAudio.volume = PeakFootstepVolume * progress * progress;
        }
    }

    void OnDisable()
    {
        if (approachAudio != null)
        {
            approachAudio.Stop();
        }
    }

    void Update()
    {
        if (butcherHiding == null && running && !Finished && !failed &&
            Time.timeScale > 0f && Input.GetKeyDown(KeyCode.W))
        {
            FailEncounter();
        }
    }

    void FailEncounter()
    {
        if (failed)
        {
            return;
        }

        failed = true;
        if (approachAudio != null)
        {
            approachAudio.Stop();
        }

        hidePrompt.SetActive(false);
        crouchTimer.gameObject.SetActive(false);
        if (dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.Stop();
        }

        StartCoroutine(RestartEncounter());
    }

    IEnumerator RestartEncounter()
    {
        playerMovement.canMove = false;
        playerMovement.enabled = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        playerMovement.GetComponent<Animator>().SetBool("IsWalking", false);
        ClueBoardUI board = FindFirstObjectByType<ClueBoardUI>();
        PauseMenuController pause = FindFirstObjectByType<PauseMenuController>();
        if (board != null)
        {
            board.enabled = false;
        }

        if (pause != null)
        {
            pause.enabled = false;
        }

        caughtPanel.gameObject.SetActive(true);
        caughtPanel.transform.SetAsLastSibling();
        float timer = 0f;
        while (timer < 0.6f)
        {
            timer += Time.unscaledDeltaTime;
            caughtPanel.alpha = Mathf.Clamp01(timer / 0.6f);
            yield return null;
        }
        yield return new WaitForSecondsRealtime(3.5f);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.name);
    }

    public void BeginConversation()
    {
        if (running || Finished || Failed)
        {
            return;
        }

        running = true;
        if (approachAudio != null)
        {
            approachAudio.Stop();
        }

        hidePrompt.SetActive(false);
        if (crouchTimer != null)
        {
            crouchTimer.gameObject.SetActive(false);
        }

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
            if (this == null || Failed)
            {
                return;
            }

            running = false;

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

            if (leavingNPC != null && npcExit != null)
            {
                Animator leavingAnimator = leavingNPC.GetComponent<Animator>();
                if (leavingAnimator != null)
                {
                    leavingAnimator.SetBool("IsWalking", true);
                }

                while (leavingNPC != null && Vector3.Distance(leavingNPC.position, npcExit.position) > 0.01f)
                {
                    if (this == null || Failed)
                    {
                        return;
                    }

                    leavingNPC.position = Vector3.MoveTowards(leavingNPC.position, npcExit.position, npcWalkSpeed * Time.deltaTime);
                    await YarnTask.Yield();
                }

                if (leavingNPC != null)
                {
                    if (leavingAnimator != null)
                    {
                        leavingAnimator.SetBool("IsWalking", false);
                    }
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

            if (butcherHiding != null)
            {
                if (!butcherHiding.Safe)
                {
                    butcherHiding.AllowStand();
                }
            }
            else if (playerMovement != null && !Failed)
            {
                animator.SetBool("IsCrouching", false);
                playerMovement.canMove = true;
                playerMovement.enabled = true;
            }
        }

        if (this == null || Failed)
        {
            return;
        }

        SetApproachProgress(0f);
        Finished = true;
        running = false;

        if (this != null && returnToGuestRoom)
        {
            BedTrigger.canSleep = true;
            sceneManager.exitDoor.CanEnter();
        }
    }
}
