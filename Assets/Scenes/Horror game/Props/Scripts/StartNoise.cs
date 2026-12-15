using UnityEngine;

public class StartNoise : MonoBehaviour
{
    public AudioClip noise;
    public float delay = 4f;

    void Start()
    {
        Invoke(nameof(Play), delay);
    }

    void Play()
    {
        if (noise != null)
            AudioSource.PlayClipAtPoint(noise, transform.position);
    }
}