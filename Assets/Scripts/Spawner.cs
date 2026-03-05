using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour, ISpawnerStats where T : MonoBehaviour, IResettable
{
    [Header("Настройки префаба")]
    [SerializeField] protected T Prefab;

    [Header("Настройки пула")]
    [SerializeField] protected int PoolCapacity = 5;
    [SerializeField] protected int PoolMaxSize = 20;

    [Header("Настройки спавна")]
    [SerializeField] protected float SpawnRadius = 25f;
    [SerializeField] protected float SpawnCooldown = 0.5f;
    [SerializeField] protected bool AutoSpawnEnabled = true;

    protected ObjectPool<T> Pool;
    protected Coroutine SpawnCoroutine;

    public int TotalSpawned { get; private set; }
    public int TotalCreated { get; private set; }
    public int ActiveCount => Pool?.CountActive ?? 0;

    protected virtual void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: CreateObject,
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject,
            collectionCheck: true,
            defaultCapacity: PoolCapacity,
            maxSize: PoolMaxSize
        );
    }

    protected virtual void OnEnable()
    {
        if (AutoSpawnEnabled)
            SpawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    protected virtual void OnDisable()
    {
        if (SpawnCoroutine != null)
        {
            StopCoroutine(SpawnCoroutine);
            SpawnCoroutine = null;
        }
        Pool?.Clear();
    }

    private IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(SpawnCooldown);
        while (enabled)
        {
            yield return wait;
            Spawn();
        }
    }

    protected virtual void Spawn()
    {
        T obj = Pool.Get();
        SetPosition(obj, CalculateSpawnPosition());
        TotalSpawned++;
    }

    public void SpawnAt(Vector3 position)
    {
        T obj = Pool.Get();
        SetPosition(obj, position);
        TotalSpawned++;
    }

    protected virtual void SetPosition(T obj, Vector3 position)
    {
        obj.transform.position = position;
    }

    protected abstract T CreateObject();

    protected virtual void OnGetObject(T obj)
    {
        obj.Reset();
        obj.gameObject.SetActive(true);
    }

    protected virtual void OnReleaseObject(T obj)
    {
        obj.gameObject.SetActive(false);
    }

    protected virtual void OnDestroyObject(T obj)
    {
        Destroy(obj.gameObject);
    }

    protected Vector3 CalculateSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * SpawnRadius;
        return transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
    }

    public void Release(T obj)
    {
        Pool.Release(obj);
    }
    protected void IncrementCreatedCount()
    {
        TotalCreated++;
    }
}