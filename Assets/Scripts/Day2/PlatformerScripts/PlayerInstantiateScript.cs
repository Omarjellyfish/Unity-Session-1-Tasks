using UnityEngine;

public class PlayerInstantiateScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    GameObject Player;
    [SerializeField]
    GameObject SpawnPos;
    /*[SerializeField]GameObject Deadzone;*/
    [SerializeField]
    private float deadZoneY = -10f;
    private Rigidbody2D rb;
    GameObject spawned_player;
    
    void Awake()
    {
        spawned_player = Instantiate(Player, SpawnPos.transform.position, Quaternion.identity);
        rb = spawned_player.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.transform.position.y < deadZoneY)
        {
            Respawn();
        }


    }
    public void Respawn()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        rb.transform.position=SpawnPos.transform.position;
    }
}
