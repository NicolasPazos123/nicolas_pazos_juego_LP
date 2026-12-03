using UnityEngine;

// Movimiento, salto y animacion del personaje (Sesiones 2 y 3).
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 12f;

    public Sprite idleSprite;
    public Sprite walk1Sprite;
    public Sprite walk2Sprite;
    public Sprite jumpSprite;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer sr;
    private float moveInput;
    private bool isGrounded;
    private float animTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Lee el teclado: -1 (izquierda), 0 (quieto), 1 (derecha)
        moveInput = InputHelper.Horizontal();

        // Voltea el sprite segun la direccion
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        isGrounded = CheckGround();

        // Solo salta si presiona Jump Y esta en el suelo
        if (InputHelper.JumpPressed() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        Animate();
    }

    void FixedUpdate()
    {
        // El movimiento fisico va en FixedUpdate
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    // GroundCheck: una cajita bajo los pies que revisa si toca algo solido
    bool CheckGround()
    {
        Bounds b = col.bounds;
        Vector2 feet = new Vector2(b.center.x, b.min.y - 0.05f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(feet, new Vector2(b.size.x * 0.9f, 0.1f), 0f);
        foreach (var h in hits)
        {
            if (h.gameObject != gameObject && !h.isTrigger)
                return true;
        }
        return false;
    }

    void Animate()
    {
        if (!isGrounded)
        {
            sr.sprite = jumpSprite;
        }
        else if (Mathf.Abs(moveInput) > 0)
        {
            animTimer += Time.deltaTime;
            sr.sprite = (Mathf.FloorToInt(animTimer / 0.15f) % 2 == 0) ? walk1Sprite : walk2Sprite;
        }
        else
        {
            animTimer = 0f;
            sr.sprite = idleSprite;
        }
    }
}
