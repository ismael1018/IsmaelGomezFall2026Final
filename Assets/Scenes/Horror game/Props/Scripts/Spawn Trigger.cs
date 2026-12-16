using UnityEngine;
using UnityEngine.AI;

public class SpawnTrigger : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints;
    public float delay = 0f;

    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player")) return;

        triggered = true;
        Invoke(nameof(Spawn), delay);
    }

    void Spawn()
    {
        for (int i = 0; i < spawnPoints.Length && i < enemyPrefabs.Length; i++)
        {
            Vector3 pos = spawnPoints[i].position;
            pos += new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                pos = hit.position;

            GameObject e = Instantiate(enemyPrefabs[i], pos, spawnPoints[i].rotation);
            e.GetComponent<EnemyAi>().isChasing = true;
        }
    }
}
