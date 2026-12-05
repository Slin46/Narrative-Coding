using System.Collections;
using UnityEngine;

public class ClueNotification : MonoBehaviour
{
    [SerializeField] private GameObject messagePanel;

    private static ClueNotification instance;
    private Coroutine messageRoutine;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public static void Show()
    {
        if (instance == null)
        {
            instance = Instantiate(Resources.Load<ClueNotification>("ClueNotification"));
        }

        Hide();
        instance.messageRoutine = instance.StartCoroutine(instance.ShowMessage());
    }

    public static void Hide()
    {
        if (instance == null)
        {
            return;
        }

        if (instance.messageRoutine != null)
        {
            instance.StopCoroutine(instance.messageRoutine);
            instance.messageRoutine = null;
        }

        instance.messagePanel.SetActive(false);
    }

    private IEnumerator ShowMessage()
    {
        messagePanel.SetActive(true);
        yield return new WaitForSecondsRealtime(5f);
        messagePanel.SetActive(false);
        messageRoutine = null;
    }
}
