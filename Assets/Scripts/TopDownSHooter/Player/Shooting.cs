using UnityEngine;

public class Shooting : MonoBehaviour
{

    [Header("Bullet")]
    [SerializeField] private Transform bulletStartPos;
    [SerializeField] private Rigidbody2D bulletPrefab;
    [SerializeField] private float fireRate;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float Damage;
    [SerializeField] private Vector3 fireOffset= new Vector3(0.0f,0.0f,0);
    private float timer=0;

    private Vector3 mousePos;
    private Vector2 direction;



    void Update()
    {

        if (TopDownPlayerController.Instance == null) return;
        if (!TopDownPlayerController.Instance.isPistolInHand()) return;

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle-90f);
        if (Input.GetMouseButton(0))
        {
            timer += Time.deltaTime;
            if (timer >= fireRate)
            {
                Rigidbody2D bullet = Instantiate(bulletPrefab,bulletStartPos.position+fireOffset,rotation);
                bullet.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);
                timer = 0f;

            }
        }
    }


}
