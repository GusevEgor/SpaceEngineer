using UnityEngine;

public class GravityStabilizer : MonoBehaviour
{
    [SerializeField] private Level2Controller controller;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color inactiveColor = new Color(0.25f, 0.55f, 1f, 1f);
    [SerializeField] private Color activeColor = new Color(0.25f, 1f, 0.55f, 1f);

    private bool playerInside;
    private PlayerController player;

    public bool IsActivated { get; private set; }

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<Level2Controller>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        ApplyVisual();
    }

    private void Update()
    {
        if (!playerInside || IsActivated)
            return;

        if (Input.GetKeyDown(KeyCode.E))
            Activate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController foundPlayer = other.GetComponent<PlayerController>();

        if (foundPlayer == null || IsActivated)
            return;

        player = foundPlayer;
        playerInside = true;

        if (controller != null)
            controller.ShowHint("[E] Activate stabilizer");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (player == null || other.gameObject != player.gameObject)
            return;

        playerInside = false;
        player = null;

        if (!IsActivated && controller != null)
            controller.HideHint();
    }

    private void Activate()
    {
        if (controller == null || !controller.ActivateStabilizer(this))
            return;

        IsActivated = true;
        ApplyVisual();

        if (controller != null)
            controller.ShowHint("Stabilizer online");
    }

    private void ApplyVisual()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = IsActivated ? activeColor : inactiveColor;
    }
}
