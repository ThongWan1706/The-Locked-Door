using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DoorTriggerZone : MonoBehaviour
{
    [SerializeField] DoorInteract door;
    [SerializeField] string playerTag = "Player";
    int inside;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (++inside == 1) door.PlayerEntered();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (--inside == 0) door.PlayerExited();
    }
}