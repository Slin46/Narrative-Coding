using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButcherHiding : MonoBehaviour
{
    public ManagerRoomDialogue conversation;
    public PlayerMovement playerMovement;
    public SpriteRenderer playerSprite;
    public SpriteRenderer butcherSprite;
    public Transform caughtPoint;
    public ClueBoardUI clueBoard;
    public PauseMenuController pauseMenu;
    public Button[] hudButtons;
    public CanvasGroup gameOverPanel;
    public int hidingOrder = 5;
    public float fadeDuration = 0.6f;
    public float gameOverDuration = 3.5f;
    public bool Hidden
    {
        get;
        private set;
    }
    public bool Safe
    {
        get;
        private set;
    }
    public bool Failed
    {
        get;
        private set;
    }

    private int standingOrder;
    private Animator playerAnimator;
    private Animator butcherAnimator;
    private Camera playerCamera;
    private readonly Plane[] viewPlanes = new Plane[6];
    private readonly List<Vector2> shapePoints = new List<Vector2>();
    private readonly Dictionary<Sprite, Bounds> spriteBounds = new Dictionary<Sprite, Bounds>();

    public bool CanHide => !Hidden && !Safe && !Failed && Time.timeScale > 0f &&
        playerMovement.canMove && !conversation.dialogueRunner.IsDialogueRunning &&
        !clueBoard.IsOpen && !pauseMenu.IsOpen &&
        playerMovement.transform.position.x <= transform.position.x &&
        playerMovement.transform.position.x > caughtPoint.position.x;

    void Awake()
    {
        standingOrder = playerSprite.sortingOrder;
        playerAnimator = playerMovement.GetComponent<Animator>();
        butcherAnimator = butcherSprite.GetComponent<Animator>();
        playerCamera = Camera.main;
        conversation.hidePrompt.SetActive(false);
        gameOverPanel.alpha = 0f;
        gameOverPanel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Failed || Safe)
        {
            return;
        }

        if (Hidden)
        {
            if (Time.timeScale > 0f && !conversation.dialogueRunner.IsDialogueRunning &&
                (!butcherSprite.gameObject.activeInHierarchy ||
                (butcherAnimator.GetBool("IsWalking") &&
                butcherSprite.transform.position.x > playerMovement.transform.position.x && !ButcherVisible())))
            {
                AllowStand();
            }
            else if (Time.timeScale > 0f && Input.GetKeyDown(KeyCode.W))
            {
                GetCaught();
            }
            return;
        }

        conversation.hidePrompt.SetActive(CanHide);
        if (Time.timeScale <= 0f || !playerMovement.canMove || clueBoard.IsOpen ||
            pauseMenu.IsOpen || conversation.dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        if (playerMovement.transform.position.x <= caughtPoint.position.x)
        {
            GetCaught();
        }
        else if (CanHide && Input.GetKeyDown(KeyCode.S))
        {
            Hide();
        }
    }

    public void Hide()
    {
        if (!CanHide)
        {
            return;
        }

        Hidden = true;
        conversation.hidePrompt.SetActive(false);
        playerSprite.sortingOrder = hidingOrder;
        conversation.BeginConversation();
    }

    public void AllowStand()
    {
        if (Safe || Failed)
        {
            return;
        }

        Safe = true;
        Hidden = false;
        conversation.hidePrompt.SetActive(false);
        playerSprite.sortingOrder = standingOrder;
        playerAnimator.SetBool("IsCrouching", false);
        playerMovement.canMove = true;
        playerMovement.enabled = true;
        clueBoard.UnlockTwelfthClue();
    }

    public void GetCaught()
    {
        if (Failed || Safe)
        {
            return;
        }

        Failed = true;
        Hidden = false;
        playerSprite.sortingOrder = standingOrder;
        playerAnimator.SetBool("IsCrouching", false);
        if (conversation.dialogueRunner.IsDialogueRunning)
        {
            conversation.dialogueRunner.Stop();
        }

        StartCoroutine(RestartScene());
    }

    bool ButcherVisible()
    {
        Sprite sprite = butcherSprite.sprite;
        if (!spriteBounds.TryGetValue(sprite, out Bounds bounds))
        {
            bool first = true;
            for (int i = 0; i < sprite.GetPhysicsShapeCount(); i++)
            {
                sprite.GetPhysicsShape(i, shapePoints);
                foreach (Vector2 point in shapePoints)
                {
                    if (first)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        first = false;
                    }
                    else
                    {
                        bounds.Encapsulate(point);
                    }
                }
            }
            if (first)
            {
                bounds = sprite.bounds;
            }

            spriteBounds.Add(sprite, bounds);
        }

        Vector3 center = bounds.center;
        if (butcherSprite.flipX)
        {
            center.x = -center.x;
        }

        if (butcherSprite.flipY)
        {
            center.y = -center.y;
        }

        bounds = new Bounds(butcherSprite.transform.TransformPoint(center),
                    Vector3.Scale(bounds.size, butcherSprite.transform.lossyScale));
        GeometryUtility.CalculateFrustumPlanes(playerCamera, viewPlanes);
        return GeometryUtility.TestPlanesAABB(viewPlanes, bounds);
    }

    IEnumerator RestartScene()
    {
        conversation.hidePrompt.SetActive(false);
        playerMovement.canMove = false;
        playerMovement.enabled = false;
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        playerAnimator.SetBool("IsWalking", false);
        pauseMenu.enabled = false;
        clueBoard.enabled = false;
        foreach (Button button in hudButtons)
        {
            button.interactable = false;
        }

        gameOverPanel.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            gameOverPanel.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }
        gameOverPanel.alpha = 1f;
        yield return new WaitForSecondsRealtime(gameOverDuration);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.name);
    }
}
