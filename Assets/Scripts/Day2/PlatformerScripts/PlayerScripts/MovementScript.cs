using UnityEngine;

public class MovementScript : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpPower = 12f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayLength = 0.6f; // Adjust based on player height

    private Rigidbody2D rb;
    private Animator animator;
    private float horizontalInput;
    private Vector2 slopeNormalPerpendicular;
    private bool isOnSlope;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Handle Jumping
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            animator.SetTrigger("Jump");
        }

        // Handle Animations & Direction
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        CheckSlope();
        ApplyMovement();
    }

    private void CheckSlope()
    {
        // Raycast down to find the ground normal
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayLength, groundLayer);

        if (hit)
        {
            // Calculate the vector parallel to the slope
            slopeNormalPerpendicular = Vector2.Perpendicular(hit.normal).normalized;
            // Reverse it so moving 'right' (positive X) results in the correct direction
            slopeNormalPerpendicular *= -1;

            // Check if we are on a significant slope (not just flat ground)
            isOnSlope = Mathf.Abs(hit.normal.x) > 0.05f;
        }
        else
        {
            isOnSlope = false;
        }
    }

    private void ApplyMovement()
    {
        if (isGrounded() && isOnSlope)
        {
            // Move parallel to the slope (Prevents flying off)
            rb.linearVelocity = slopeNormalPerpendicular * (speed * horizontalInput);
        }
        else
        {
            // Standard movement on flat ground or in air
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }
    }

    private void UpdateAnimations()
    {
        // Flip Sprite
        if (horizontalInput > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        animator.SetBool("isRunning", horizontalInput != 0);
        animator.SetBool("Falling", rb.linearVelocity.y < -0.1f);
        if (!(rb.linearVelocityY>0.1f))
        {
            animator.ResetTrigger("Jump");
        }
    }

    private bool isGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, rayLength, groundLayer);
    }
}