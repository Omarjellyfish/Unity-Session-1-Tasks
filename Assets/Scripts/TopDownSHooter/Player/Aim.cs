using UnityEngine;

public class Aim : MonoBehaviour
{


    private Vector3 targetPos;
    Vector3 mousePos;
    // Update is called once per frame
    private void Update()
    {
        mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        targetPos=new Vector3(mousePos.x, mousePos.y,transform.position.z);
        transform.position = targetPos;
    }
    
    


}
