using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.18f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float coyoteTime = 0.08f;
    [SerializeField] private float jumpBufferTime = 0.08f;
    [SerializeField] private bool canFly = true;
    [SerializeField] private float flightThrust = 18f;
    [SerializeField] private float maxFlightSpeed = 7f;
    [SerializeField] private float fastFallMultiplier = 0.4f;
    [SerializeField] private float groundCheckDistance = 0.58f;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float visualRotationSpeed = 12f;

    private bool isGrounded = false;
    private float airborneTimer = 0f;
    private float horizontalInput = 0f;
    private float verticalInput = 0f;
    private float coyoteTimer = 0f;
    private float jumpBufferTimer = 0f;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;
    private readonly Collider2D[] groundHits = new Collider2D[8];

    private States State
    {
        get { return anim != null ? (States)anim.GetInteger("state") : States.stay; }
        set
        {
            if (anim != null)
                anim.SetInteger("state", (int)value);
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetButtonDown("Jump"))
            jumpBufferTimer = jumpBufferTime;

        jumpBufferTimer -= Time.deltaTime;

        if (Mathf.Abs(horizontalInput) > 0.01f && sprite != null)
            sprite.flipX = horizontalInput < 0f;

        RotateVisualToGravity();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        CheckGround();

        if (canFly)
            Fly();
        else
            MoveAlongGravityTangent();

        if (!canFly && jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Jump();
            jumpBufferTimer = 0f;
        }
    }

    private void MoveAlongGravityTangent()
    {
        Vector2 gravityDirection = GetGravityDirection();
        Vector2 tangent = new Vector2(-gravityDirection.y, gravityDirection.x);

        float tangentSpeed = horizontalInput * speed;
        float gravitySpeed = Vector2.Dot(rb.linearVelocity, gravityDirection);

        rb.linearVelocity = tangent * tangentSpeed + gravityDirection * gravitySpeed;
    }

    private void Fly()
    {
        Vector2 gravityDirection = GetGravityDirection();
        Vector2 tangent = new Vector2(-gravityDirection.y, gravityDirection.x);
        Vector2 liftDirection = -gravityDirection;

        float tangentSpeed = horizontalInput * speed;
        float gravitySpeed = Vector2.Dot(rb.linearVelocity, gravityDirection);
        rb.linearVelocity = tangent * tangentSpeed + gravityDirection * gravitySpeed;

        float liftInput = Mathf.Max(verticalInput, Input.GetButton("Jump") ? 1f : 0f);

        if (liftInput > 0.01f)
            rb.AddForce(liftDirection * (flightThrust * liftInput), ForceMode2D.Force);
        else if (verticalInput < -0.01f)
            rb.AddForce(gravityDirection * (flightThrust * fastFallMultiplier), ForceMode2D.Force);

        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxFlightSpeed);
    }

    private void Jump()
    {
        coyoteTimer = 0f;
        airborneTimer = 0f;

        Vector2 gravityDirection = GetGravityDirection();
        Vector2 tangent = new Vector2(-gravityDirection.y, gravityDirection.x);

        float tangentSpeed = Vector2.Dot(rb.linearVelocity, tangent);
        rb.linearVelocity = tangent * tangentSpeed;
        rb.AddForce(-gravityDirection * jumpForce, ForceMode2D.Impulse);

        State = States.jump;
    }

    private void CheckGround()
    {
        Vector2 gravityDirection = GetGravityDirection();
        Vector2 checkPosition = groundCheck != null
            ? groundCheck.position
            : (Vector2)transform.position + gravityDirection * groundCheckDistance;

        int layerMask = groundLayer.value != 0 ? groundLayer.value : Physics2D.AllLayers & ~(1 << gameObject.layer);

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(layerMask);
        filter.useLayerMask = true;
        filter.useTriggers = false;

        int hitCount = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, filter, groundHits);
        isGrounded = false;

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = groundHits[i];

            if (hit != null && hit.attachedRigidbody != rb)
            {
                isGrounded = true;
                break;
            }
        }

        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
            airborneTimer = 0f;
        }
        else
        {
            coyoteTimer -= Time.fixedDeltaTime;
            airborneTimer += Time.fixedDeltaTime;
        }
    }

    private void UpdateAnimation()
    {
        if (canFly)
        {
            State = rb != null && rb.linearVelocity.sqrMagnitude > 0.01f ? States.fly : States.stay;
            return;
        }

        if (isGrounded)
        {
            State = States.stay;
            return;
        }

        if (airborneTimer < 1f)
            State = States.jump;
        else
            State = States.fly;
    }

    private Vector2 GetGravityDirection()
    {
        if (Physics2D.gravity.sqrMagnitude < 0.0001f)
            return Vector2.down;

        return Physics2D.gravity.normalized;
    }

    private void RotateVisualToGravity()
    {
        Transform targetVisual = visualRoot != null
            ? visualRoot
            : sprite != null ? sprite.transform : null;

        if (targetVisual == null)
            return;

        Vector2 upDirection = -GetGravityDirection();
        float targetAngle = Mathf.Atan2(upDirection.y, upDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        targetVisual.rotation = Quaternion.Lerp(targetVisual.rotation, targetRotation, visualRotationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector2 gravityDirection = Physics2D.gravity.sqrMagnitude < 0.0001f
            ? Vector2.down
            : Physics2D.gravity.normalized;
        Vector3 checkPosition = groundCheck != null
            ? groundCheck.position
            : transform.position + (Vector3)(gravityDirection * groundCheckDistance);
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }
}

public enum States
{
    stay = 0,
    fly = 1,
    jump = 2
}
