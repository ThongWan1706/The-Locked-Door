using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorInteract : MonoBehaviour
{
    [SerializeField] Animator animator;                 // Animator on WoodenDoorPivot
    [SerializeField] XRSimpleInteractable handle;       // the door knob
    [SerializeField] GameObject prompt;                 // For the red circle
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
        if (handle) handle.selectEntered.AddListener(OnHandleGrabbed);
    }

    void OnDisable()
    {
        if (handle) handle.selectEntered.RemoveListener(OnHandleGrabbed);
    }

    // NEW: called by the red circle, works from any distance
    public void OpenDoor()
    {
        if (isLocked || isOpen) return;
        SetOpen(true);
    }

    // Grabbing the knob still works when the player is close
    void OnHandleGrabbed(SelectEnterEventArgs args)
    {
        if (playerInZone) OpenDoor();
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
        if (prompt) prompt.SetActive(!open);   // NEW: hide when open, show when closed
    }

    public void Unlock() => isLocked = false;
}