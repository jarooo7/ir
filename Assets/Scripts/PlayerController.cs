using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float jumpForce;
    public float liftingForce;

    public bool jumped;
    public bool doubleJumped;

    public LayerMask whatIsGround;

    Rigidbody2D rb;
    float timestamp;
    BoxCollider2D boxCollider2D;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsGround() && Time.time >= timestamp)
        {
            jumped = false;
            doubleJumped = false;

            timestamp = Time.time + 1;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!jumped)
            {
                rb.linearVelocity = new Vector2(0, jumpForce);
                jumped = true;
            }
            else if (!doubleJumped)
            {
                rb.linearVelocity = new Vector2(0, jumpForce);
                doubleJumped = true;
            }
        }

        if (Input.GetMouseButton(0) && rb.linearVelocityY <= 0)
        {
            rb.AddForce(new Vector2(0f, liftingForce * Time.deltaTime));
        }


    }

    bool IsGround()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size,
        0f, Vector2.down, 0.1f, whatIsGround);
        return hit.collider != null;
    }
}
