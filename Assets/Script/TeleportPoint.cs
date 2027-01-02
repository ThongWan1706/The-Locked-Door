using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TeleportPoint : MonoBehaviour
{
    public Transform player;        // XR Origin (XR Rig)
    public SceneFader fader;        // FadeCanvas
    public float waitBefore = 0f;

    [Header("Sitting")]
    public bool seated = false;
    public float eyeHeight = 0.85f; // eye level above this point
    public GameObject locomotion;   // Locomotion, under XR Origin

    public UnityEvent whileBlack;
    public UnityEvent onArrive;

    bool busy;

    public void Go()
    {
        if (!busy) StartCoroutine(Teleport());
    }

    IEnumerator Teleport()
    {
        busy = true;
        yield return new WaitForSeconds(waitBefore);
        yield return fader.Fade(1);

        var body = player.GetComponent<CharacterController>();
        var blocker = player.GetComponent<HeadsetWallBlocker>();
        if (body) body.enabled = false;
        if (blocker) blocker.enabled = false;
        if (locomotion) locomotion.SetActive(!seated);

        // Face the same way as this point's blue arrow
        Transform cam = Camera.main.transform;
        player.RotateAround(cam.position, Vector3.up,
            transform.eulerAngles.y - cam.eulerAngles.y);

        // Seated: set the eye height. Standing: put feet on the floor.
        Vector3 move = transform.position - cam.position;
        move.y = seated
            ? transform.position.y + eyeHeight - cam.position.y
            : transform.position.y - player.position.y;
        player.position += move;
        Physics.SyncTransforms();

        // Walking stays off while sitting
        if (!seated)
        {
            if (body) body.enabled = true;
            if (blocker) blocker.enabled = true;
        }

        // Only wait if something is set to happen while black
        whileBlack.Invoke();
        if (whileBlack.GetPersistentEventCount() > 0)
            yield return new WaitForSeconds(1.5f);

        yield return fader.Fade(0);
        busy = false;
        onArrive.Invoke();
    }
}