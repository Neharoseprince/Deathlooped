using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;       // Horizontal speed
    public float jumpForce = 7f;   // Jump force
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Move left/right
        float move = Input.GetAxis("Horizontal"); // A/D or Left/Right Arrow
        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        // Jump
        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
        }
    }
}
