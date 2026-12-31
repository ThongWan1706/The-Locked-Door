using TMPro;
using UnityEngine;

public class BlinkHint : MonoBehaviour
{
    public float seconds = 1.5f;      // time for one full pulse
    public float lowestAlpha = 0.3f;  // how faded it gets

    TMP_Text hint;

    void Awake()
    {
        hint = GetComponent<TMP_Text>();
    }

    void Update()
    {
        // Fades smoothly between lowestAlpha and fully visible
        float t = (1 - Mathf.Cos(Time.time * 2 * Mathf.PI / seconds)) / 2;
        hint.alpha = Mathf.Lerp(lowestAlpha, 1f, t);
    }
}