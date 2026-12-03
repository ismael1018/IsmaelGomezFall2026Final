using UnityEngine;
using System.Collections;

public class Safe : MonoBehaviour, IInteractable
{
    public Transform hinge;
    public float openAngle = 100f;    
    public float openTime = 1f;

    public int bullets = 6;
    public GameObject gunInside;       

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
    }
}