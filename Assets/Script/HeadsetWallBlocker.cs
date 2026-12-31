using UnityEngine;

public class HeadsetWallBlocker : MonoBehaviour
{
    public Transform head;   // drag Main Camera here
    Vector3 lastPos;

    void Start()
    {
        lastPos = head.position;
    }

    void LateUpdate()
    {
        // Calculate how far did the headset move this frame
        Vector3 move = head.position - lastPos;
        move.y = 0;

        // Check from chest height, because the parapet is below eye level
        Vector3 chest = lastPos + Vector3.down * 0.35f;
        int walls = ~LayerMask.GetMask("Ignore Raycast");

        // Undo the move if the wall is there
        if (move != Vector3.zero && Physics.SphereCast(chest, 0.15f, move.normalized,
            out _, move.magnitude + 0.02f, walls, QueryTriggerInteraction.Ignore))
        {
            transform.position -= move;
            Physics.SyncTransforms();
        }

        lastPos = head.position;
    }
}