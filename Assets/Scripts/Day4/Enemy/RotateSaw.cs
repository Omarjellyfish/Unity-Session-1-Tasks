using UnityEngine;

public class RotatingSaw : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 360f;

    [Header("Impulse Settings")]
    [SerializeField] private float impulseForce = 15f;
    [SerializeField] private float impulseCooldown = 0.5f;

    private float lastImpulseTime = -999f;

    void Update()
    {
        transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time >= lastImpulseTime + impulseCooldown)
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                // Contact point in 2D
                Vector2 contactPoint = collision.GetContact(0).point;

                // Direction from contact point to player
                Vector2 toPlayer = (Vector2)collision.transform.position - contactPoint;
                Vector2 pushDirection = toPlayer.normalized;

                // Apply impulse
                playerRb.AddForce(pushDirection * impulseForce, ForceMode2D.Impulse);

                lastImpulseTime = Time.time;
            }
        }
    }
}