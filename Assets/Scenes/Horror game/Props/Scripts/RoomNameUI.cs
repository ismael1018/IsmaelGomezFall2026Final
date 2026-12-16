using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RoomNameUI : MonoBehaviour
{
    public static RoomNameUI Instance;
    TextMeshProUGUI text;
    List<RoomZone> zones = new List<RoomZone>();

    void Awake()
    {
        Instance = this;
        text = GetComponent<TextMeshProUGUI>();
        text.text = "";
    }

    public void Enter(RoomZone zone)
    {
        zones.Remove(zone);
        zones.Add(zone);
        Refresh();
    }

    public void Exit(RoomZone zone)
    {
        zones.Remove(zone);
        Refresh();
    }

    void Refresh()
    {
        text.text = zones.Count > 0 ? zones[zones.Count - 1].RoomName : "";
    }
}