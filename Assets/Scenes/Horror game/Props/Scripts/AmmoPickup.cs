using UnityEngine;

public enum PickupType { PistolAmmo, ShotgunAmmo, Shotgun}
public class AmmoPickup : MonoBehaviour, IInteractable
{
    public PickupType type = PickupType.PistolAmmo;
    public int amount = 5;
    public AudioClip pickupSound;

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

        Destroy(gameObject);
    }
}