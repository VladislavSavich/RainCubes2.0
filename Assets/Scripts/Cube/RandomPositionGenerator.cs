using UnityEngine;

public class RandomPositionGenerator : MonoBehaviour
{
    [SerializeField] private Vector3 _maximumSpawnCoordinates = new Vector3(50, 30, 50);
    [SerializeField] private Vector3 _minimumSpawnCoordinates = new Vector3(20, 25, 20);

    public Vector3 CreatePosition()
    {
        float positionX = Random.Range(_minimumSpawnCoordinates.x, _maximumSpawnCoordinates.x);
        float positionY = Random.Range(_minimumSpawnCoordinates.y, _maximumSpawnCoordinates.y);
        float positionZ = Random.Range(_minimumSpawnCoordinates.z, _maximumSpawnCoordinates.z);

        return new Vector3(positionX, positionY, positionZ);
    }
}
