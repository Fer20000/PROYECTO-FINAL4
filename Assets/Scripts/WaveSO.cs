using UnityEngine;

[CreateAssetMenu(menuName = "Wave System/Wave")]
public class WaveSO : ScriptableObject
{
    public GameObject enemyPrefab;
    public int enemyCount = 5;
    public float spawnDelay = 0.5f;
}
