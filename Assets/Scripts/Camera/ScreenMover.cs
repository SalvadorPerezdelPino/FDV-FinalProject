using UnityEngine;

public class ScreenMover : MonoBehaviour
{
    [SerializeField] 
    private float _riseSpeed = 4f;
    [SerializeField] 
    private float _oscillationAmplitude = 0f;
    [SerializeField] 
    private float _oscillationFrequency = 2f;

    private float _cameraSpeedX;
    private float _time;

    public void Launch(float cameraSpeedX)
    {
        _cameraSpeedX = cameraSpeedX;
        _time = 0f;
    }

    private void Update()
    {
        _time += Time.deltaTime;
        Move();
    }

    private void Move()
    {
        float oscillation = _oscillationAmplitude * _oscillationFrequency * Mathf.Cos(_time * _oscillationFrequency);
        
        Vector2 delta = new Vector2(_cameraSpeedX + oscillation, _riseSpeed) * Time.deltaTime;
        transform.Translate(delta, Space.World);
    }
}