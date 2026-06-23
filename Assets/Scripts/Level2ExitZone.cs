using UnityEngine;

public class Level2ExitZone : MonoBehaviour
{
    [SerializeField] private Level2Controller controller;

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<Level2Controller>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && controller != null)
            controller.TryCompleteLevel(player);
    }
}
