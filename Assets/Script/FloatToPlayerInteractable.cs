using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Look at the object and press the interact key. It lifts off its surface, then depending on Mode:
///  - WearOnHead:    floats up to your face, turns to face the right way, rises over your head and
///                   lowers onto it, as if you were putting the headphones on.
///  - FlyIntoPlayer: speeds into the player and disappears (collected).
///  - HoverInFront:  floats to a point in front of the camera and hovers there.
/// Put this on the object (e.g. "Headphones"). It needs a Collider on itself or a child.
/// </summary>
public class FloatToPlayerInteractable : MonoBehaviour
{
    public enum Mode { WearOnHead, FlyIntoPlayer, HoverInFront }

    [Header("Mode")]
    public Mode mode = Mode.WearOnHead;
    [Tooltip("Speeds up (or slows down) the whole animation. 1 = normal, 1.6 = 60% faster.")]
    [Range(0.25f, 4f)] public float speedMultiplier = 1.6f;

    float Dt => Time.deltaTime * speedMultiplier;

    [Header("References")]
    [Tooltip("Player camera. Left empty, Camera.main is used.")]
    public Camera playerCamera;
    [Tooltip("Optional UI object (e.g. 'Press E') shown while the player looks at this.")]
    public GameObject interactPrompt;
    [Tooltip("Optional: plays once the headphones are on (music, muffled ambience, etc.).")]
    public AudioSource playWhenWorn;

    [Header("Interaction")]
    public float interactDistance = 3f;
#if ENABLE_INPUT_SYSTEM
    public Key interactKey = Key.E;
#else
    public KeyCode interactKey = KeyCode.E;
#endif
    public LayerMask raycastMask = ~0;

    [Header("Lift Off")]
    public float riseHeight = 0.2f;
    public float riseTime = 0.5f;
    [Tooltip("While lifting off, turn to stand upright (band on top) facing the player. Uses Wear Rotation Euler to know which way is 'upright' for the model.")]
    public bool standUpOnPickup = true;

    [Header("Wear On Head")]
    [Tooltip("OFF: it lifts straight up and flies to your face without turning; it only lines up with your head while going on.\nON: it turns to face you on the way.")]
    public bool turnWhileFlying = false;
    [Tooltip("Rotation relative to the camera while wearing. Adjust until the headband is on top and the ear cups are left/right.")]
    public Vector3 wearRotationEuler = new Vector3(0f, 180f, 0f);
    [Tooltip("How far in front of your face it stops to 'present' itself.")]
    public float faceDistance = 0.5f;
    public float toFaceTime = 1.0f;
    public float pauseAtFace = 0.25f;
    [Tooltip("How high above your eyes it lifts before coming down.")]
    public float overHeadHeight = 0.3f;
    public float overHeadTime = 0.5f;
    [Tooltip("Final position relative to the camera (y up, z forward). Slightly above and behind the eyes = on the head.")]
    public Vector3 onHeadOffset = new Vector3(0f, 0.05f, -0.05f);
    public float onHeadTime = 0.45f;
    [Tooltip("Hide the headphones once they're on (recommended: otherwise they'd sit inside the camera).")]
    public bool hideWhenWorn = true;

    [Header("Fly Into Player")]
    public float flyStartSpeed = 1.5f;
    public float flyAcceleration = 10f;
    public float flyMaxSpeed = 12f;
    public Vector3 flyTargetOffset = new Vector3(0f, -0.3f, 0f);
    public float flySpinSpeed = 360f;
    public float collectDistance = 0.35f;
    public float shrinkStartDistance = 1.2f;

    [Header("Hover In Front")]
    public float holdDistance = 0.7f;
    public Vector3 holdOffset = new Vector3(0f, -0.1f, 0f);
    public Vector3 holdRotationEuler = new Vector3(0f, 180f, 0f);
    public float travelSmoothing = 3f;
    public float bobAmplitude = 0.015f;
    public float bobFrequency = 1.5f;

