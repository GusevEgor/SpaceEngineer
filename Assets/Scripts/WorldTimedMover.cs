using UnityEngine;

public class WorldTimedMover : MonoBehaviour
{
    [SerializeField] private Vector3 localOffset = new Vector3(2f, 0f, 0f);
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool carryRigidbody = true;

    private Vector3 startPosition;
    private Rigidbody2D rb;
    private Vector3 lastDelta;
    private float localTime;

    private void Awake()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void FixedUpdate()
    {
        localTime += Time.fixedDeltaTime * WorldTimeController.WorldScale;
        float phase = Mathf.PingPong(localTime * speed, 1f);
        Vector3 target = startPosition + localOffset * phase;
        Vector3 previousPosition = rb != null ? (Vector3)rb.position : transform.position;
        lastDelta = target - previousPosition;

        if (rb != null)
            rb.MovePosition(target);
        else
            transform.position = target;

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!carryRigidbody || lastDelta.sqrMagnitude < 0.000001f)
            return;

        Rigidbody2D otherRb = collision.rigidbody;

        if (otherRb != null && otherRb.bodyType == RigidbodyType2D.Dynamic)
            otherRb.position += (Vector2)lastDelta;
    }
}
