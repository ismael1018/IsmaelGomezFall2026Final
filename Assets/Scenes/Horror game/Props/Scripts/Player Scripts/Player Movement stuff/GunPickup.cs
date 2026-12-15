using UnityEngine;

public class GunPickup : MonoBehaviour, IInteractable
{
    public int bullets = 6;

    public void Interact()
    {
        Shooting shooting = FindFirstObjectByType<Shooting>();
        if (shooting != null)
            shooting.UnlockPistol(bullets);

        Destroy(gameObject);
    }
}
