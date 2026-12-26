using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Transform startPoint;
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private float distance = 0.0f;
    [SerializeField]
    private TMP_Text distanceText;
    [SerializeField]
    private TMP_Text lifesText;
    [SerializeField]
    private InputActionReference jumpAction;
    [SerializeField]
    private InputActionReference testLifesAction;
    [SerializeField]
    private InputActionReference boostAction;
    [SerializeField]
    private SpriteRenderer _renderer;
    [SerializeField]
    private Animator _animator;
    [SerializeField] 
    private float maxFallSpeed = -2f;

    bool jump = false;
    bool canJump = true;
    bool fall = false;

    bool boost = false;

    [SerializeField]
    private int lifes = 3;

    private float maxSpeed = 50f;

    void Start()
    {
        jumpAction.action.Enable();
        testLifesAction.action.Enable();
        boostAction.action.Enable();
    }

    void Update()
    {
        distance = Vector3.Distance(gameObject.transform.position, startPoint.position);
        distanceText.text = distance.ToString("F2") + "m";

        if (jumpAction.action.WasPressedThisFrame() && canJump)
        {
            jump = true;
        }

        if (transform.position.x > startPoint.position.x)
        {
            canJump = false;
        }

        if (testLifesAction.action.WasPressedThisFrame())
        {
            lifes--;
            lifesText.text = "Lifes: " + lifes.ToString();

            if (lifes == 0)
            {
                fall = true;
            }
        }

        if (boostAction.action.WasPressedThisFrame())
        {
            boost = true;
        } 
        else if (boostAction.action.WasCompletedThisFrame())
        {
            boost = false;
        }

    }

    void FixedUpdate()
    {
        if (transform.position.x < startPoint.position.x && boost)
        {
            if (rb.linearVelocityX < maxSpeed)
            {
                rb.AddForce(Vector2.right * 1f, ForceMode2D.Impulse);
            }
        }

        if (jump && canJump)
        {
            float timeToEdge = Mathf.Abs(startPoint.position.x - transform.position.x) / Mathf.Max(rb.linearVelocityX, 1f);
            rb.gravityScale = Mathf.Clamp((timeToEdge * 5f) + 0.4f, 0.4f, 3f);

            rb.gravityScale = Mathf.Abs(transform.position.x - startPoint.position.x) + 0.2f;

            float jumpForce = Mathf.Lerp(12f, 5f, Mathf.Clamp01(timeToEdge * 2f));
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            canJump = false; // Only one jump per try
            jump = false;
            _animator.SetTrigger("isJumping");
        }

        if (fall)
        {
            rb.gravityScale = 2f;
        } 
        else if (!canJump && rb.linearVelocityY < 0f)
        {
            if (rb.linearVelocityY < maxFallSpeed)
            {
                rb.linearVelocityY = maxFallSpeed;
            }
        }

        if (!canJump && rb.linearVelocityY < -0.1f)
        {
            _animator.SetBool("isFalling", true);
        }
        else
        {
            _animator.SetBool("isFalling", false);
        }

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(_renderer.bounds.center.x, _renderer.bounds.min.y), -Vector2.up, 0.01f); 
        if (hit && hit.collider.CompareTag("Floor") && !canJump)
        {
            rb.linearDamping = 10;
            _animator.SetBool("isFalling", false);
        }
        _animator.SetFloat("Speed", rb.linearVelocityX);
    }

    public float GetDistance()
    {
        return distance;
    }

    public bool IsFalling()
    {
        return rb.linearVelocityY < 0f;
    }

    public float GetCurrentY()
    {
        return transform.position.y;
    }

    public float GetCurrentX()
    {
        return transform.position.x;
    }
}
