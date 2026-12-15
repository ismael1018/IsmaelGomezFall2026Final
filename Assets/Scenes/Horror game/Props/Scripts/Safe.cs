using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Safe : MonoBehaviour, IInteractable
{
    public Transform hinge;
    public float openAngle = 100f;
    public float openTime = 1f;

    public int bullets = 6;
    public GameObject gunInside;

    [Header("Enemies after pickup")]
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int enemyCount = 1;
    public float spawnDelay = 3f;

    bool used = false;

    public void Interact()
    {
        if (used) return;
        used = true;


        foreach (Collider c in GetComponents<Collider>())
            c.enabled = false;

        StartCoroutine(OpenAndGrab());
    }

    IEnumerator OpenAndGrab()
    {
        Vector3 pivot = hinge != null ? hinge.position : transform.position;
        float total = Mathf.Abs(openAngle);
        float turned = 0f;

        while (turned < total)
        {
            float step = total * Time.deltaTime / openTime;
            step = Mathf.Min(step, total - turned);

            transform.RotateAround(pivot, Vector3.up, step * Mathf.Sign(openAngle));
            turned += step;
            yield return null;
        }

        Shooting shooting = FindFirstObjectByType<Shooting>();
        if (shooting != null)
            shooting.UnlockPistol(bullets);

        if (gunInside != null)
            gunInside.SetActive(false);

        yield return new WaitForSeconds(spawnDelay);
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        if (enemyPrefab == null || spawnPoint == null) return;

        for (int i = 0; i < enemyCount; i++)
        {
            Vector3 pos = spawnPoint.position + new Vector3(i * 1.2f, 0f, 0f);

            if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                pos = hit.position;

            GameObject enemy = Instantiate(enemyPrefab, pos, spawnPoint.rotation);

            EnemyAi ai = enemy.GetComponent<EnemyAi>();
            if (ai != null)
                ai.isChasing = true;
        }
    }
}