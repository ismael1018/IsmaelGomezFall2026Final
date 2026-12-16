using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public enum PickupType { PistolAmmo, ShotgunAmmo, Shotgun}
public class AmmoPickup : MonoBehaviour, IInteractable
{
    public PickupType type = PickupType.PistolAmmo;
    public int amount = 5;
    public AudioClip pickupSound;
    [Range(0f, 5f)] public float volume = 1f;

    public GameObject[] enemiesToSpawn;
    public Transform[] spawnPoints;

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

        SpawnEnemies();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);

        Destroy(gameObject);
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < spawnPoints.Length && i < enemiesToSpawn.Length; i++)
        {
            Vector3 pos = spawnPoints[i].position;
            pos += new Vector3(Random.Range(-0.5f, 0.5f), 0f, Random.Range(-0.5f, 0.5f));

            if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                pos = hit.position;

            GameObject e = Instantiate(enemiesToSpawn[i], pos, spawnPoints[i].rotation);
            e.GetComponent<EnemyAi>().isChasing = true;
        }
    }
}