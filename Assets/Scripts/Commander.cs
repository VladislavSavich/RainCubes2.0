using UnityEngine;

public class Commander : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _cubeSpawner.CubeIsRemoved += TurnBombSpawner;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeIsRemoved -= TurnBombSpawner;
    }

    private void TurnBombSpawner(Cube cube)
    {
        _bombSpawner.CreateBomb(cube);
    }
}
