using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovementScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float playerSpeed = 5f;
    private Vector3 movement;
    Animator animator;
    Rigidbody2D rb;
    void Start()
    {
     animator= GetComponent<Animator>();   
     rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");
        movement.z = 0;
        
    }
    private void FixedUpdate()
    {
        rb.transform.position += movement*Time.deltaTime*playerSpeed;
        animationHandler();
        movement = Vector3.zero;
        
    }

    void animationHandler()
    {
        if (animator != null) {
            if (movement.y > 0 ||movement.y<0||movement.x<0 || movement.x>0) {
                if (true/*check for has gun and rifle in hand*/)
                {
                    animator.SetBool("isMoving", true);
                }


            }
            else
            {
              
               animator.SetBool("isMoving", false);
                
            }
        }
    }
}
