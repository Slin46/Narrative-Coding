using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

public class PigPhotoTrigger : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public GuestHouseEnter exitDoor;
    public PhotoFlash photoFlash;
    public ButtonGlow cameraGlow;
    public Button cameraButton;
    public Button clueButton;
    public Button pauseButton;
    public ClueBoardUI clueBoard;
    public PauseMenuController pauseMenu;
    public Canvas photoCanvas;
    public RectTransform photoImage;
    public CanvasGroup photoGroup;
    public GameObject photoPrompt;
    public Image blackout;
    public GameObject deathText;
    public bool pigFeedPhoto;
    public float fadeDuration = 1.2f;
    public float photoDisplayTime = 1.2f;
    public DialogueRunner dialogueRunner;

    private bool ready;
    private bool hasStarted;
    private bool waitingForPhoto;
    private bool photoCaptured;

    void Awake()
    {
        photoFlash.onPhotoTaken.AddListener(TakePhoto);
        cameraGlow.glowEnabled = false;
        photoImage.gameObject.SetActive(false);
        photoPrompt.SetActive(false);
        blackout.gameObject.SetActive(false);
        deathText.SetActive(false);
        exitDoor.canEnter = ClueBoardUI.eighthClueUnlocked && ClueBoardUI.ninthClueUnlocked;
    }

    IEnumerator Start()
    {
        if (pigFeedPhoto)
        {
            ready = true;
            yield break;
        }

        SetControls(false);
        yield return Fade(1f, 0f, 0.5f);
        blackout.gameObject.SetActive(false);
        if (!ClueBoardUI.eighthClueUnlocked)
        {
            yield return YarnTask.ToCoroutine(async () =>
            {
                await dialogueRunner.StartDialogue("FarmOpening");
                await dialogueRunner.DialogueTask;
            });
        }
        SetControls(true);
        ready = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            BeginPhoto();
        }
    }

    void Update()
    {
        if (ready && !hasStarted && !IsUnlocked() &&
            playerMovement.transform.position.x >= transform.position.x)
        {
            BeginPhoto();
        }
    }

    void BeginPhoto()
    {
        if (!ready || hasStarted || IsUnlocked() || !playerMovement.canMove ||
            Time.timeScale == 0f || (pigFeedPhoto && !ClueBoardUI.eighthClueUnlocked))
        {
            return;
        }

        hasStarted = true;
        StartCoroutine(RequestPhoto());
    }

    IEnumerator RequestPhoto()
    {
        SetControls(false);
        playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        yield return YarnTask.ToCoroutine(async () =>
        {
            await dialogueRunner.StartDialogue(pigFeedPhoto ? "PigFeedPhoto" : "FarmFiguresPhoto");
            await dialogueRunner.DialogueTask;
        });
        waitingForPhoto = true;
        photoFlash.SetAvailable(true);
    }

    void TakePhoto()
    {
        if (!waitingForPhoto || photoCaptured || Time.timeScale == 0f)
        {
            return;
        }

        photoFlash.SetAvailable(false);
        photoCaptured = true;
        waitingForPhoto = false;
        cameraGlow.glowEnabled = false;
        photoPrompt.SetActive(false);
        StartCoroutine(StorePhoto());
    }

    IEnumerator StorePhoto()
    {
        SetControls(false);
        photoCanvas.overrideSorting = true;
        yield return PhotoClueAnimation.Show(photoImage, photoGroup, clueButton,
            photoCanvas, photoDisplayTime, UnlockClue);
        photoCanvas.overrideSorting = false;
        exitDoor.canEnter = ClueBoardUI.eighthClueUnlocked && ClueBoardUI.ninthClueUnlocked;
        SetControls(true);
    }

    bool IsUnlocked()
    {
        return pigFeedPhoto ? ClueBoardUI.ninthClueUnlocked : ClueBoardUI.eighthClueUnlocked;
    }

    void UnlockClue()
    {
        if (pigFeedPhoto)
        {
            clueBoard.UnlockNinthClue();
        }
        else
        {
            clueBoard.UnlockEighthClue();
        }
    }

    IEnumerator RestartScene()
    {
        SetControls(false);
        yield return Fade(0f, 1f, fadeDuration);
        deathText.SetActive(true);
        yield return new WaitForSecondsRealtime(0.7f);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.name);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        blackout.gameObject.SetActive(true);
        Color color = blackout.color;
        color.a = from;
        blackout.color = color;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(from, to, timer / duration);
            blackout.color = color;
            yield return null;
        }
    }

    void SetControls(bool available)
    {
        playerMovement.canMove = available;
        pauseMenu.enabled = available;
        clueBoard.enabled = available;
        cameraButton.interactable = available;
        clueButton.interactable = available;
        pauseButton.interactable = available;
    }

    void OnDestroy()
    {
        if (photoFlash != null)
        {
            photoFlash.onPhotoTaken.RemoveListener(TakePhoto);
        }
    }
}
