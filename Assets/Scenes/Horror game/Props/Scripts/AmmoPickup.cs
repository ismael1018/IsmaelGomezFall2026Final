using UnityEngine;
using UnityEngine.AI;

public enum PickupType { PistolAmmo, ShotgunAmmo, Shotgun}
public class AmmoPickup : MonoBehaviour, IInteractable
{
    public PickupType type = PickupType.PistolAmmo;
    public int amount = 5;
    public AudioClip pickupSound;

    public GameObject enemyToSpawn;
    public Transform spawnPoint;

    public void Interact()
    {
        Shooting shooting = FindFirstObjectByType<Shooting>();
        if (shooting != null)
        {
            switch (type)
            {
                case PickupType.PistolAmmo: shooting.AddAmmo(amount); break;
                case PickupType.ShotgunAmmo: shooting.AddShotgunAmmo(amount); break;
                case PickupType.Shotgun: shooting.UnlockShotgun(amount); break;
            }
        }

        SpawnEnemy();

        Destroy(gameObject);
    }

    void SpawnEnemy()
    {
        if (enemyToSpawn == null || spawnPoint == null) return;

        Vector3 pos = spawnPoint.position;
        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            pos = hit.position;

        GameObject e = Instantiate(enemyToSpawn, pos, spawnPoint.rotation);
        e.GetComponent<EnemyAi>().isChasing = true;
    }
}