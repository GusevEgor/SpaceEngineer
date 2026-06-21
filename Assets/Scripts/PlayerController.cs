using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jumpForce = 15f;

    private bool isGrounded = false;
    private float jumpTimer = 0f;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;

    private States State
    {
        get { return (States)anim.GetInteger("state"); }
        set { anim.SetInteger("state", (int)value); }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        isGrounded = true;
        jumpTimer = 0f;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    private void FixedUpdate()
    {
        CheckGround();
    }

    private void Update()
    {
        Run();

        if (Mathf.Abs(rb.linearVelocity.y) < 0.005f &&
            Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        UpdateAnimation();
    }

    private void Run()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 dir = new Vector3(horizontal, vertical, 0);

        transform.position = Vector3.MoveTowards(
            transform.position,
            transform.position + dir,
            speed * Time.deltaTime
        );

        if (horizontal != 0)
            sprite.flipX = horizontal < 0;
    }

    private void Jump()
    {
        jumpTimer = 0f;

        rb.AddForce(
            transform.up * jumpForce,
            ForceMode2D.Impulse
        );

        State = States.jump;
    }

    private void CheckGround()
    {
        Collider2D[] collider =
            Physics2D.OverlapCircleAll(transform.position, 0.3f);

        isGrounded = collider.Length > 1;
    }

    private void UpdateAnimation()
    {
        if (isGrounded)
        {
            State = States.stay;
            return;
        }

        jumpTimer += Time.deltaTime;

        if (jumpTimer < 1f)
            State = States.jump;
        else
            State = States.fly;
    }
}

public enum States
{
    stay = 0,
    fly = 1,
    jump = 2
}