using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Clears the whole scene, leaves the player in an empty black space,
// then fades in the ending messages one after another.
// Add to the ending canvas (World Space, NOT under Main Camera).
public class EndingScreen : MonoBehaviour
{
    [Header("Messages, in the order they appear")]
    public TMP_Text[] messages;
    public float waitBefore = 1.5f;
    public float fadeSeconds = 1.5f;
    public float secondsBetween = 4f;  // reading time before the next one
    public float holdAtEnd = 10f;      // reading time after the last one

    [Header("Empty black space")]
    [Tooltip("Optional. The whole scene is hidden automatically.")]
    public GameObject[] clearThese;
    public DarknessVision darkness;    // on Main Camera
    public float distance = 2f;        // how far the text floats from the player
    [Tooltip("The text drifts back into view if the player looks away.")]
    public bool followPlayer = true;

    public UnityEvent onFinished;      // e.g. go back to the main menu

    Canvas canvas;
    bool started;
    bool placed;
    bool drifting;
    Vector3 direction;

    void Awake()
    {
        // Hidden until the ending
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
        foreach (TMP_Text message in messages) message.alpha = 0;

        if (darkness == null) darkness = FindFirstObjectByType<DarknessVision>();
        if (messages.Length == 0) Debug.LogError("EndingScreen: Messages is empty", this);
    }

    [ContextMenu("Test Show")]
    public void Show()
    {
        if (started) return;
        started = true;
        Debug.Log("EndingScreen: Show was called", this);
        StartCoroutine(ShowAll());
    }

    IEnumerator ShowAll()
    {
        yield return null;   // let the darkness finish first
        ClearScene();
        PlaceInFront();
        canvas.sortingOrder = 50;   // above the darkness, below the fade
        canvas.enabled = true;

        // Undo anything left over from the main menu that would hide the text
        foreach (CanvasGroup group in GetComponentsInChildren<CanvasGroup>(true)) group.alpha = 1;
        foreach (TMP_Text message in messages)
            for (Transform t = message.transform; t && t != transform; t = t.parent)
                t.gameObject.SetActive(true);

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

        Debug.Log("EndingScreen: all messages shown", this);
        yield return new WaitForSeconds(holdAtEnd);
        onFinished.Invoke();
    }

    void ClearScene()
    {
        // Black background instead of the sky
        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        foreach (GameObject thing in clearThese)
        {
            if (!thing) continue;

            // Clearing these would hide the ending itself
            if (transform.IsChildOf(thing.transform) || cam.transform.IsChildOf(thing.transform))
            {
                Debug.LogWarning("EndingScreen: skipped " + thing.name + ", the ending needs it", this);
                continue;
            }
            thing.SetActive(false);
        }

        HideEverythingElse(cam.transform.root);

        // The space is already black, so the darkness filter can go
        if (darkness) darkness.enabled = false;
    }

    // Hides everything you can see, except the player and this ending text
    void HideEverythingElse(Transform player)
    {
        int hidden = 0;

        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (r.transform.IsChildOf(player) || r.transform.IsChildOf(transform)) continue;
            if (r.gameObject.scene != gameObject.scene) continue;
            r.enabled = false;
            hidden++;
        }

        // Circles, phone and laptop screens, and any conversation still showing
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (c.transform.IsChildOf(transform) || c.GetComponent<SceneFader>()) continue;
            if (c.gameObject.scene != gameObject.scene) continue;
            c.enabled = false;
            hidden++;
        }

        Debug.Log("EndingScreen: cleared " + hidden + " things", this);
    }

    // Puts the text where the player is looking
    void PlaceInFront()
    {
        direction = LookDirection();
        placed = true;
        ApplyPlace();
    }

    void LateUpdate()
    {
        if (!placed) return;

        if (followPlayer)
        {
            // Only move when the player looks well away, so it is not stuck to their face
            Vector3 look = LookDirection();
            float away = Vector3.Angle(direction, look);
            if (away > 25f) drifting = true;
            if (away < 3f) drifting = false;
            if (drifting) direction = Vector3.Slerp(direction, look, 1 - Mathf.Exp(-2f * Time.deltaTime));
        }

        ApplyPlace();
    }

    void ApplyPlace()
    {
        transform.SetPositionAndRotation(
            Camera.main.transform.position + direction * distance,
            Quaternion.LookRotation(direction, Vector3.up));
    }

    // Where the player looks, but never too far up or down
    static Vector3 LookDirection()
    {
        Vector3 angles = Camera.main.transform.eulerAngles;
        float pitch = Mathf.Clamp(Mathf.DeltaAngle(0, angles.x), -30f, 30f);
        return Quaternion.Euler(pitch, angles.y, 0) * Vector3.forward;
    }
}