using UnityEngine;

public class Enemy : PoolableObject
{
    [SerializeField]
    private PlayerController _player;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _player.LoseLife();
            ReturnToPool();
        }
    }
}
