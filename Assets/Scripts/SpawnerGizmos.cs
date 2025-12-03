using UnityEngine;

public class SpawnerGizmos : MonoBehaviour
{
    public Transform[] spawnPoints;

    private void OnDrawGizmos()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            return;

        Gizmos.color = Color.yellow;

        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;

            Gizmos.DrawSphere(point.position, 0.3f);
            Gizmos.DrawLine(transform.position, point.position);
        }
    }
}