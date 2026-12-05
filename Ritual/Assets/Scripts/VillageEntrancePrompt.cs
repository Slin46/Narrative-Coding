using TMPro;
using UnityEngine;

public class VillageEntrancePrompt : MonoBehaviour
{
    [SerializeField] private VillageOpening village;
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private TMP_Text promptText;

    private void Awake()
    {
        promptPanel.SetActive(false);
    }

    private void LateUpdate()
    {
        GuestHouseEnter door = village.sceneManager.exitDoor;
        bool available = door != null && door.canEnter && village.playerMovement.canMove &&
            !village.openingPanel.activeSelf && Time.timeScale > 0f;

        if (available)
        {
            Bounds doorBounds = door.GetComponent<Collider2D>().bounds;
            Bounds playerBounds = village.playerMovement.GetComponent<Collider2D>().bounds;
            Rect doorway = new Rect((Vector2)doorBounds.min, (Vector2)doorBounds.size);
            Rect player = new Rect((Vector2)playerBounds.min, (Vector2)playerBounds.size);
            available = doorway.Overlaps(player);
        }

        if (available)
        {
            if (door == village.guestHouseDoor)
            {
                promptText.text = "Press W to enter the guesthouse.";
            }
            else if (door == village.radioRoomDoor)
            {
                promptText.text = "Press W to enter the radio room.";
            }
            else if (door == village.farmDoor)
            {
                promptText.text = "Press W to enter the farm.";
            }
        }

        promptPanel.SetActive(available);
    }
}
