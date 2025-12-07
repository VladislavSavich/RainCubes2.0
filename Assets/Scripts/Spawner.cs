using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] protected T Prefab;
    [SerializeField] protected int PoolCapacity = 8;
    [SerializeField] protected int PoolMaxSize = 8;
    [SerializeField] protected float RepeatRate = 1f;

    protected ObjectPool<T> Pool;

    public int TotalSpawnedCount { get; private set; } = 0;
    public int TotalCreatedCount => Pool.CountAll;
    public int ActiveObjectsCount => Pool.CountActive;

    public event Action StatsUpdate;

    protected virtual void Awake()
    {
        Pool = new ObjectPool<T>(
        createFunc: () => Instantiate(Prefab),
        actionOnGet: (obj) => 
        {
            ActionOnGet(obj);
            TotalSpawnedCount++;
            StatsUpdate?.Invoke();
        },
        actionOnRelease: (obj) => obj.gameObject.SetActive(false),
        actionOnDestroy: (obj) => Destroy(obj),
        collectionCheck: true,
        defaultCapacity: PoolCapacity,
        maxSize: PoolMaxSize);
    }

    protected virtual void ActionOnGet(T obj)
    {
        obj.gameObject.SetActive(true);
    }

    protected virtual void ReleaseObject(T obj)
    {
        Pool.Release(obj);
    }

    protected virtual IEnumerator SpawnObjects()
    {
        var wait = new WaitForSeconds(RepeatRate);

        while (enabled)
        {
            yield return wait;

            if (Pool.CountActive < PoolMaxSize)
            {
                Pool.Get();
            }
        }
    }
}
