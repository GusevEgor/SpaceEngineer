using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float followSmoothTime = 0.15f;

    private Vector3 velocity;

    private void Awake()
    {
        if (player == null)
        {
            PlayerController foundPlayer = FindFirstObjectByType<PlayerController>();

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(player.position.x, player.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, followSmoothTime);
    }
}
