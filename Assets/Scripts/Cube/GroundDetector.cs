using System;
using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    public event Action GroundIsTouched;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Land>(out _))
        {
            GroundIsTouched?.Invoke();
        }
    }
}
