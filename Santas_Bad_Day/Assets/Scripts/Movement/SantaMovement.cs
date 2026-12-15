using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class SantaMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 10f;
    public float jumpForce = 12f;
    public float screenPadding = 0.5f;

    private Rigidbody2D rb;
    private Animator anim;

    private int moveInput;
    private bool isGrounded;
    private float minX, maxX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.freezeRotation = true;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
    }

    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            minX = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + screenPadding;
            maxX = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - screenPadding;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        // 1. Ввод влево/вправо
        moveInput = 0;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1;

        if (anim.runtimeAnimatorController != null)
        {
            anim.SetInteger("MoveX", moveInput);
        }

        // 2. Прыжок только на земле И когда персонаж не летит вверх/вниз
        if (kb.spaceKey.wasPressedThisFrame && isGrounded && Mathf.Abs(rb.linearVelocity.y) < 0.05f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (Camera.main != null)
        {
            float clampedX = Mathf.Clamp(rb.position.x, minX, maxX);
            rb.position = new Vector2(clampedX, rb.position.y);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Проверяем, что объект имеет тег/слой Ground И находится строго под ногами (normal.y > 0.5)
        if (IsGround(collision.gameObject))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            isGrounded = false;
        }
    }

    private bool IsGround(GameObject obj)
    {
        return obj.CompareTag("Ground") || obj.layer == LayerMask.NameToLayer("Ground");
    }
}