using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Renderer))]
public class Cube : MonoBehaviour
{
    [SerializeField] private GroundDetector _detector;
    [SerializeField] private ColorChanger _colorChanger;

    private Renderer _renderer;
    private int _minimumValueLifetime = 2;
    private int _maximumValueLifetime = 6;

    public Color DefaultColor { get; private set; }
    public bool IsTouched { get; private set; }

    public event Action<Cube> CubeFallenDown;

    private void Awake()
    {
        IsTouched = false;
        _renderer = GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        _detector.GroundIsTouched += ChangeState;
    }

    private void Start()
    {
        DefaultColor = Color.white;
        _renderer.material.color = DefaultColor;
    }

    private void OnDisable()
    {
        _detector.GroundIsTouched -= ChangeState;
    }

    private void ChangeState()
    {
        if (IsTouched != true)
        {
            IsTouched = true;
            _colorChanger.ChangeColor(this);
            StartCoroutine(DetermineLifetime());
        }
    }

    private IEnumerator DetermineLifetime()
    {
        var wait = new WaitForSeconds(Random.Range(_minimumValueLifetime, _maximumValueLifetime));

        yield return wait;

        IsTouched = false;
        CubeFallenDown?.Invoke(this);
    }
}