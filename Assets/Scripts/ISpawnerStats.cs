public interface ISpawnerStats
{
    int TotalSpawned { get; }
    int TotalCreated { get; }
    int ActiveCount { get; }

    event System.Action StatsChanged; 
}
