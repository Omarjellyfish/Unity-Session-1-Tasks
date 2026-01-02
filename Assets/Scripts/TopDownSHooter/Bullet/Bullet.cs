using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]private int damage = 10;
    [SerializeField] private float bulletLifeTime = 2f;

    private void Start()
    {
        Destroy(gameObject, bulletLifeTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<IDamagable>()!=null)
        {
            collision.GetComponent<IDamagable>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
