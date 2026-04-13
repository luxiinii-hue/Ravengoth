using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Persistent progression data. Lives as a ScriptableObject in the project.
/// Tracks gold, skill points, unlocked characters, and skill tree state.
/// </summary>
[CreateAssetMenu(fileName = "GameProgress", menuName = "Ravengoth/GameProgressData")]
public class GameProgressData : ScriptableObject
{
    [Header("Currency")]
    public int gold;
    public int skillPoints;
    public int experience;

    [Header("Progress")]
    public int highestWaveCleared;

    [Header("Characters")]
    public List<string> unlockedCharacterIds = new List<string> { "Raawr", "A\u00efza" };
    public string selectedCharacterId = "Raawr";

    [Header("Skill Tree")]
    public List<string> purchasedSkillNodes = new List<string>();

    public void ResetProgress()
    {
        gold = 0;
        skillPoints = 0;
        highestWaveCleared = 0;
        unlockedCharacterIds = new List<string> { "Raawr", "A\u00efza" };
        selectedCharacterId = "Raawr";
        purchasedSkillNodes.Clear();
    }
}
