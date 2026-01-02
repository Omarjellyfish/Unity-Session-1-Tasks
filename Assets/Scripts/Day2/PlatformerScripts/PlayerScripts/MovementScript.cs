using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MovementScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] private float acceleration = 80f;
    [SerializeField] private float deceleration = 100f;
    [Header("Jump")]
    [SerializeField] private float jumpPower = 12f;
    [SerializeField] private float downForce = 1f;


    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundRayLength = 0.08f;

    [Header("Damping")]
    [SerializeField] private float inAirDamping = 0f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator animator;

    private float defaultDamping;
    private float moveInput;
    private bool jumpPressed;
    private bool grounded;

    private static readonly int HashIsRunning = Animator.StringToHash("isRunning");
    private static readonly int HashFalling = Animator.StringToHash("Falling");
    private static readonly int HashGrounded = Animator.StringToHash("Grounded"); // optional if you add it
    private static readonly int HashJump = Animator.StringToHash("Jump");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        defaultDamping = rb.linearDamping;
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
            jumpPressed = true;

        grounded = IsGrounded();

        // Damping (air control feel)
        if (!grounded) {
            rb.linearDamping = defaultDamping;
            rb.AddForce(Vector2.down*downForce, ForceMode2D.Force);
        }
        else
        {
            rb.linearDamping = defaultDamping;
        }
            UpdateAnimations();
        Flip();
    }

    private void FixedUpdate()
    {
        ApplyHorizontalMovement();

        if (jumpPressed)
        {
            jumpPressed = false;
            if (grounded)
            {
                // Reset vertical speed so jump height is consistent
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);

                if (animator) animator.SetTrigger(HashJump);
            }
        }
    }

    private void ApplyHorizontalMovement()
    {
        float targetSpeed = moveInput * maxSpeed;

        // Choose accel vs decel based on input
        float rate = Mathf.Abs(moveInput) > 0.01f ? acceleration : deceleration;

        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        // Cast from bottom of collider down a short distance
        Bounds b = col.bounds;
        Vector2 origin = new Vector2(b.center.x, b.min.y + 0.02f);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundRayLength, groundLayer);
        return hit.collider != null;
    }

    private void Flip()
    {
        if (moveInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
        else if (moveInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
    }

    private void UpdateAnimations()
    {
        if (!animator) return;

        animator.SetBool(HashIsRunning, Mathf.Abs(moveInput) > 0.01f);
        animator.SetBool(HashFalling, rb.linearVelocity.y < -0.2f);

        // Optional: only if you add a "Grounded" bool in Animator
        // animator.SetBool(HashGrounded, grounded);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!col) col = GetComponent<Collider2D>();
        if (!col) return;

        Bounds b = col.bounds;
        Vector2 origin = new Vector2(b.center.x, b.min.y + 0.02f);
        Gizmos.DrawLine(origin, origin + Vector2.down * groundRayLength);
    }
#endif
}
