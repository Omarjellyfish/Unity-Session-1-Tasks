using UnityEngine;

public interface IEnemy
{
    void Attack();
    void Move();

    void TakeDamage(float damage);
}
