using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorInteract : MonoBehaviour
{
    [SerializeField] Animator animator;                 // Animator on WoodenDoorPivot
    [SerializeField] XRSimpleInteractable handle;       // the door knob
    [SerializeField] GameObject prompt;                 // the red circle
    [SerializeField] bool isLocked = false;
    [SerializeField] float closeDelay = 0.5f;           // wait a bit after leaving

    [Header("Sounds")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip openSound;
    [SerializeField] AudioClip closeSound;

    public UnityEvent onOpened;                         // what happens after the door opens

    static readonly int IsOpenHash = Animator.StringToHash("IsOpen");
    bool isOpen;
    bool playerInZone;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        if (handle) handle.selectEntered.AddListener(OnHandleGrabbed);
    }

    void OnDisable()
    {
        if (handle) handle.selectEntered.RemoveListener(OnHandleGrabbed);
    }

    // Called by the red circle, works from any distance
    public void OpenDoor()
    {
        if (isLocked || isOpen) return;
        SetOpen(true);
        onOpened.Invoke();
    }

    // Grabbing the knob works when the player is close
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

    // Called by DoorTriggerZone, and by Point_LivingRoom
    public void PlayerExited()
    {
        playerInZone = false;
        if (isOpen) Invoke(nameof(CloseDoor), closeDelay);
    }

    void CloseDoor()
    {
        if (isOpen) SetOpen(false);
    }

    void SetOpen(bool open)
    {
        isOpen = open;
        animator.SetBool(IsOpenHash, open);
        if (prompt && open) prompt.SetActive(false);   // hide the circle for good

        // Play the matching sound
        AudioClip clip = open ? openSound : closeSound;
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }

    // Called when the conversation finishes
    public void Unlock() => isLocked = false;
}