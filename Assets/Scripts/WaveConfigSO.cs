using UnityEngine;

[CreateAssetMenu(menuName = "Enemy System/Wave Config")]
public class WaveConfigSO : ScriptableObject
{
    public EnemyProfileSO enemyProfile;
    public int count = 5;
    public float delay = 0.5f;
}

