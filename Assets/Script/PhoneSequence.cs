using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// The phone buzzes, one new message pops up per buzz, and the view gets darker.
// After the last message everything goes black and silent.
public class PhoneSequence : MonoBehaviour
{
    [Header("Phone")]
    public Transform phone;            // the phone model on the desk
    public Image screen;               // the picture on the phone's screen
    public Sprite[] screens;           // 0 = no messages, then one more message each

    [Header("Sounds")]
    public AudioSource phoneAudio;
    public AudioClip vibrateSound;
    public AudioClip pingSound;

    [Header("Timing (seconds)")]
    public float waitBefore = 1f;
    public float firstGap = 3.5f;      // time between the first messages
    public float lastGap = 1.5f;       // time between the last messages
    public float holdLastMessage = 2f;

    [Header("Vibration")]
    public float vibrateSeconds = 0.6f;
    public float shakeDistance = 0.002f;
    public float shakeAngle = 1.5f;

    [Header("Darkness")]
    public DarknessVision darkness;    // on Main Camera
    [Range(0, 1)]
    [Tooltip("How dark the middle is by the last message, before it goes black.")]
    public float lastMessageDarkness = 0.7f;
    public float blackSeconds = 1.5f;  // time to go fully black

    [Header("Blur and shake")]
    [Range(0, 1)] public float peakBlur = 0.8f;
    public CameraShake cameraShake;    // on Camera Offset (optional)
    [Range(0, 1)] public float peakShake = 1f;

    [Header("At the end")]
    public AudioSource[] soundsToStop; // argument, panting, house ambient
    public GameObject[] hideWhenBlack; // e.g. Left Controller, Right Controller

    public UnityEvent onStart;         // e.g. start the last conversation
    public UnityEvent onBlack;         // e.g. show the ending message

    bool started;

    [ContextMenu("Test Begin")]
    public void Begin()
    {
        if (started) return;
        started = true;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (screens.Length > 0) screen.sprite = screens[0];
        onStart.Invoke();
        StartCoroutine(RaiseDarkness());
        yield return new WaitForSeconds(waitBefore);

        int messages = screens.Length - 1;
        for (int i = 1; i <= messages; i++)
        {
            screen.sprite = screens[i];
            if (vibrateSound) phoneAudio.PlayOneShot(vibrateSound);
            if (pingSound) phoneAudio.PlayOneShot(pingSound);
            yield return Vibrate();

            if (i < messages)
                yield return new WaitForSeconds(GapAfter(i, messages));
        }

        yield return new WaitForSeconds(holdLastMessage);
        yield return GoBlack();
        Debug.Log("PhoneSequence: screen is black, running On Black", this);
        if (onBlack.GetPersistentEventCount() == 0)
            Debug.LogError("PhoneSequence: On Black is empty, so the ending will not show", this);
        onBlack.Invoke();
    }

    // The messages arrive faster and faster
    float GapAfter(int i, int messages)
    {
        float t = messages > 2 ? (i - 1f) / (messages - 2f) : 0;
        return Mathf.Lerp(firstGap, lastGap, t);
    }

    IEnumerator Vibrate()
    {
        Vector3 position = phone.position;
        Quaternion rotation = phone.rotation;

        float time = 0;
        while (time < vibrateSeconds)
        {
            time += Time.deltaTime;
            Vector2 move = Random.insideUnitCircle * shakeDistance;
            phone.position = position + new Vector3(move.x, 0, move.y);
            phone.rotation = Quaternion.AngleAxis(Random.Range(-shakeAngle, shakeAngle), Vector3.up) * rotation;
            yield return null;
        }

        phone.SetPositionAndRotation(position, rotation);
    }

    // Gets darker for as long as the messages are arriving
    IEnumerator RaiseDarkness()
    {
        int messages = Mathf.Max(1, screens.Length - 1);
        float length = waitBefore + messages * vibrateSeconds + holdLastMessage;
        for (int i = 1; i < messages; i++) length += GapAfter(i, messages);

        yield return ChangeView(lastMessageDarkness, peakShake, Mathf.Max(0.1f, length - 0.2f));
    }

    IEnumerator ChangeView(float center, float shake, float seconds)
    {
        float fromAmount = darkness.amount;
        float fromEdge = darkness.edgeDarkness;
        float fromCenter = darkness.centerDarkness;
        float fromBlur = darkness.blur;
        float fromShake = cameraShake ? cameraShake.amount : 0;

        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1, t + Time.deltaTime / Mathf.Max(0.01f, seconds));
            darkness.amount = Mathf.Lerp(fromAmount, 1, t);
            darkness.edgeDarkness = Mathf.Lerp(fromEdge, 1, t);
            darkness.centerDarkness = Mathf.Lerp(fromCenter, center, t);
            darkness.blur = Mathf.Lerp(fromBlur, peakBlur, t);
            if (cameraShake) cameraShake.amount = Mathf.Lerp(fromShake, shake, t);
            yield return null;
        }
    }

    IEnumerator GoBlack()
    {
        StartCoroutine(ChangeView(1, 0, blackSeconds));

        var from = new float[soundsToStop.Length];
        for (int i = 0; i < from.Length; i++)
            if (soundsToStop[i]) from[i] = soundsToStop[i].volume;

        Color color = screen.color;
        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1, t + Time.deltaTime / Mathf.Max(0.01f, blackSeconds));
            for (int i = 0; i < from.Length; i++)
                if (soundsToStop[i]) soundsToStop[i].volume = from[i] * (1 - t);
            screen.color = new Color(color.r, color.g, color.b, color.a * (1 - t));
            yield return null;
        }

        foreach (AudioSource sound in soundsToStop) if (sound) sound.Stop();
        foreach (GameObject thing in hideWhenBlack) if (thing) thing.SetActive(false);
    }
}