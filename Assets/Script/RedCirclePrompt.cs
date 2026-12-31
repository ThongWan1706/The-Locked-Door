using UnityEngine;

public class RedCirclePrompt : MonoBehaviour
{
    public float biggerBy = 0.2f;       // 0.2 = grows by 20%
    public float seconds = 1.5f;        // time for one full pulse
    public float showDistance = 3f;     // how close the player must be

    Vector3 startScale;
    Canvas canvas;
    Transform cam;

    void Start()
    {
        startScale = transform.localScale;
        canvas = GetComponent<Canvas>();
        cam = Camera.main.transform;
        canvas.worldCamera = Camera.main;   // sets the Event Camera
    }

    void Update()
    {
        // Only show when the player is near
        canvas.enabled = Vector3.Distance(transform.position, cam.position) < showDistance;

        // Pulse
        float t = (1 - Mathf.Cos(Time.time * 2 * Mathf.PI / seconds)) / 2;
        transform.localScale = startScale * (1 + biggerBy * t);

        // Face the player
        transform.forward = transform.position - cam.position;
    }
}