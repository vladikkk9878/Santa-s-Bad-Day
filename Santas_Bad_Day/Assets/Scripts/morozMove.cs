using UnityEngine;
using UnityEngine.InputSystem;

public class SantaMovement : MonoBehaviour
{
    [SerializeField] public float moveSpeed = 10f;
    [SerializeField] public float jumpForce = 8f;
    [SerializeField] public Transform groundCheck;
    [SerializeField] public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float move = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1 : 0)
                   - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1 : 0);

        if (move != 0) spriteRenderer.flipX = move < 0;

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}