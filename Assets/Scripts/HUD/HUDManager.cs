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
    private float _playerX;
    private float _startX;

    private bool _showDistance = false;

    [Header("Player hearts")]
    [SerializeField] 
    private Animator[] _heartAnimators;

    [Header("Landing info UI")]
    [SerializeField]
    private GameObject _landInfoHUD;
    [SerializeField]
    private TMP_Text _finalDistance;
    [SerializeField]
    private TMP_Text _finalCoins;

    int _lastDistance = 0;
    int _currentDistance = 0;
    int _lastCoins = 0;
    int _currentCoins = 0;

    private void Start()
    {
        HideMovementArrows();
        HideDistanceText();
        _startX = _startPoint.position.x;
        _player.OnJump.AddListener(ShowDistanceText);
        _player.OnJumpMissed.AddListener(ShowDistanceText);
        //_player.OnBounce.AddListener(HideMovementArrows);
        _player.OnFalling.AddListener(ShowMovementArrows);
        _player.OnLifeLose.AddListener(UpdateLifeLose);
        _player.OnTouchFloor.AddListener(ShowLandInfo);
        _player.OnTouchFloor.AddListener(HideHUD);
    }

    private void Update()
    {
        if (_showDistance)
        {
            _playerX = _playerPosition.position.x;
            _currentDistance = Mathf.FloorToInt(_playerX - _startX);

            if (_currentDistance != _lastDistance)
            {
                _lastDistance = _currentDistance;
                _distanceText.SetText("{0:0}m", _currentDistance);
            }
        } 

        _currentCoins = _player.GetCoins();
        if (_currentCoins != _lastCoins)
        {
            _lastCoins = _currentCoins;
            _coinAmount.SetText("{0}", _currentCoins);
        }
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

    private void ShowLandInfo()
    {
        _finalCoins.SetText("{0}", _currentCoins);
        _finalDistance.SetText("{0:0}m", _currentDistance);
        _landInfoHUD.SetActive(true);
    }

    private void HideHUD()
    {
        gameObject.SetActive(false);
    }
}
