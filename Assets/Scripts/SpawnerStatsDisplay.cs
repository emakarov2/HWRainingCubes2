using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class SpawnerStatsDisplay<TSpawner> : MonoBehaviour
    where TSpawner : MonoBehaviour, ISpawnerStats
{
    [SerializeField] protected TSpawner Spawner;
    [SerializeField] protected TextMeshProUGUI TotalSpawnedText;
    [SerializeField] protected TextMeshProUGUI TotalCreatedText;
    [SerializeField] protected TextMeshProUGUI ActiveCountText;

    protected virtual void Update()
    {
        if (Spawner != null)
        {
            TotalSpawnedText.text = $"Spawned: {Spawner.TotalSpawned}";
            TotalCreatedText.text = $"Created: {Spawner.TotalCreated}";
            ActiveCountText.text = $"Active: {Spawner.ActiveCount}";
        }
    }
}