    [Header("Events")]
    public UnityEvent onInteract;
    [Tooltip("Fires when it's worn / collected / arrived in front of you.")]
    public UnityEvent onArrived;

    private enum State { Idle, Rising, ToFace, PauseAtFace, OverHead, OnHead, Flying, Hovering, Done }
    private State state = State.Idle;

    private Collider[] colliders;
    private Vector3 phaseStartPos;
    private Quaternion phaseStartRot;
    private float phaseTimer;
    private float flySpeed;
    private Vector3 originalScale;
    private bool arrivedFired;
    private Quaternion uprightRot;

    // Upright, facing the player horizontally (ignores camera pitch so it stands straight up).
    Quaternion UprightRot()
    {
        Vector3 fwd = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up);
        if (fwd.sqrMagnitude < 0.0001f) fwd = playerCamera.transform.up;
        return Quaternion.LookRotation(fwd.normalized, Vector3.up) * Quaternion.Euler(wearRotationEuler);
    }

    void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        colliders = GetComponentsInChildren<Collider>();
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerCamera == null) return;

        switch (state)
        {
            case State.Idle:        UpdateIdle(); break;
            case State.Rising:      UpdateRising(); break;
            case State.ToFace:      UpdateWearPhase(FacePos(), turnWhileFlying ? WearRot() : phaseStartRot, toFaceTime, State.PauseAtFace); break;
            case State.PauseAtFace: UpdatePause(); break;
            case State.OverHead:    UpdateWearPhase(OverHeadPos(), WearRot(), overHeadTime, State.OnHead); break;
            case State.OnHead:      UpdateWearPhase(OnHeadPos(), WearRot(), onHeadTime, State.Done); break;
            case State.Flying:      UpdateFlying(); break;
            case State.Hovering:    UpdateHovering(); break;
            case State.Done:        if (!hideWhenWorn && mode == Mode.WearOnHead) FollowHead(); break;
        }
    }

    // ---------------- Idle / interaction ----------------
    void UpdateIdle()
    {
        bool lookingAtMe = IsPlayerLookingAtMe();
        if (interactPrompt != null && interactPrompt.activeSelf != lookingAtMe)
            interactPrompt.SetActive(lookingAtMe);

        if (lookingAtMe && InteractPressed())
            BeginFloat();
    }

    bool IsPlayerLookingAtMe()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, raycastMask, QueryTriggerInteraction.Ignore))
            return hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform);
        return false;
    }

    bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame;
#else
        return Input.GetKeyDown(interactKey);
