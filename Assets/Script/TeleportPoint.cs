using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TeleportPoint : MonoBehaviour
{
    public Transform player;        // XR Origin (XR Rig)
    public SceneFader fader;        // FadeCanvas
    public float waitBefore = 0f;   // e.g. time to see the door open
    public UnityEvent onArrive;     // what happens after arriving
    public UnityEvent whileBlack;  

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

        // Face the same way as this point's blue arrow
        Transform cam = Camera.main.transform;
        player.RotateAround(cam.position, Vector3.up,
            transform.eulerAngles.y - cam.eulerAngles.y);

        // Put the player's head above this point, feet on the floor
        Vector3 move = transform.position - cam.position;
        move.y = transform.position.y - player.position.y;
        player.position += move;
        Physics.SyncTransforms();

        if (body) body.enabled = true;
        if (blocker) blocker.enabled = true;

        whileBlack.Invoke();
        yield return new WaitForSeconds(1.5f);   // time for the door to close
        yield return fader.Fade(0);
        busy = false;
        onArrive.Invoke();
    }
}