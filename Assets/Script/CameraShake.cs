using UnityEngine;

// Add to Camera Offset (the parent of Main Camera).
// A small, smooth tremble. It only moves the view and never tilts it,
// because tilting makes people feel sick quickly in VR.
public class CameraShake : MonoBehaviour
{
    [Range(0, 1)]
    [Tooltip("0 = still, 1 = full shake. PhoneSequence moves this for you.")]
    public float amount = 0f;

    [Range(0, 0.02f)]
    [Tooltip("How far it moves, in metres. Keep this small for VR.")]
    public float distance = 0.006f;
    public float speed = 9f;

    Vector3 lastOffset;

    void LateUpdate()
    {
        float t = Time.time * speed;
        Vector3 offset = new Vector3(
            Mathf.PerlinNoise(t, 0.5f) - 0.5f,
            Mathf.PerlinNoise(0.5f, t) - 0.5f,
            0) * (2 * distance * amount);

        // Only add the difference, so the normal position is never lost
        transform.localPosition += offset - lastOffset;
        lastOffset = offset;
    }
}
