using UnityEngine;

public class DeadBody : MonoBehaviour, IInteractable
{
    [TextArea(2, 5)]
    public string message = "Oh no... Dad, what happened to you? His gun... it's in the safe in my parents' room.";
    public float seconds = 5f;

    public void Interact()
    {
        if (MessageUi.Instance != null)
            MessageUi.Instance.Show(message, seconds);

        Destroy(this);
    }
}