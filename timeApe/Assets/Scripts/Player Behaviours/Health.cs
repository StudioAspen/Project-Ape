using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Player Health")]
    public float health = 100f;
    
    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }

    public void SelfDestruct(float health)
    {
        if (health < 0f)
        {
            Destroy(this.gameObject);
        }
    }
}
