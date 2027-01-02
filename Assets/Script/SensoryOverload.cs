using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// The argument gets louder while the player's view gets darker.
public class SensoryOverload : MonoBehaviour
{
    public AudioSource argument;       // the parents' argument audio
    public AudioSource panting;        // the player's breathing (optional)
    public DarknessVision darkness;    // on Main Camera

    [Header("Timing (seconds)")]
    public float waitBefore = 2f;      // quiet time before the argument starts
    public float buildUp = 15f;        // time to reach the worst point

    [Header("Volume")]
    [Range(0, 1)] public float startVolume = 0.02f;
    [Range(0, 1)] public float peakVolume = 1f;

    [Header("Panting")]
    [Range(0, 1)]
    [Tooltip("When the panting begins. 0.3 = after 30% of the build up.")]
    public float pantingStartsAt = 0.3f;
    [Range(0, 1)] public float pantingPeakVolume = 0.7f;

    [Header("Darkness")]
    [Range(0, 1)]
    [Tooltip("When the darkness begins. 0.3 = after 30% of the build up.")]
    public float darknessStartsAt = 0.3f;
    [Range(0, 1)] public float peakDarkness = 1f;

    [Header("After calming down (e.g. headphones on)")]
    [Range(0, 1)] public float calmVolume = 0.05f;
    [Range(0, 1)] public float calmPanting = 0f;
    [Range(0, 1)] public float calmDarkness = 0.4f;
    public float calmSeconds = 2f;

    public UnityEvent onPeak;          // what happens at the worst point

    bool started;

    void Start()
    {
        // Make sure the argument is silent until Begin is called
        if (!started)
        {
            argument.playOnAwake = false;
            argument.Stop();

            if (panting)
            {
                panting.playOnAwake = false;
                panting.Stop();
            }
        }
    }

    // Starts the build up. Right-click the component title to test it in Play mode.
    [ContextMenu("Test Begin")]
    public void Begin()
    {
        if (started) return;
        started = true;
        Debug.Log("SensoryOverload: Begin was called", this);
        StartCoroutine(BuildUp());
    }

    // Call this when the player puts the headphones on
    [ContextMenu("Test Calm Down")]
    public void CalmDown()
    {
        StopAllCoroutines();
        StartCoroutine(Calm());
    }

    IEnumerator BuildUp()
    {
        yield return new WaitForSeconds(waitBefore);

        argument.volume = startVolume;
        argument.Play();
        Debug.Log("SensoryOverload: argument started", this);

        // Ears notice volume in steps of "times louder", so the volume is
        // multiplied up steadily instead of added
        float from = Mathf.Max(0.001f, startVolume);
        float to = Mathf.Max(0.001f, peakVolume);

        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1, t + Time.deltaTime / Mathf.Max(0.01f, buildUp));
            argument.volume = from * Mathf.Pow(to / from, t);

            // The panting fades in part way through
            if (panting && t >= pantingStartsAt)
            {
                if (!panting.isPlaying) panting.Play();
                float p = Mathf.InverseLerp(Mathf.Min(pantingStartsAt, 0.99f), 1f, t);
                panting.volume = pantingPeakVolume * p;
            }

            float d = Mathf.InverseLerp(Mathf.Min(darknessStartsAt, 0.99f), 1f, t);
            darkness.amount = peakDarkness * d;

            yield return null;
        }

        Debug.Log("SensoryOverload: peak reached", this);
        onPeak.Invoke();
    }

    IEnumerator Calm()
    {
        float fromVolume = argument.volume;
        float fromPanting = panting ? panting.volume : 0;
        float fromDarkness = darkness.amount;

        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1, t + Time.deltaTime / Mathf.Max(0.01f, calmSeconds));
            argument.volume = Mathf.Lerp(fromVolume, calmVolume, t);
            if (panting) panting.volume = Mathf.Lerp(fromPanting, calmPanting, t);
            darkness.amount = Mathf.Lerp(fromDarkness, calmDarkness, t);
            yield return null;
        }
    }
}