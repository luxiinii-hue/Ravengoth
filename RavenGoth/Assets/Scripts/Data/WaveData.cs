using UnityEngine;

[CreateAssetMenu(fileName = "NewWave", menuName = "Ravengoth/WaveData")]
public class WaveData : ScriptableObject
{
    public int waveNumber;
    public int pointBudget = 10;
    public float spawnInterval = 0.5f;
    public float waveDuration = 30f;
    public EnemyData[] allowedEnemies;
}
