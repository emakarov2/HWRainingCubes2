using UnityEngine;
using System.Collections.Generic;

public class BombSpawner : Spawner<Bomb>
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    private List<Cube> _trackedCubes = new List<Cube>();

    protected override void OnEnable()
    {
        base.OnEnable();

        if (_cubeSpawner != null)
        {
            _cubeSpawner.CubeSpawned += OnCubeSpawned;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (_cubeSpawner != null)
        {
            _cubeSpawner.CubeSpawned -= OnCubeSpawned;
        }

        foreach (var cube in _trackedCubes)
        {
            if (cube != null)
                cube.TimeWasted -= OnCubeTimeWasted;
        }
        _trackedCubes.Clear();
    }

    private void OnCubeSpawned(Cube cube)
    {
        if (_trackedCubes.Contains(cube) == false)
        {
            cube.TimeWasted += OnCubeTimeWasted;
            _trackedCubes.Add(cube);
        }

    }

    private void OnCubeTimeWasted(Cube cube)
    {
        cube.TimeWasted -= OnCubeTimeWasted;
        _trackedCubes.Remove(cube);

        SpawnAt(cube.transform.position);
    }

    protected override Bomb CreateObject()
    {
        Bomb bomb = Instantiate(Prefab);
        bomb.Exploded += OnBombExploded;
        IncrementCreatedCount();
        return bomb;
    }

    private void OnBombExploded(Bomb bomb)
    {
        Release(bomb);
    }

    protected override void OnDestroyObject(Bomb bomb)
    {
        bomb.Exploded -= OnBombExploded;
        base.OnDestroyObject(bomb);
    }
}