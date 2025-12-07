using System;
using UnityEngine;

public class CubeSpawner : Spawner<Cube>
{
    [SerializeField] private RandomPositionGenerator _generator;

    public event Action<Cube> CubeIsRemoved;

    protected override void ActionOnGet(Cube cube)
    {
        cube.transform.position = _generator.CreatePosition();
        cube.gameObject.SetActive(true);
        cube.CubeFallenDown += ReleaseObject;
    }
    private void Start()
    {
        StartCoroutine(SpawnObjects());
    }

    protected override void ReleaseObject(Cube cube)
    {
        cube.CubeFallenDown -= ReleaseObject;
        ResetCubeCondition(cube);
        CubeIsRemoved?.Invoke(cube);
        Pool.Release(cube);
    }

    private void ResetCubeCondition(Cube cube)
    {
        if (cube.TryGetComponent<Renderer>(out Renderer renderer))
            renderer.material.color = cube.DefaultColor;

        if (cube.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
        {
            rigidbody.velocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
            rigidbody.transform.rotation = Quaternion.identity;
        }
    }
}
