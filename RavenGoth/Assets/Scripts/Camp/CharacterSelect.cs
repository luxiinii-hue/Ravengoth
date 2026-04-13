using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Character selection panel. Dynamically creates character buttons
/// from the allCharacters array — no prefab needed.
/// Attach to the CharacterSelectPanel GameObject.
/// </summary>
public class CharacterSelect : MonoBehaviour
{
    [SerializeField] private GameProgressData progressData;
    [SerializeField] private CharacterData[] allCharacters;

    private void OnEnable()
    {
        BuildUI();
    }

    private void BuildUI()
    {
        // Clear existing children
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        // Title
        CreateLabel("Select Character", 28, new Vector2(0, 120));

        // Character buttons
        float yOffset = 50f;
        foreach (var charData in allCharacters)
        {
            bool unlocked = progressData.unlockedCharacterIds.Contains(charData.characterName);
            bool isSelected = progressData.selectedCharacterId == charData.characterName;

            string label = unlocked ? charData.characterName : "???";
            if (isSelected && unlocked) label = "> " + label + " <";

            var btn = CreateButton(label, new Vector2(0, yOffset), new Vector2(250, 40));

            if (unlocked)
            {
                var data = charData;
                btn.onClick.AddListener(() =>
                {
                    progressData.selectedCharacterId = data.characterName;
                    BuildUI(); // Refresh to show selection
                });
            }
            else
            {
                btn.interactable = false;
                var colors = btn.colors;
                colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
                btn.colors = colors;
            }

            yOffset -= 50f;
        }

        // Enter Battle button
        var enterBtn = CreateButton("Enter Battle", new Vector2(0, yOffset - 20f), new Vector2(200, 45));
        var enterColors = enterBtn.colors;
        enterColors.normalColor = new Color(0.6f, 0.2f, 0.2f, 1f);
        enterColors.highlightedColor = new Color(0.8f, 0.3f, 0.3f, 1f);
        enterColors.pressedColor = new Color(0.5f, 0.1f, 0.1f, 1f);
        enterBtn.colors = enterColors;
        enterBtn.onClick.AddListener(() =>
        {
            FindFirstObjectByType<CampManager>()?.EnterGameplay();
        });

        // Selected character label
        string selectedName = progressData.selectedCharacterId ?? "None";
        CreateLabel("Selected: " + selectedName, 18, new Vector2(0, yOffset - 70f));
    }

    private TextMeshProUGUI CreateLabel(string text, float fontSize, Vector2 position)
    {
        var obj = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(transform, false);

        var rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300, 40);

        var tmp = obj.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        return tmp;
    }

    private Button CreateButton(string text, Vector2 position, Vector2 size)
    {
        // Button container
        var obj = new GameObject("Btn_" + text, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        obj.transform.SetParent(transform, false);

        var rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var img = obj.GetComponent<Image>();
        img.color = new Color(0.3f, 0.3f, 0.3f, 0.9f);

        // Button text
        var textObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(obj.transform, false);

        var textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var tmp = textObj.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 20;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        var btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;

        return btn;
    }
}
