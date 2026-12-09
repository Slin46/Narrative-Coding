using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GuestHouseEnter : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1f;
    public float waitDuration = 1f;
    public string destinationSceneName = "GuestHouse";

    public Transform spawnPoint;

    private PlayerMovement playerMovement;
    private PlayerMovement nearbyPlayer;

    private bool isEntering = false;
    public GameObject interactionPrompt;
    //set can enter to false to prevent player from advcancing to the next scene prior to finishing dialogue and puzzles
    public bool canEnter = true;
    [SerializeField] private bool enterOnContact;

    //call this function when dialogue or puzzle is finished
    public void CanEnter()
    {
        canEnter = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nearbyPlayer = other.GetComponent<PlayerMovement>();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        OnTriggerEnter2D(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() == nearbyPlayer)
        {
            nearbyPlayer = null;
        }
    }

    void Update()
    {
        bool available = nearbyPlayer != null && nearbyPlayer.canMove &&
            Time.timeScale > 0f && canEnter && !isEntering;
        if (interactionPrompt != null) interactionPrompt.SetActive(available && !enterOnContact);
        if (available && (enterOnContact || Input.GetKeyDown(KeyCode.W)))
        {
            isEntering = true;
            if (interactionPrompt != null) interactionPrompt.SetActive(false);

            string currentScene = gameObject.scene.name;
            bool templePassage = (currentScene == "Temple" && destinationSceneName == "TempleHallway2") ||
                (currentScene == "TempleHallway2" && destinationSceneName == "TempleHallway") ||
                (currentScene == "TempleHallway" && destinationSceneName == "TempleMain");
            if (!templePassage && (currentScene != "Office" || destinationSceneName != "Village"))
            {
                bool usesStairs = (gameObject.scene.name == "GuestHouse" && destinationSceneName == "GuestRoom") ||
                    (gameObject.scene.name == "Farm" && destinationSceneName == "Basement") ||
                    (gameObject.scene.name == "Village" && destinationSceneName == "Temple");
                GameAudio.PlayEffect(usesStairs ? "Stairs" : "Door");
            }

            StartCoroutine(EnterGuestHouse());

            //disable player movement when entering the next scene
            playerMovement = nearbyPlayer;

            if (playerMovement != null)
            {
                playerMovement.canMove = false;
            }
        }
    }

    IEnumerator EnterGuestHouse()
    {
        yield return new WaitForSeconds(waitDuration);

        if (fadeImage == null)
        {
            SceneManager.LoadScene(destinationSceneName);
            yield break;
        }

        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1f;
        fadeImage.color = color;
        SceneManager.LoadScene(destinationSceneName);
    }

}


