using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KaiNotesReader : MonoBehaviour
{
    [SerializeField] private RectTransform[] pages;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text pageNumber;

    public int CurrentPage
    {
        get;
        private set;
    }

    void Awake()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            int page = i;
            pages[i].GetComponent<Button>().onClick.AddListener(() =>
                SelectPage(page == CurrentPage ? CurrentPage + 1 : page));
        }
        previousButton.onClick.AddListener(() => SelectPage(CurrentPage - 1));
        nextButton.onClick.AddListener(() => SelectPage(CurrentPage + 1));
    }

    void OnEnable()
    {
        CurrentPage = 0;
        foreach (RectTransform page in pages)
        {
            page.anchoredPosition = Vector2.zero;
            page.localRotation = Quaternion.identity;
            page.localScale = Vector3.one * 0.88f;
        }
        BringPageForward();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SelectPage(CurrentPage - 1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            SelectPage(CurrentPage + 1);
        }

        float step = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 14f);
        for (int i = 0; i < pages.Length; i++)
        {
            float offset = i - (pages.Length - 1) * 0.5f;
            bool selected = i == CurrentPage;
            Vector2 position = selected ? new Vector2(0f, 30f) : new Vector2(offset * 190f, -Mathf.Abs(offset) * 10f);
            Quaternion rotation = Quaternion.Euler(0f, 0f, selected ? 0f : -offset * 8f);
            Vector3 scale = Vector3.one * (selected ? 1.05f : 0.88f);
            pages[i].anchoredPosition = Vector2.Lerp(pages[i].anchoredPosition, position, step);
            pages[i].localRotation = Quaternion.Slerp(pages[i].localRotation, rotation, step);
            pages[i].localScale = Vector3.Lerp(pages[i].localScale, scale, step);
        }
    }

    public void SelectPage(int page)
    {
        CurrentPage = (page % pages.Length + pages.Length) % pages.Length;
        BringPageForward();
        GameAudio.PlayEffect("Book");
    }

    private void BringPageForward()
    {
        foreach (RectTransform page in pages)
        {
            page.SetAsLastSibling();
        }

        pages[CurrentPage].SetAsLastSibling();
        pageNumber.text = (CurrentPage + 1) + " / " + pages.Length;
    }
}
