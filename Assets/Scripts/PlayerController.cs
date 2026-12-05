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
    private SpriteRenderer _renderer;

    bool jump = false;
    bool canJump = true;
    bool fall = false;

    [SerializeField]
    private int lifes = 3;

    void Start()
    {
        jumpAction.action.Enable();
        testLifesAction.action.Enable();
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

    }

    void FixedUpdate()
    {
        if (transform.position.x < startPoint.position.x)
        {
            rb.linearVelocityX = 10;
        }

        if (jump && canJump)
        {
            rb.gravityScale = Mathf.Abs(transform.position.x - startPoint.position.x) + 0.2f;
            rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
            canJump = false; // Only one jump per try
            jump = false;
        }

        if (fall)
        {
            rb.gravityScale = 2;
        }

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(_renderer.bounds.center.x, _renderer.bounds.min.y), -Vector2.up, 0.01f); 
        if (hit && hit.collider.CompareTag("Floor") && !canJump)
        {
            rb.linearDamping = 10;
        }
    }

    public float GetDistance()
    {
        return distance;
    }
}
