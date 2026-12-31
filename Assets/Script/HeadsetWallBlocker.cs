using UnityEngine;

public class HeadsetWallBlocker : MonoBehaviour
{
    public Transform head;   // drag Main Camera here
    Vector3 lastPos;

    // Runs at the start, and again after each teleport
    void OnEnable()
    {
        lastPos = head.position;
    }

    void LateUpdate()
    {
        // How far did the headset move this frame? (ignore up/down)
        Vector3 move = head.position - lastPos;
        move.y = 0;

        // Check from chest height, because the parapet is below eye level
        Vector3 chest = lastPos + Vector3.down * 0.35f;
        int walls = ~LayerMask.GetMask("Ignore Raycast");

        // Wall in the way? Undo the move.
        if (move != Vector3.zero && Physics.SphereCast(chest, 0.15f, move.normalized,
            out _, move.magnitude + 0.02f, walls, QueryTriggerInteraction.Ignore))
        {
            transform.position -= move;
            Physics.SyncTransforms();
        }

        lastPos = head.position;
    }
}