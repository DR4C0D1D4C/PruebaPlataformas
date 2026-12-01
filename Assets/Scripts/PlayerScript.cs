using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerScript : MonoBehaviour
{
    [Header("Elementos de escena")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private GameObject winTextGameObject;
    [SerializeField] private GameObject keyGameObject;

    [Header("Movimiento")]
    [SerializeField] float movementForce = 5.0f;
    [SerializeField] float jumpForce = 6.0f;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private SpriteRenderer sr;

    private Vector2 movementInput;
    bool isGrounded;
    bool hasKey;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        sr = GetComponent<SpriteRenderer>();

        Physics2D.queriesStartInColliders = false;

        isGrounded = false;
        hasKey = false;
        winTextGameObject.SetActive(false);
        keyGameObject.SetActive(true);
    }

    void Update()
    {
        movementInput = playerInput.actions["Move"].ReadValue<Vector2>();

        if (movementInput.x != 0f)
        {
            if (movementInput.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

    }

    void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);

        if (hit.collider != null && hit.distance < 0.48f && rb.linearVelocityY < 0.01f)
        {
            isGrounded = true;
        }

        rb.AddForce(Vector2.right * movementInput.x * movementForce);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Key")
        {
            hasKey = true;
            keyGameObject.SetActive(false);
        }

        if (collision.gameObject.tag == "Door" && hasKey)
        {
            winText.text = "YOU WIN!";
            winTextGameObject.SetActive(true);
            Destroy(gameObject);
        }

        if (collision.gameObject.tag == "Water")
        {
            transform.position = spawnPoint.position;
            hasKey = false;
            keyGameObject.SetActive(true);
        }

        if (collision.gameObject.tag == "Enemy")
        {
            transform.position = spawnPoint.position;
            hasKey = false;
            keyGameObject.SetActive(true);
        }
    }
}
