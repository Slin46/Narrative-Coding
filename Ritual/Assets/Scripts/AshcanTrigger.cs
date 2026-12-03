using UnityEngine;

public sealed class AshcanTrigger : MonoBehaviour
{
    [SerializeField] private Canvas panel;
    private PlayerMovement player;
    private PauseMenuController pauseMenu;
    private bool hasShown;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || panel == null || hasShown || !other.CompareTag("Player") ||
            !other.TryGetComponent(out PlayerMovement movement) || !movement.canMove)
            return;

        player = movement;
        player.canMove = false;
        if (other.attachedRigidbody != null)
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        pauseMenu = FindAnyObjectByType<PauseMenuController>();
        if (pauseMenu != null && pauseMenu.enabled)
            pauseMenu.enabled = false;
        else
            pauseMenu = null;
        hasShown = true;
        panel.gameObject.SetActive(true);
    }

    private void LateUpdate()
    {
        if (player != null && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)))
            ClosePanel();
    }

    private void OnDisable()
    {
        ClosePanel();
    }

    private void ClosePanel()
    {
        if (panel != null) panel.gameObject.SetActive(false);
        if (player != null) player.canMove = true;
        if (pauseMenu != null) pauseMenu.enabled = true;
        player = null;
        pauseMenu = null;
    }
}
