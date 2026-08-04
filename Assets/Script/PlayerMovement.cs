using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    Rigidbody2D rb;
    [HideInInspector]
    public Vector2 MoveDir {get; set;}
    [HideInInspector]
    public float LastHorizontalInput {get; set;}
    [HideInInspector]
    public float LastVerticalInput {get; set;}

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        InputManagement();
    }

    void FixedUpdate()
    {
        Move();
    }

    void InputManagement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        MoveDir = new Vector2(moveX, moveY).normalized;

        if (MoveDir.x != 0)
        {
            LastHorizontalInput = MoveDir.x;
        }
        if (MoveDir.y != 0)
        {
        LastVerticalInput = MoveDir.y;
        }
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(MoveDir.x * moveSpeed, MoveDir.y * moveSpeed);
    }
}
