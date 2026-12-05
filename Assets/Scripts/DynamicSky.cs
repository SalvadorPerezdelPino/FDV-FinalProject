using UnityEngine;

public class DynamicSky : MonoBehaviour
{
    [SerializeField]
    private Transform _player;
    [SerializeField]
    private Camera _mainCamera;
    [SerializeField]
    private float _minHeight = 0f;
    [SerializeField]
    private float _maxHeight = 500f;

    [SerializeField]
    private Gradient skyGradient;

    void Start()
    {
        _mainCamera.clearFlags = CameraClearFlags.SolidColor;
    }

    void Update()
    {
        if (_player == null) return;

        float heightProgress = Mathf.InverseLerp(_minHeight, _maxHeight, _player.position.y);
        _mainCamera.backgroundColor = skyGradient.Evaluate(heightProgress);
    }
}