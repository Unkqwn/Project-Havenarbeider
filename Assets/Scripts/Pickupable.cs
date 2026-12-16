using UnityEngine;
using UnityEngine.Events;

public class Pickupable : Interactable
{
    public bool pickedUp;
    public UnityEvent onPickedUp = new UnityEvent();
    public UnityEvent onDropped = new UnityEvent();

    private Rigidbody body;
    private Collider boxCollider;
    private bool wasKinematic;

    [SerializeField] private string dropPrompt = "Drop (A)";

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        boxCollider = GetComponent<Collider>();
    }
    public override bool InRange(Transform player)
    {
        bool boxIsAbovePlayer = transform.position.y > player.position.y;

        return !pickedUp && body != null && !boxIsAbovePlayer && base.InRange(player);
    }

    public override string GetInteractionPrompt()
    {
        if (pickedUp)
        {
            return dropPrompt;
        }
        if (body != null)
        {
            return "Pick up box (A)";
        }
        return "";
    }
    public override void Interact(GameObject player)
    {
        if (pickedUp)
        {
            Dropped();
        }
        else
        {
            PlayerInteraction interaction = player.GetComponent<PlayerInteraction>();

            if (interaction != null)
                interaction.Hold(this);
        }

        base.Interact(player);
    }

  

    public void Pickup(Transform holder)
    {
        if (pickedUp || holder == null || body == null) return;

        wasKinematic = body.isKinematic;
        body.isKinematic = true;
        boxCollider.enabled = false;

        transform.SetParent(holder);
        transform.localPosition = Vector3.zero;

        pickedUp = true;
        onPickedUp.Invoke();
    }

    public void Dropped()
    {
        if (!pickedUp)
            return;

        transform.SetParent(null);
        if (body != null)
            body.isKinematic = wasKinematic;
        boxCollider.enabled = true;

        pickedUp = false;
        onDropped.Invoke();
    }
}

