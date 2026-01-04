using UnityEngine;

public interface IEnemy:IDamagable
{
    void Attack();
    void Move();

    void TakeDamage(int damage);
}
