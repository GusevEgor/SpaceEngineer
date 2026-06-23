using UnityEngine;

public class CheckpointRespawn : MonoBehaviour
{
    [SerializeField] private Transform checkpoint;
    [SerializeField] private GravityController gravityController;
    [SerializeField] private GravityDirection checkpointGravity = GravityDirection.Down;
    [SerializeField] private Vector2 boundsMin = new Vector2(-9f, -6f);
    [SerializeField] private Vector2 boundsMax = new Vector2(21f, 6f);

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (gravityController == null)
            gravityController = FindFirstObjectByType<GravityController>();
    }

    private void Update()
    {
        Vector2 position = transform.position;

        if (position.x < boundsMin.x || position.x > boundsMax.x ||
            position.y < boundsMin.y || position.y > boundsMax.y)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (checkpoint != null)
            transform.position = checkpoint.position;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (gravityController != null)
            gravityController.ApplyGravity(checkpointGravity);
    }
}
