using UnityEngine;
using System.Collections;

public class Enemyhealth : MonoBehaviour
{
    public int health;
    public AudioClip deathSound;

    Renderer[] rends;
    Color[] baseColors;
    bool isDead = false;

    void Start()
    {
        rends = GetComponentsInChildren<Renderer>();
        baseColors = new Color[rends.Length];

        for (int i = 0; i < rends.Length; i++)
            baseColors[i] = rends[i].material.color;
    }

    public void TakeDamage()
    {
        if (isDead) return;

        health--;

        if (health <= 0)
        {
            isDead = true;

            if (deathSound != null)
                AudioSource.PlayClipAtPoint(deathSound, transform.position);

            Destroy(gameObject);
        }
        else
        {
            StartCoroutine(FlashRed());
        }
    }

    IEnumerator FlashRed()
    {
        foreach (Renderer r in rends)
            r.material.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < rends.Length; i++)
            rends[i].material.color = baseColors[i];
    }
}