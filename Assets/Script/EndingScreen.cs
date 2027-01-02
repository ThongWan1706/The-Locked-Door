using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Fades in the ending messages one after another and keeps them on screen.
public class EndingScreen : MonoBehaviour
{
    public TMP_Text[] messages;        // in the order they should appear
    public float waitBefore = 1.5f;
    public float fadeSeconds = 1.5f;
    public float secondsBetween = 4f;  // reading time before the next one
    public float holdAtEnd = 10f;      // reading time after the last one

    public UnityEvent onFinished;      // e.g. go back to the main menu

    void Awake()
    {
        foreach (TMP_Text message in messages) message.alpha = 0;
    }

    [ContextMenu("Test Show")]
    public void Show()
    {
        StartCoroutine(ShowAll());
    }

    IEnumerator ShowAll()
    {
        yield return new WaitForSeconds(waitBefore);

        for (int i = 0; i < messages.Length; i++)
        {
            while (messages[i].alpha < 1)
            {
                messages[i].alpha = Mathf.MoveTowards(messages[i].alpha, 1,
                    Time.deltaTime / Mathf.Max(0.01f, fadeSeconds));
                yield return null;
            }

            if (i < messages.Length - 1) yield return new WaitForSeconds(secondsBetween);
        }

        yield return new WaitForSeconds(holdAtEnd);
        onFinished.Invoke();
    }
}