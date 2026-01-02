using UnityEngine;

public class EnemyMace : Enemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

/*    [SerializeField] private float hoverHeight = 3f;
*/    [SerializeField] private float amplitude = 1f;
    [SerializeField] private float frequency = 1f;

    private Vector2 startPos;
    private new void Start()
    {
        base.Start();
        startPos = transform.position;
    }

    public override void Move()
    {
        if (isDead) return;
        float newY = startPos.y + Mathf.Sin(Time.time * frequency) * amplitude;

        //Targeting player;
/*
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position = new Vector2(
                transform.position.x + direction.x * moveSpeed * Time.deltaTime,
                newY
            );
        }*/
        
        transform.position = new Vector2(transform.position.x,newY);
    }
    public override void Attack()
    {
        if (isDead || !IsPlayerInRange(attackRange)) return;
    }
    // Update is called once per frame
    void Update()
    {
        Move();
    }
}
