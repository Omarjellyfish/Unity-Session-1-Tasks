using UnityEngine;

public class Shooting : MonoBehaviour
{

    [Header("Bullet")]
    [SerializeField] private Transform bulletStartPos;
    [SerializeField] private Rigidbody2D bulletPrefab;
    [SerializeField] private float fireRate;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float Damage;
    private float timer=0;

    private Vector3 mousePos;
    private Vector2 direction;



    void Update()
    {

      /*  if (TopDownPlayerController.Instance == null) return;
        Debug.Log(TopDownPlayerController.Instance.GetCurrentItem());
        if (TopDownPlayerController.Instance.GetCurrentItem() != TopDownPlayerController.EquippedItem.Pistol) return;*/
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction = (mousePos - transform.position).normalized;
        if (Input.GetMouseButton(0))
        {
            timer += Time.deltaTime;
            if (timer >= fireRate)
            {
                Rigidbody2D bullet = Instantiate(bulletPrefab,bulletStartPos.position,Quaternion.identity);
                bullet.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);
                timer = 0f;

            }
        }
    }


}
