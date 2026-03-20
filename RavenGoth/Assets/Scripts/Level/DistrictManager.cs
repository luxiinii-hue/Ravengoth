using UnityEngine;

/// <summary>
/// Manages level progression through districts toward the cathedral.
/// Each gameplay session generates a level from the current district's data.
/// </summary>
public class DistrictManager : MonoBehaviour
{
    [SerializeField] private DistrictData[] districts;
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private EnemySpawner enemySpawner;

    private int _currentDistrictIndex;

    public DistrictData CurrentDistrict => districts.Length > 0 ? districts[_currentDistrictIndex] : null;
    public int CurrentDistrictIndex => _currentDistrictIndex;
    public int TotalDistricts => districts.Length;

    public void StartLevel(int districtIndex, Transform player)
    {
        _currentDistrictIndex = Mathf.Clamp(districtIndex, 0, districts.Length - 1);
        var district = districts[_currentDistrictIndex];

        Vector3 spawnPos = levelGenerator.Generate(district);
        player.position = spawnPos;

        // Configure spawner with district enemies if no waves are pre-set
        if (enemySpawner != null)
            enemySpawner.StartSpawning(player);

        Camera.main.backgroundColor = district.ambientColor;
    }

    public void AdvanceDistrict()
    {
        if (_currentDistrictIndex < districts.Length - 1)
            _currentDistrictIndex++;
    }
}
