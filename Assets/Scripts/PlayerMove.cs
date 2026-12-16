using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float playerSpeed;
    
    private Rigidbody rb;
    private Vector2 move;

    public bool IsClimbing { get; private set; }

    private Vector3 climbEnd;
    private float climbSpeed;
    private bool wasKinematic;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (IsClimbing)
        {
            if (rb.position == climbEnd)
                FinishClimb();
            else
                rb.MovePosition(Vector3.MoveTowards(rb.position, climbEnd, climbSpeed * Time.fixedDeltaTime));
            return;
        }

        Move();
    }

    public void StartClimb(Vector3 endPoint, float speed)
    {
        if (IsClimbing) return;
        climbEnd = endPoint;
        climbSpeed = Mathf.Max(0.01f, speed);
        wasKinematic = rb.isKinematic;
        if (!wasKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        IsClimbing = true;
    }

    private void FinishClimb()
    {
        rb.isKinematic = wasKinematic;
        IsClimbing = false;
    }

    private void OnDisable()
    {
        if (IsClimbing)
            FinishClimb();

        if (!rb.isKinematic)
            rb.linearVelocity = Vector3.zero;
    }

    private void Move()
    {
        move = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        float moveX = move.x * playerSpeed;
        float moveZ = move.y * playerSpeed;

        rb.linearVelocity = new Vector3(moveX, rb.linearVelocity.y, moveZ);
    }
}
