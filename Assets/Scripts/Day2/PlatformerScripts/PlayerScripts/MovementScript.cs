using UnityEngine;

public class MovementScript : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    private Rigidbody2D body;
    private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private float wallJumpCooldown;
    private float horizontalInput;
    float verticalInput;
    private Animator animator;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
         horizontalInput = Input.GetAxis("Horizontal");
         
        transform.position += new Vector3(horizontalInput, 0, 0)*speed*Time.deltaTime;

        if (horizontalInput > 0) {
            animator.SetBool("isRunning", true);
            transform.localScale =new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        }
        else if (horizontalInput < 0)
        {
            animator.SetBool("isRunning", true);
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        }
        else if(horizontalInput == 0)
        {
            animator.SetBool("isRunning", false);
        }
        if (body.linearVelocity.x < 0)
        {
            
            animator.SetBool("Falling", false);
            

        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            jump();
            animator.SetTrigger("Jump");
        }
        


    }
    private void jump() {
        if (isGrounded())
        {
            transform.position+= new Vector3(0, jumpPower*Time.deltaTime, 0);

            
            animator.SetBool("isRunning", false);
        }
    }

    private bool isGrounded() { return true; }

}
