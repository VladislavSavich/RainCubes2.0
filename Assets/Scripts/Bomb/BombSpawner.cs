using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombSpawner : Spawner<Bomb>
{
    protected override void ActionOnGet(Bomb bomb)
    {
        bomb.gameObject.SetActive(true);
        bomb.BombExploded += ReleaseObject;
    }

    protected override void ReleaseObject(Bomb bomb)
    {
        bomb.BombExploded -= ReleaseObject;
        Pool.Release(bomb);
    }

    public void CreateBomb(Cube cube)
    {
        if (Pool.CountActive < PoolMaxSize)
        {
            Bomb bomb = Pool.Get();

            if (bomb != null)
            {
                bomb.transform.position = cube.transform.position;
            }
        }
    }
}
