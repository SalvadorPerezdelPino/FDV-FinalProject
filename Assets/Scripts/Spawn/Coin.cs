using UnityEngine;

public class Coin : PoolableObject
{
    [SerializeField]
    private PlayerController _player;

    [SerializeField]
    private int _coinValue;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _player.AddCoin(_coinValue);
            ReturnToPool();
        }
    }
}
