using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
<<<<<<< Updated upstream:Assets/Scripts/Day2/CameraFollow2D.cs
    [SerializeField] private Transform player; // Assign your player in the Inspector
    [SerializeField] private float smoothSpeed = 0.1f; // Adjust for smooth movement
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10); // Keep the camera behind

=======
    private GameObject player; // Assign your player in the Inspector
    [SerializeField] private float smoothSpeed = 4; // Adjust for smooth movement
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10); // Keep the camera behind

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        }
>>>>>>> Stashed changes:Assets/Scripts/Day2/PlatformerScripts/CameraFollow2D.cs
    private void FixedUpdate()
    {
        if (player != null)
        {
<<<<<<< Updated upstream:Assets/Scripts/Day2/CameraFollow2D.cs
            Vector3 targetPosition = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
=======
            Vector3 newPos= player.transform.position + offset;
            transform.position = Vector3.Lerp(transform.position,newPos, smoothSpeed*Time.deltaTime);
>>>>>>> Stashed changes:Assets/Scripts/Day2/PlatformerScripts/CameraFollow2D.cs
        }
    }
}
