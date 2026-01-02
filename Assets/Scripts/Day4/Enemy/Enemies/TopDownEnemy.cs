using UnityEngine;

public class TopDownEnemy : Enemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void  Move()
    {
        //follow player;
        
    }
    public override void Attack() {
        Debug.Log("pew");
    }
}
