using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform holder;
    [SerializeField] private TMP_Text prompt;

    private Pickupable heldItem;
    private PlayerMove movement;

    private void Awake()
    {
        movement = GetComponent<PlayerMove>();
    }

    private void Update()
    {
        Interactable target = FindTarget();
        string message = target == null ? "" : target.GetInteractionPrompt();

        if (prompt != null && prompt.text != message)
            prompt.text = message;

        if (target != null && OVRInput.GetDown(OVRInput.RawButton.A))
            target.Interact(gameObject);
    }

    private Interactable FindTarget()
    {
        if (movement != null && movement.IsClimbing)
            return null;

        if (heldItem != null && heldItem.pickedUp)
            return heldItem;

        foreach (Interactable item in Interactable.ActiveItems)
        {
            if (item.transform.IsChildOf(transform) || !item.InRange(transform))
                continue;
            if (item is Pickupable && holder == null)
                continue;
            if (item is Climb && (movement == null || !movement.enabled))
                continue;

            return item;
        }
        return null;
    }

    public void Hold(Pickupable item)
    {
        item.Pickup(holder);
        if (item.pickedUp)
            heldItem = item;
    }

    private void OnDisable()
    {
        if (prompt != null)
            prompt.text = "";
    }
}
