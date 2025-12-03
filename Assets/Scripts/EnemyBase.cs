using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public string enemyName;
    public float maxHealth;
    public float currentHealth;
    public float moveSpeed;
    public GameObject prefab;

    
    public static int ActiveEnemies = 0;

    protected virtual void OnEnable()
    {
        ActiveEnemies++;
    }

    protected virtual void OnDisable()
    {
        ActiveEnemies--;
    }

    
    public virtual void Init(EnemyProfileSO profile)
    {
        if (profile == null) return;

        enemyName = profile.enemyName;
        maxHealth = profile.maxHealth;
        currentHealth = maxHealth;
        moveSpeed = profile.moveSpeed;
        prefab = profile.prefab;

       
        gameObject.name = enemyName;
    }

  
    public virtual void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}


