using UnityEngine;
using UnityEngine.UI;

public class RedCirclePrompt : MonoBehaviour
{
    public float biggerBy = 0.2f;   // 0.2 = grows by 20%
    public float seconds = 1.5f;    // time for one full pulse

    Vector3 startScale;
    Transform cam;

    void Awake()
    {
        startScale = transform.localScale;

        // Every circle hides itself after it is clicked
        Button button = GetComponentInChildren<Button>(true);
        if (button) button.onClick.AddListener(() => gameObject.SetActive(false));
    }

    void Start()
    {
        cam = Camera.main.transform;
        GetComponent<Canvas>().worldCamera = Camera.main;
    }

    void Update()
    {
        // Pulse
        float t = (1 - Mathf.Cos(Time.time * 2 * Mathf.PI / seconds)) / 2;
        transform.localScale = startScale * (1 + biggerBy * t);

        // Face the player
        transform.forward = transform.position - cam.position;
    }
}