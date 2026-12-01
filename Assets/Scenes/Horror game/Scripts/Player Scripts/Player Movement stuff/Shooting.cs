using TMPro;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Camera playerCamera;
    public float range = 100f;
    public AudioClip gunSound;
    public AudioClip emptySound;
    public bool hasGun = false;
    public GameObject heldGun;

    public int ammo = 10;
    public TextMeshProUGUI ammoText;

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateAmmoUI();

        if (ammoText != null)
            ammoText.gameObject.SetActive(hasGun);

        if (heldGun != null)
            heldGun.SetActive(hasGun);
    }
    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (!hasGun) return;

        if (Input.GetMouseButtonDown(0))
            Shoot();
    }
    void Shoot()
    {
        if (ammo <= 0)
        {
            if (emptySound != null)
                audioSource.PlayOneShot(emptySound);
            return;
        }

        ammo--;
        UpdateAmmoUI();

        if (gunSound != null)
            audioSource.PlayOneShot(gunSound);

        RaycastHit hit;

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            Enemyhealth enemy = hit.transform.GetComponent<Enemyhealth>();
            if (enemy != null)
                enemy.TakeDamage();
        }
    }

    public void AddAmmo(int amount)
    {
        ammo += amount;
        UpdateAmmoUI();
    }

    public void UnlockPistol(int bullets)
    {
        hasGun = true;
        ammo += bullets;

        if (ammoText != null)
            ammoText.gameObject.SetActive(true);

        UpdateAmmoUI();

        if (heldGun != null)
            heldGun.SetActive(true);
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
            ammoText.text = "Ammo: " + ammo;
    }
}
    