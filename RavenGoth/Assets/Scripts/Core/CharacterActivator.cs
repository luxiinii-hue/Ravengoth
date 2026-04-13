using UnityEngine;

/// <summary>
/// Placed in the Gameplay scene. On Awake, activates the character
/// matching GameProgressData.selectedCharacterId and deactivates others.
/// Must run before PlayerController.Start() so the correct character registers.
/// </summary>
public class CharacterActivator : MonoBehaviour
{
    [SerializeField] private GameProgressData progressData;
    [SerializeField] private GameObject[] characters;

    private void Awake()
    {
        if (progressData == null || characters.Length == 0) return;

        string selectedId = progressData.selectedCharacterId;
        bool found = false;

        foreach (var character in characters)
        {
            if (character == null) continue;

            var data = character.GetComponent<CharacterBase>();
            bool isSelected = (data != null && data.Data != null && data.Data.characterName == selectedId)
                           || character.name == selectedId;

            character.SetActive(isSelected);
            if (isSelected)
            {
                character.tag = "Player";
                found = true;
            }
        }

        // Fallback: if no match, activate the first one
        if (!found && characters.Length > 0 && characters[0] != null)
        {
            characters[0].SetActive(true);
            characters[0].tag = "Player";
        }
    }
}
