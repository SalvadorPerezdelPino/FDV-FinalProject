using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Movement arrows")]
    [SerializeField]
    private GameObject _leftArrow;
    [SerializeField]
    private GameObject _rightArrow;

    [Header("Coin count")]
    [SerializeField]
    private TMP_Text _coinAmount;

    [Header("Player reference")]
    [SerializeField]
    private PlayerController _player;
    [SerializeField]
    private Transform _playerPosition;

    [Header("Distance measuring")]
    [SerializeField]
    private TMP_Text _distanceText;
    [SerializeField]
    private Transform _startPoint;
    private float _distance = 0.0f;
    private float _playerX;
    private float _startX;

    private bool _showDistance = false;

    [Header("Player hearts")]
    [SerializeField] 
    private Animator[] _heartAnimators;


    private void Start()
    {
        HideMovementArrows();
        HideDistanceText();
        _startX = _startPoint.position.x;
        _player.OnJump.AddListener(ShowDistanceText);
        _player.OnJumpMissed.AddListener(ShowDistanceText);
        //_player.OnBounce.AddListener(HideMovementArrows);
        _player.OnFalling.AddListener(ShowMovementArrows);
        _player.OnTouchFloor.AddListener(HideMovementArrows);
        _player.OnLifeLose.AddListener(UpdateLifeLose);
    }

    private void Update()
    {
        if (_showDistance)
        {
            _playerX = _playerPosition.position.x;
            _distance = _playerX - _startX;
            _distanceText.text = _distance.ToString("F0") + "m";
        } 
        else
        {
            _distanceText.text = "";
        }
        _coinAmount.text = _player.GetCoins().ToString();
    }

    private void ShowMovementArrows()
    {
        _leftArrow.SetActive(true);
        _rightArrow.SetActive(true);
    }

    private void HideMovementArrows()
    {
        _leftArrow.SetActive(false);
        _rightArrow.SetActive(false);
    }

    private void ShowDistanceText()
    {
        _showDistance = true;
    }

    private void HideDistanceText()
    {
        _showDistance = false;
    }

    private void UpdateLifeLose()
    {
        int heartIndex = _player.GetLives();
        _heartAnimators[heartIndex].SetTrigger("LoseLife");
    }
}
