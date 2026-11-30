using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float playerSpeed;
    
    private Rigidbody rb;
    private Vector2 move;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        move = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        float moveX = move.x;
        float moveZ = move.y;

        Debug.Log(moveX);

        rb.linearVelocity = new Vector3(moveX, 0, moveZ) * (Time.deltaTime + playerSpeed);
    }
}
