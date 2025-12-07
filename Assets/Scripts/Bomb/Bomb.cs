using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Renderer))]
public class Bomb : MonoBehaviour
{
    [SerializeField] private Exploder _exploder;

    private float _minimumValueLifetime = 2f;
    private float _maximumValueLifetime = 6f;
    private Coroutine _lifetimeCoroutine;
    private Coroutine _fadeCoroutine;
    private Renderer _renderer;

    public Color DefaultColor { get; private set; }

    public event Action<Bomb> BombExploded;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        _lifetimeCoroutine = StartCoroutine(DetermineLifetime());
    }

    private void OnDisable()
    {
        if (_lifetimeCoroutine != null)
        {
            StopCoroutine(_lifetimeCoroutine);
            _lifetimeCoroutine = null;
        }
    }

    private IEnumerator DetermineLifetime()
    {
        float timer = 0;
        float lifetime = Random.Range(_minimumValueLifetime, _maximumValueLifetime);

        StartFade(lifetime);

        while (timer <= lifetime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        _exploder.Detonate();
        BombExploded?.Invoke(this);
    }

    private void StartFade(float time)
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }

        _fadeCoroutine = StartCoroutine(FadeAlphaCoroutine(time));
    }

    private IEnumerator FadeAlphaCoroutine(float time)
    {
        float timer = 0f;
        Color startColor = _renderer.material.color;
        float currentAlpha = 1f;
        float targetAlpha = 0f;

        while (currentAlpha > targetAlpha)
        {
            timer += Time.deltaTime;

            float fadeSpeed = 1f / time;

            currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);

            Color color = startColor;
            color.a = currentAlpha;
            _renderer.material.color = color;

            yield return null;
        }
    }
}
