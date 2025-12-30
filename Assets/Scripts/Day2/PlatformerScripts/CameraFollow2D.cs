using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    private GameObject player; 
    [SerializeField] private float smoothSpeed = 4f; // Adjust for smooth movement
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10); // Keep the camera behind


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void LateUpdate()
    {
        if (player != null)
        {
            Vector3 targetPosition = player.transform.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
        }
    }
}
