using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public WaveConfigSO waveConfig;

    [Header("Spawn Points")]
    public Transform[] spawnPoints; 

    private void Start()
    {
        StartWave(); 
    }

    
    public void StartWave()
    {
        StartCoroutine(SpawnWaveSequentially());
    }

    private IEnumerator SpawnWaveSequentially()
    {
        if (waveConfig == null)
        {
            Debug.LogError("No asignaste un WaveConfigSO.");
            yield break;
        }

        if (spawnPoints.Length == 0)
        {
            Debug.LogError("No asignaste spawn points.");
            yield break;
        }

        for (int i = 0; i < waveConfig.count; i++)
        {
            // elegir punto aleatorio
            Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            // instanciar enemigo
            Instantiate(waveConfig.enemyProfile.prefab, randomPoint.position, randomPoint.rotation);

            // delay del SO
            yield return new WaitForSeconds(waveConfig.delay);
        }
    }
}


