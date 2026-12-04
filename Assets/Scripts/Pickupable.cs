using UnityEngine;
using UnityEngine.Events;

public class Pickupable : Interactable
{
    public bool pickedUp;
    public UnityEvent onPickedUp = new UnityEvent();
    public UnityEvent onDropped = new UnityEvent();

    private Rigidbody body;
    private bool wasKinematic;

    [SerializeField] private string dropPrompt = "Drop (A)";

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }
    public override bool InRange(Transform player)
    {
        return !pickedUp && body != null && base.InRange(player);
    }

    public override string GetInteractionPrompt()
    {
        if (pickedUp)
        {
            return $"Drop {gameObject.name}";
        }
        if (body != null)
        {
            return $"Pick up {gameObject.name}";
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

        pickedUp = false;
        onDropped.Invoke();
    }
}

