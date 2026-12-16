using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    public Light[] lights;        
    public AudioClip clickSound;
    public bool startsOn = true;

    bool isOn;

    void Start()
    {
        isOn = startsOn;
        SetLights();
    }

    public void Interact()
    {
        isOn = !isOn;
        SetLights();

        if (clickSound != null)
            AudioSource.PlayClipAtPoint(clickSound, transform.position);
    }

    void SetLights()
    {
        foreach (Light l in lights)
            l.enabled = isOn;
    }
}
