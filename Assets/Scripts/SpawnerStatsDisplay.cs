using TMPro;
using UnityEngine;

public abstract class SpawnerStatsDisplay<TSpawner> : MonoBehaviour
    where TSpawner : MonoBehaviour, ISpawnerStats
{
    [SerializeField] protected TSpawner Spawner;
    [SerializeField] protected TextMeshProUGUI TotalSpawnedText;
    [SerializeField] protected TextMeshProUGUI TotalCreatedText;
    [SerializeField] protected TextMeshProUGUI ActiveCountText;

    protected virtual void OnEnable()
    {
        if (Spawner != null)
        {
            Spawner.StatsChanged += UpdateStats;
            UpdateStats();
        }
    }

    protected virtual void OnDisable()
    {
        if (Spawner != null)
        {
            Spawner.StatsChanged -= UpdateStats;
        }
    }

    private void UpdateStats()
    {
        if (Spawner != null)
        {
            TotalSpawnedText.text = $"Spawned: {Spawner.TotalSpawned}";
            TotalCreatedText.text = $"Created: {Spawner.TotalCreated}";
            ActiveCountText.text = $"Active: {Spawner.ActiveCount}";
        }
    }
}