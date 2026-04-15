using UnityEngine;

public sealed class Asteroid : MonoBehaviour
{
    [SerializeField] private int health = 3;

    public void TakeDamage(int damage = 1)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}