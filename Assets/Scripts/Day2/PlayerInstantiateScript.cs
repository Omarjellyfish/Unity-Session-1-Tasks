using UnityEngine;

public class PlayerInstantiateScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    GameObject Player;
    [SerializeField]
    Vector3 SpawnPos;
    void Awake()
    {
        Instantiate(Player, SpawnPos, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
