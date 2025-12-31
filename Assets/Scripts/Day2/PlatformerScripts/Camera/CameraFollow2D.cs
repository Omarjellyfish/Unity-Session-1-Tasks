using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);
    [SerializeField] private GameObject Background;

    private Vector3 currentVelocity = Vector3.zero;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        CalculateCameraBounds();
    }

    private void CalculateCameraBounds()
    {
        // Get world-space bounds of background
        Bounds bgBounds = Background.GetComponent<SpriteRenderer>().bounds;

        // Get camera's half-dimensions
        float camHalfHeight = Camera.main.orthographicSize;
        float camHalfWidth = camHalfHeight * Camera.main.aspect;

        // Calculate clamping limits (camera center must stay this far from edges)
        minBounds.x = bgBounds.min.x + camHalfWidth;
        maxBounds.x = bgBounds.max.x - camHalfWidth;
        minBounds.y = bgBounds.min.y + camHalfHeight;
        maxBounds.y = bgBounds.max.y - camHalfHeight;
    }

    private void LateUpdate()
    {
        if (player != null)
        {
            Vector3 targetPosition = player.transform.position + offset;

            Vector3 newPos = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref currentVelocity,
                smoothTime
            );

            newPos.x = Mathf.Clamp(newPos.x, minBounds.x, maxBounds.x);
            newPos.y = Mathf.Clamp(newPos.y, minBounds.y, maxBounds.y);

            transform.position = newPos;
        }
    }
}