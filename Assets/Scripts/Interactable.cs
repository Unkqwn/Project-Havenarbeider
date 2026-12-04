using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionPrompt = "Interact (A)";

    [SerializeField, Min(0f)] public float activationRange = 2f;

    private static readonly List<Interactable> activeItems = new List<Interactable>();
    public static IReadOnlyList<Interactable> ActiveItems => activeItems;

    protected virtual void OnEnable()
    {
       
        if (GetType() == typeof(Interactable) && GetComponents<Interactable>().Length > 1)
            return;

        activeItems.Add(this);
    }

    protected virtual void OnDisable()
    {
        activeItems.Remove(this);
    }

    public virtual bool InRange(Transform player)
    {
        return Vector3.Distance(player.position, transform.position) <= activationRange;
    }

    public UnityEvent onInteract;
    public virtual string InteractionPrompt => interactionPrompt;
    public virtual void Interact(GameObject obj)
    {
        onInteract?.Invoke();        
    }
    void OnEventTriggered()
    {
       //
        Debug.Log("EventTriggered");
    }

    void Start()
    {
        if (onInteract == null)
        {
            onInteract = new UnityEvent();
        }
        onInteract.AddListener(OnEventTriggered);

     
    }
    public virtual string GetInteractionPrompt()
    {
        return $"Interact with {gameObject.name}";
    }

    void Update()
    {
        
    }
}
