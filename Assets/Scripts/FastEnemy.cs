using UnityEngine;

public class FastEnemy : EnemyBase
{
    public override void Init(EnemyProfileSO profile)
    {
        base.Init(profile);
        
        moveSpeed *= 1.5f;
    }

    
    private void Update()
    {
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }
}

