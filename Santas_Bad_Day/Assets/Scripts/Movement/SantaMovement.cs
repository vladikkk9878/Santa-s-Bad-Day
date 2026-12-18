using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class SantaMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 10f;
    public float screenPadding = 0.5f;

    private Rigidbody2D rb;
    private Animator anim;

    private int moveInput;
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

        moveInput = 0;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1;

        if (anim.runtimeAnimatorController != null)
        {
            anim.SetInteger("MoveX", moveInput);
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
}