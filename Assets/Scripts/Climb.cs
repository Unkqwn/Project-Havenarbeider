using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Climb : Interactable
{
    [SerializeField] private Transform endPoint;
    [SerializeField] private float climbSpeed = 2f;

    private BoxCollider rope;

    private void Awake()
    {
        rope = GetComponent<BoxCollider>();
    }

    public override bool InRange(Transform player)
    {
        return endPoint != null &&
            Vector3.Distance(player.position, rope.ClosestPoint(player.position)) <= activationRange;
    }

    public override string GetInteractionPrompt()
    {
        return $"Climb {gameObject.name.Trim()} (A)";
    }

    public override void Interact(GameObject player)
    {
        PlayerMove movement = player.GetComponent<PlayerMove>();
        if (movement == null || !movement.isActiveAndEnabled || movement.IsClimbing || !InRange(player.transform))
            return;

        StartCoroutine(ClimbToTop(movement));
        base.Interact(player);
    }

    private IEnumerator ClimbToTop(PlayerMove movement)
    {
        Vector3 landing = endPoint.position;
        Vector3 aboveStart = movement.transform.position;
        aboveStart.y = Mathf.Max(aboveStart.y, landing.y);

        movement.StartClimb(aboveStart, climbSpeed);
        while (movement != null && movement.IsClimbing)
            yield return null;

        if (movement != null && movement.isActiveAndEnabled)
            movement.StartClimb(landing, climbSpeed);
    }
}
