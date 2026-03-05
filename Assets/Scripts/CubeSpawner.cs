using UnityEngine;

public class CubeSpawner : Spawner<Cube>
{
    public event System.Action<Cube> CubeSpawned;

    protected override Cube CreateObject()
    {
        Cube cube = Instantiate(Prefab);
        cube.TimeWasted += OnCubeTimeWasted;
        IncrementCreatedCount();

        return cube;
    }

    protected override void OnGetObject(Cube obj)
    {
        base.OnGetObject(obj);
        CubeSpawned?.Invoke(obj);
    }

    private void OnCubeTimeWasted(Cube cube)
    {
        Release(cube);
    }

    protected override void OnDestroyObject(Cube cube)
    {
        cube.TimeWasted -= OnCubeTimeWasted;
        base.OnDestroyObject(cube);
    }
}