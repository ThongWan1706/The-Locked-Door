using UnityEngine;

// Keeps the player's head near the seat (cant walk around the area)
// They can still look around and lean a little
[DefaultExecutionOrder(1000)]
public class SeatLock : MonoBehaviour
{
    public Transform head;          // Main Camera
    public float maxLean = 0.15f;   // how far the head can move, in metres

    bool locked;
    Vector3 seat;

    public void Lock()
    {
        seat = head.position;
        locked = true;
    }

    public void Unlock()
    {
        locked = false;
    }

    void LateUpdate()
    {
        if (!locked) return;

        Vector3 offset = head.position - seat;

        // A big jump means the player was teleported, so let go
        if (offset.magnitude > 1f)
        {
            locked = false;
            return;
        }

        if (offset.magnitude > maxLean)
            transform.position -= offset - Vector3.ClampMagnitude(offset, maxLean);
    }
}