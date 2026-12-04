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
    private InputActionReference jumpAction;

    bool jump = false;
    bool canJump = true;

    void Start()
    {
        jumpAction.action.Enable();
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
    }

    public float GetDistance()
    {
        return distance;
    }
}
