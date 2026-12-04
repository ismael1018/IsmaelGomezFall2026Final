using TMPro;
using UnityEngine;
using System.Collections;

public class MessageUi : MonoBehaviour
{
    public static MessageUi Instance;
    public TextMeshProUGUI messageText;

    Coroutine running;

    void Awake()
    {
        Instance = this;
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    public void Show(string message, float seconds = 4f)
    {
        if (messageText == null) return;

        if (running != null)
            StopCoroutine(running);

        running = StartCoroutine(ShowRoutine(message, seconds));
    }

    IEnumerator ShowRoutine(string message, float seconds)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(seconds);
        messageText.gameObject.SetActive(false);
        running = null;
    }
}