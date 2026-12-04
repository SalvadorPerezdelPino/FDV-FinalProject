using TMPro;
using UnityEngine;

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

    void Start()
    {
        rb.linearVelocityX = 100;
    }

    void FixedUpdate()
    {
        distance = Vector3.Distance(gameObject.transform.position, startPoint.position);
        distanceText.text = distance.ToString("F2") + "m";
    }

    public float GetDistance()
    {
        return distance;
    }
}
