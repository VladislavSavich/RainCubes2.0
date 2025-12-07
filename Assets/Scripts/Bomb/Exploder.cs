using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 15f;
    [SerializeField] private float _explosionForce = 500f;

    private float _upwardsModifier = 1f;
    private float _minimumDistance = 0.01f;
    private int _maximumTargets = 20;
    private int _targetCount;
    private Collider[] _targets;

    private void Awake()
    {
        _targets = new Collider[_maximumTargets];
    }

    public void Detonate()
    {
        _targetCount = Physics.OverlapSphereNonAlloc(transform.position, _explosionRadius, _targets);

        for (int i = 0; i < _targetCount; i++)
        {
            Collider collider = _targets[i];

            if (collider.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
            {
                float distance = (rigidbody.transform.position - transform.position).sqrMagnitude;

                if (distance < _minimumDistance)
                    distance = _minimumDistance;

                float explosionForce = _explosionForce / distance;
                rigidbody.AddExplosionForce(explosionForce, transform.position, _explosionRadius, _upwardsModifier, ForceMode.Impulse);
            }
        }
    }
}
