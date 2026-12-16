using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform holder;
    [SerializeField] private TMP_Text prompt;
    [SerializeField] private GameObject promptPanel;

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

        if (promptPanel != null)
            promptPanel.SetActive(message != "");

        if (target != null && OVRInput.GetDown(OVRInput.RawButton.A))
            target.Interact(gameObject);
    }

    private Interactable FindTarget()
    {
        if (movement != null && movement.IsClimbing)
            return null;

        if (heldItem != null && heldItem.pickedUp)
            return heldItem;

        Interactable nearestItem = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Interactable item in Interactable.ActiveItems)
        {
            if (item.transform.IsChildOf(transform) || !item.InRange(transform))
                continue;
            if (item is Pickupable && holder == null)
                continue;
            if (item is Climb && (movement == null || !movement.enabled))
                continue;

            float distance = Vector3.Distance(transform.position, item.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestItem = item;
            }
        }
        return nearestItem;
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

        if (promptPanel != null)
            promptPanel.SetActive(false);
    }
}
