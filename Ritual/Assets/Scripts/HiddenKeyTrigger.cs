using Ritual.Tests;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public sealed class HiddenKeyTrigger : MonoBehaviour
{
    [SerializeField] private ManagerRoomDialogue butcherConversation;
    [SerializeField] private DialogueRunner dialogueRunner;

    private PlayerMovement player;
    private RitualTestScene panel;
    private StackSearchTest puzzle;
    private PauseMenuController pauseMenu;
    private ClueBoardUI clueBoard;
    private Collider2D openedFor;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || openedFor != null ||
            (butcherConversation != null && !butcherConversation.Finished) ||
            (puzzle != null && puzzle.Collected))
            return;

        if (!other.CompareTag("Player") || !other.TryGetComponent(out PlayerMovement movement) ||
            !movement.canMove)
            return;

        if (panel == null)
        {
            var panelObject = new GameObject("Hidden Key Panel");
            panelObject.transform.SetParent(transform, false);
            panel = panelObject.AddComponent<RitualTestScene>();
            puzzle = panel.InitializeSearchPanel(ClosePanel, () => ContinueToTemple().Forget());
        }

        openedFor = other;
        player = movement;
        player.canMove = false;
        if (other.attachedRigidbody != null)
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        pauseMenu = FindFirstObjectByType<PauseMenuController>();
        clueBoard = FindFirstObjectByType<ClueBoardUI>();
        if (pauseMenu != null && pauseMenu.enabled) pauseMenu.enabled = false;
        else pauseMenu = null;
        if (clueBoard != null && clueBoard.enabled) clueBoard.enabled = false;
        else clueBoard = null;
        panel.gameObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == openedFor)
            openedFor = null;
    }

    private void ClosePanel()
    {
        panel.gameObject.SetActive(false);
        if (player != null) player.canMove = true;
        if (pauseMenu != null) pauseMenu.enabled = true;
        if (clueBoard != null) clueBoard.enabled = true;
    }

    private async YarnTask ContinueToTemple()
    {
        panel.gameObject.SetActive(false);
        try
        {
            await dialogueRunner.StartDialogue("ButcherKeyFound");
            await dialogueRunner.DialogueTask;
            SceneManager.LoadScene("Temple");
        }
        catch (System.Exception exception)
        {
            ClosePanel();
            Debug.LogException(exception, this);
        }
    }

    private void OnDisable()
    {
        if (panel != null && panel.gameObject.activeSelf)
            ClosePanel();
        openedFor = null;
    }
}
