using UnityEngine;

public class RoomZone : MonoBehaviour
{
    public string displayName;

    public string RoomName => string.IsNullOrEmpty(displayName) ? gameObject.name : displayName;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && RoomNameUI.Instance != null)
            RoomNameUI.Instance.Enter(this);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && RoomNameUI.Instance != null)
            RoomNameUI.Instance.Exit(this);
    }
}