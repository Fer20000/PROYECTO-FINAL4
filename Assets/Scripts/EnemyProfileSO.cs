using UnityEngine;

[CreateAssetMenu(menuName = "Enemy System/Enemy Profile", fileName = "EnemyProfile")]
public class EnemyProfileSO : ScriptableObject
{
    public string enemyName = "Enemy";
    public GameObject prefab;
    public float maxHealth = 100f;
    public float moveSpeed = 3f;
    [TextArea] public string description;
}
