using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClueClick : MonoBehaviour, IPointerClickHandler
{
    public GameObject largePicture;

    public void Awake()
    {
        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && largePicture != null)
        {
            largePicture.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && largePicture != null)
        {
            bool showPicture = !largePicture.activeSelf;

            foreach (Transform picture in largePicture.transform.parent)
            {
                picture.gameObject.SetActive(false);
            }

            largePicture.SetActive(showPicture);
            ClueBoardUI board = GetComponentInParent<ClueBoardUI>();
            if (board != null)
            {
                board.ReadClue();
            }
        }
    }

    public void OnDisable()
    {
        if (largePicture != null)
        {
            largePicture.SetActive(false);
        }
    }
}
