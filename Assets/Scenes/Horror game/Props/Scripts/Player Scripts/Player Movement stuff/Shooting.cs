using TMPro;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Camera playerCamera;
    public AudioClip emptySound;
    public TextMeshProUGUI ammoText;

    [Header("Pistol")]
    public bool hasGun = false;
    public GameObject heldGun;
    public float range = 100f;
    public int ammo = 10;
    public AudioClip gunSound;

    [Header("Shotgun")]
    public bool hasShotgun = false;
    public GameObject heldShotgun;
    public float shotgunRange = 20f;
    public int shotgunAmmo = 0;
    public int pellets = 6;
    public float spread = 0.08f;
    public float shotgunCooldown = 1f;
    public AudioClip shotgunSound;

    [HideInInspector] public bool shotgunEquipped = false;

    float nextShotTime = 0f;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        shotgunEquipped = !hasGun && hasShotgun;
        RefreshWeapons();
    }
    void Update()
    {
        ammoText.enabled = hasGun || hasShotgun;

        if (Time.timeScale == 0f) return;

        HandleSwitching();

        if (!hasGun && !hasShotgun) return;

        if (Input.GetMouseButtonDown(0) && Time.time >= nextShotTime)
        {
            if (shotgunEquipped) FireShotgun();
            else FirePistol();
        }
    }

    void HandleSwitching()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && hasGun) Equip(false);
        if (Input.GetKeyDown(KeyCode.Alpha2) && hasShotgun) Equip(true);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if ((scroll != 0f || Input.GetKeyDown(KeyCode.Q)) && hasGun && hasShotgun)
            Equip(!shotgunEquipped);
    }

    void Equip(bool shotgun)
    {
        shotgunEquipped = shotgun;
        RefreshWeapons();
    }

    void RefreshWeapons()
    {
        if (heldGun != null) heldGun.SetActive(hasGun && !shotgunEquipped);
        if (heldShotgun != null) heldShotgun.SetActive(hasShotgun && shotgunEquipped);
        UpdateAmmoUI();
    }

    void FirePistol()
    {
        if (ammo <= 0) { PlayEmpty(); return; }

        ammo--;
        UpdateAmmoUI();
        if (gunSound != null) audioSource.PlayOneShot(gunSound);

        Shoot(playerCamera.transform.forward, range);
    }

    void FireShotgun()
    {
        if (shotgunAmmo <= 0) { PlayEmpty(); return; }

        shotgunAmmo--;
        nextShotTime = Time.time + shotgunCooldown;
        UpdateAmmoUI();
        if (shotgunSound != null) audioSource.PlayOneShot(shotgunSound);

        for (int i = 0; i < pellets; i++)
        {
            Vector3 dir = playerCamera.transform.forward
                + playerCamera.transform.right * Random.Range(-spread, spread)
                + playerCamera.transform.up * Random.Range(-spread, spread);
            Shoot(dir.normalized, shotgunRange);
        }
    }
    void Shoot(Vector3 direction, float maxDistance)
    {
        if (Physics.Raycast(playerCamera.transform.position, direction, out RaycastHit hit, maxDistance))
        {
            Enemyhealth enemy = hit.transform.GetComponent<Enemyhealth>();
            if (enemy != null)
                enemy.TakeDamage();
        }
    }

    void PlayEmpty()
    {
        if (emptySound != null) audioSource.PlayOneShot(emptySound);
    }

    public void AddAmmo(int amount) { ammo += amount; UpdateAmmoUI(); }

    public void AddShotgunAmmo(int amount) { shotgunAmmo += amount; UpdateAmmoUI(); }

    public void UnlockPistol(int bullets)
    {
        hasGun = true;
        ammo += bullets;
        if (!hasShotgun) shotgunEquipped = false;
        RefreshWeapons();
    }

    public void UnlockShotgun(int shells)
    {
        hasShotgun = true;
        shotgunAmmo += shells;
        shotgunEquipped = true;          
        RefreshWeapons();
    }

    void UpdateAmmoUI()
    {
        if (ammoText == null) return;
        ammoText.text = shotgunEquipped ? "Shotgun: " + shotgunAmmo : "Ammo: " + ammo;
    }
}