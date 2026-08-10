using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 14f;
    public WeaponSystem weapon;

    Rigidbody2D rb;
    bool isGrounded = false;
    public Transform groundCheck;
    public LayerMask groundLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (weapon == null) Debug.LogWarning("WeaponSystem not assigned on PlayerController");
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(h * moveSpeed, rb.velocity.y);

        if (h != 0)
            transform.localScale = new Vector3(Mathf.Sign(h) * Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.12f, groundLayer);
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (Input.GetButtonDown("Fire1") && weapon != null)
        {
            weapon.Fire(transform.localScale.x < 0);
        }
    }
}