#endif
    }

    /// <summary>Can also be called from another interaction system or a UnityEvent.</summary>
    public void BeginFloat()
    {
        if (state != State.Idle) return;
        if (interactPrompt != null) interactPrompt.SetActive(false);

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        foreach (var c in colliders) c.enabled = false;

        originalScale = transform.localScale;
        uprightRot = UprightRot();
        StartPhase(State.Rising);
        onInteract?.Invoke();
    }

    void StartPhase(State next)
    {
        state = next;
        phaseTimer = 0f;
        phaseStartPos = transform.position;
        phaseStartRot = transform.rotation;
    }

    static float Ease(float t) => t * t * (3f - 2f * t); // smoothstep

    // ---------------- Lift off ----------------
    void UpdateRising()
    {
        phaseTimer += Dt;
        float t = Ease(Mathf.Clamp01(phaseTimer / riseTime));
        transform.position = phaseStartPos + Vector3.up * (riseHeight * t);
        if (standUpOnPickup && mode == Mode.WearOnHead)
            transform.rotation = Quaternion.Slerp(phaseStartRot, uprightRot, t);

        if (phaseTimer >= riseTime)
        {
            switch (mode)
            {
                case Mode.WearOnHead:    StartPhase(State.ToFace); break;
                case Mode.FlyIntoPlayer: flySpeed = flyStartSpeed; StartPhase(State.Flying); break;
                case Mode.HoverInFront:  StartPhase(State.Hovering); break;
            }
        }
    }

    // ---------------- Wear on head ----------------
    Quaternion WearRot() => playerCamera.transform.rotation * Quaternion.Euler(wearRotationEuler);

    Vector3 FacePos()
    {
        Transform cam = playerCamera.transform;
        return cam.position + cam.forward * faceDistance;
    }

    Vector3 OverHeadPos()
    {
        Transform cam = playerCamera.transform;
        return cam.position + cam.up * overHeadHeight + cam.forward * 0.1f;
    }

    Vector3 OnHeadPos()
    {
        Transform cam = playerCamera.transform;
        return cam.position + cam.rotation * onHeadOffset;
    }

    // Moves from where the phase started to a live target (it follows if the player moves or looks around).
    void UpdateWearPhase(Vector3 target, Quaternion targetRot, float duration, State next)
    {
        phaseTimer += Dt;
        float t = Ease(Mathf.Clamp01(phaseTimer / Mathf.Max(0.01f, duration)));

        transform.position = Vector3.Lerp(phaseStartPos, target, t);
        transform.rotation = Quaternion.Slerp(phaseStartRot, targetRot, t);

        if (phaseTimer >= duration)
        {
            if (next == State.Done) FinishWearing();
            else StartPhase(next);
        }
    }

    void UpdatePause()
    {
        phaseTimer += Dt;
        // Gentle bob while it presents itself, still facing the player
        Vector3 pos = FacePos() + playerCamera.transform.up * (Mathf.Sin(phaseTimer * 8f) * 0.005f);
        transform.position = pos;
        if (turnWhileFlying) transform.rotation = WearRot();
        if (phaseTimer >= pauseAtFace) StartPhase(State.OverHead);
    }

    void FinishWearing()
    {
        state = State.Done;
        if (hideWhenWorn) gameObject.SetActive(false);
        if (playWhenWorn != null) playWhenWorn.Play();
        FireArrived();
    }

    void FollowHead()
    {
        transform.position = OnHeadPos();
        transform.rotation = WearRot();
    }

    // ---------------- Fly into player ----------------
    void UpdateFlying()
    {
        Transform cam = playerCamera.transform;
        Vector3 target = cam.position + cam.rotation * flyTargetOffset;

        flySpeed = Mathf.Min(flySpeed + flyAcceleration * Dt, flyMaxSpeed);
        transform.position = Vector3.MoveTowards(transform.position, target, flySpeed * Dt);
        transform.Rotate(Vector3.up, flySpinSpeed * Dt, Space.World);

        float dist = Vector3.Distance(transform.position, target);
        if (shrinkStartDistance > 0f)
            transform.localScale = originalScale * Mathf.Lerp(0.15f, 1f, Mathf.Clamp01(dist / shrinkStartDistance));

        if (dist <= collectDistance)
        {
            state = State.Done;
            gameObject.SetActive(false);
            FireArrived();
        }
    }

    // ---------------- Hover in front ----------------
    void UpdateHovering()
    {
        Transform cam = playerCamera.transform;
        Vector3 target = cam.position + cam.forward * holdDistance + cam.rotation * holdOffset;
        target += cam.up * (Mathf.Sin(Time.time * bobFrequency * Mathf.PI * 2f) * bobAmplitude);

        float k = 1f - Mathf.Exp(-travelSmoothing * Dt);
        transform.position = Vector3.Lerp(transform.position, target, k);
        transform.rotation = Quaternion.Slerp(transform.rotation, cam.rotation * Quaternion.Euler(holdRotationEuler), k);

        if (!arrivedFired && Vector3.Distance(transform.position, target) < 0.05f + bobAmplitude)
            FireArrived();
    }

    void FireArrived()
    {
        if (arrivedFired) return;
        arrivedFired = true;
        onArrived?.Invoke();
    }
}