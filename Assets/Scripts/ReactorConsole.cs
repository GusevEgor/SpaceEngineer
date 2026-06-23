using UnityEngine;

public class ReactorConsole : MonoBehaviour
{
    [SerializeField] private Level3Controller controller;

    private bool playerInside;
    private PlayerController player;

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<Level3Controller>();
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E) && controller != null)
            controller.TryCompleteLevel(player);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController foundPlayer = other.GetComponent<PlayerController>();

        if (foundPlayer == null)
            return;

        player = foundPlayer;
        playerInside = true;

        if (controller != null)
            controller.ShowConsoleHint();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (player == null || other.gameObject != player.gameObject)
            return;

        playerInside = false;
        player = null;

        if (controller != null)
            controller.HideHint();
    }
}
