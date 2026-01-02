/*using UnityEngine;

public class Aim : MonoBehaviour
{
    public float rotationSpeed = 1.0f;
    
    // Update is called once per frame
    void Update()
    {
        faceMouse();
        
    }
    void faceMouse() {
        Vector3 mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector2 direction=new Vector2(mousePos.x-transform.position.x, mousePos.y-transform.position.y);

        transform.right=transform.up=Vector3.Lerp(transform.up,direction, rotationSpeed);
    } 
}
*/