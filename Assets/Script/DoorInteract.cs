using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorInteract : MonoBehaviour
{
    [SerializeField] Animator animator;                 // Animator on WoodenDoorPivot
    [SerializeField] XRSimpleInteractable handle;       // the door knob
    [SerializeField] bool isLocked = false;
    [SerializeField] float closeDelay = 0.5f;           // wait a bit after leaving

    static readonly int IsOpenHash = Animator.StringToHash("IsOpen");
    bool isOpen;
    bool playerInZone;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        Debug.Log($"DoorInteract ready. Handle = {(handle ? handle.name : "NONE")}");
        if (handle) handle.selectEntered.AddListener(OnHandleGrabbed);
    }
    void OnDisable() => handle.selectEntered.RemoveListener(OnHandleGrabbed);

    void OnHandleGrabbed(SelectEnterEventArgs args)
    {
        if (isLocked || isOpen || !playerInZone) return;
        SetOpen(true);
    }

    // Called by DoorTriggerZone
    public void PlayerEntered()
    {
        playerInZone = true;
        CancelInvoke(nameof(CloseDoor));   // came back before it closed
    }

    public void PlayerExited()
    {
        playerInZone = false;
        if (isOpen) Invoke(nameof(CloseDoor), closeDelay);
    }

    void CloseDoor() => SetOpen(false);

    void SetOpen(bool open)
    {
        isOpen = open;
        animator.SetBool(IsOpenHash, open);
    }

    public void Unlock() => isLocked = false;
}