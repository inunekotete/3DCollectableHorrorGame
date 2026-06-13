using UnityEngine;

public class PickUpObject : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("拾う");
        PlayerPickup player =
            FindFirstObjectByType<PlayerPickup>();

        player.Pickup(this);
    }
}