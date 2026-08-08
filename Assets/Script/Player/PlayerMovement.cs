using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    Rigidbody2D rb;
    public PlayerStat playerStat;

    [HideInInspector]
    public Vector2 MoveDir {get; set;}
    [HideInInspector]
    public float LastHorizontalInput {get; set;}
    [HideInInspector]
    public float LastVerticalInput {get; set;}
    [HideInInspector]
    public Vector2 LastMovedVector {get; set;}

    void Start()
    {
        playerStat = GetComponent<PlayerStat>();
        rb = GetComponent<Rigidbody2D>();
        LastMovedVector = new Vector2(1f, 0f);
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
        if (GameManager.Instance.isGameOver) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        MoveDir = new Vector2(moveX, moveY).normalized;

        if (MoveDir.x != 0)
        {
            LastHorizontalInput = MoveDir.x;
            LastMovedVector = new Vector2(LastHorizontalInput, 0f);
        }
        if (MoveDir.y != 0)
        {
            LastVerticalInput = MoveDir.y;
            LastMovedVector = new Vector2(0f, LastVerticalInput);
        }
        if (MoveDir.x !=0 && MoveDir.y != 0)
        {
            LastMovedVector = new Vector2(LastHorizontalInput, LastVerticalInput);
        }


    }

    void Move()
    {
        if (GameManager.Instance.isGameOver) return;
        rb.linearVelocity = new Vector2(MoveDir.x * playerStat.CurrentMoveSpeed, MoveDir.y * playerStat.CurrentMoveSpeed);
    }
}
