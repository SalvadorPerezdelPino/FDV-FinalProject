using UnityEngine;

public class BounceTable : PoolableObject
{
    [SerializeField]
    private PlayerController _player;
    [SerializeField]
    private Rigidbody2D _rb;
    [SerializeField]
    private float _bounceForce = 2f;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _player.Bounce(_bounceForce);
            gameObject.GetComponent<ScreenMover>().enabled = false;
            _rb.linearVelocityX = 0;
        }
    }
}
