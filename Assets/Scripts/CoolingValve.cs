using UnityEngine;

public class CoolingValve : MonoBehaviour
{
    [SerializeField] private Level3Controller controller;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color closedColor = new Color(0.9f, 0.25f, 0.18f, 1f);
    [SerializeField] private Color openColor = new Color(0.25f, 1f, 0.55f, 1f);

    private bool playerInside;
    private PlayerController player;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<Level3Controller>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        ApplyVisual();
    }

    private void Update()
    {
        if (playerInside && !IsOpen && Input.GetKeyDown(KeyCode.E))
            Open();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController foundPlayer = other.GetComponent<PlayerController>();

        if (foundPlayer == null || IsOpen)
            return;

        player = foundPlayer;
        playerInside = true;

        if (controller != null)
            controller.ShowHint("[E] Open cooling valve");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (player == null || other.gameObject != player.gameObject)
            return;

        playerInside = false;
        player = null;

        if (!IsOpen && controller != null)
            controller.HideHint();
    }

    private void Open()
    {
        if (controller == null || !controller.OpenValve(this))
            return;

        IsOpen = true;
        ApplyVisual();
        controller.ShowHint("Valve open");
    }

    private void ApplyVisual()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = IsOpen ? openColor : closedColor;
    }
}
