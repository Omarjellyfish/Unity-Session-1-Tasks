using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 minMaxX, minMaxY;
    [SerializeField] private float cameraSpeed=1;
    private void Update()
    {
        Vector3 target =new Vector3(player.position.x, player.position.y,transform.position.z);
        transform.position = Vector3.Lerp(transform.position, target, cameraSpeed * Time.deltaTime);

        //cameraClamping
        if (transform.position.x <= minMaxX.x)
        {
            transform.position= new Vector3(minMaxX.x,transform.position.y,transform.position.z);
        }
        if (transform.position.x >= minMaxX.y)
        {
            transform.position = new Vector3(minMaxX.y, transform.position.y, transform.position.z);
        }

        if (transform.position.y <= minMaxY.x)
        {
            transform.position = new Vector3(transform.position.x, minMaxY.x, transform.position.z);
        }
        if (transform.position.y >= minMaxY.y)
        {
            transform.position = new Vector3(transform.position.x, minMaxY.y, transform.position.z);
        }


    }

    private void OnDrawGizmos()
    {
        
    }

}
