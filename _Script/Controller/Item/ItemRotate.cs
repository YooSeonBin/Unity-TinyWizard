using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRotate : MonoBehaviour
{
    public bool isRotating = false;
    public bool _rotateX = false;
    public bool _rotateY = false;
    public bool _rotateZ = false;
    public float _rotationSpeed = 90f; 

    public bool isFloating = false;
    public bool _useEasingForFloating = false; 
    public float _floatHeight = 1f; 
    public float _floatSpeed = 1f;
    private Vector3 _initialPosition;
    private float _floatTimer;

    private Vector3 _initialScale;
    public Vector3 _startScale;
    public Vector3 _endScale;
    private Vector3 _endAddScale = new Vector3(0.02f, 0.02f, 0.02f);

    public bool isScaling = false;
    public bool _useEasingForScaling = false;
    public float _scaleLerpSpeed = 1f;
    private float _scaleTimer;

    void Start()
    {
        _initialScale = transform.localScale;
        _initialPosition = transform.position;

        // Adjust start and end scale based on initial scale
        _startScale = _initialScale;
        _endScale = _initialScale + _endAddScale;
    }

    void Update()
    {
        if (isRotating)
        {
            Vector3 rotationVector = new Vector3(
                _rotateX ? 1 : 0,
                _rotateY ? 1 : 0,
                _rotateZ ? 1 : 0
            );
            transform.Rotate(rotationVector * _rotationSpeed * Time.deltaTime);
        }

        if (isFloating)
        {
            _floatTimer += Time.deltaTime * _floatSpeed;
            float t = Mathf.PingPong(_floatTimer, 1f);
            if (_useEasingForFloating) t = EaseInOutQuad(t);

            transform.position = _initialPosition + new Vector3(0, t * _floatHeight, 0);
        }

        if (isScaling)
        {
            _scaleTimer += Time.deltaTime * _scaleLerpSpeed;
            float t = Mathf.PingPong(_scaleTimer, 1f); // Oscillates between 0 and 1

            if (_useEasingForScaling)
            {
                t = EaseInOutQuad(t);
            }

            transform.localScale = Vector3.Lerp(_startScale, _endScale, t);
        }
    } 

    float EaseInOutQuad(float t)
    {
        return t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
    }
}
