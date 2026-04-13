using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shows ability icon with radial cooldown sweep overlay.
/// Darkens when on cooldown, pulses when ready.
/// </summary>
public class AbilityCooldownUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownOverlay; // Filled radial image
    [SerializeField] private TextMeshProUGUI keyLabel;
    [SerializeField] private Image borderImage;

    [Header("Colors")]
    [SerializeField] private Color readyBorderColor = new Color(1f, 0.85f, 0.4f);
    [SerializeField] private Color cooldownBorderColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color readyIconColor = Color.white;
    [SerializeField] private Color cooldownIconColor = new Color(0.4f, 0.4f, 0.4f);

    private AbilityBase _ability;
    private bool _wasOnCooldown;

    public void Bind(AbilityBase ability, string keyText)
    {
        _ability = ability;

        if (ability != null && ability.Data != null && ability.Data.icon != null)
        {
            if (iconImage != null)
            {
                iconImage.sprite = ability.Data.icon;
                iconImage.enabled = true;
            }
        }

        if (keyLabel != null)
            keyLabel.text = keyText;
    }

    private void Update()
    {
        if (_ability == null) return;

        bool onCooldown = !_ability.IsReady;

        // Radial sweep
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = _ability.CooldownPercent;
            cooldownOverlay.enabled = onCooldown;
        }

        // Icon tint
        if (iconImage != null)
            iconImage.color = onCooldown ? cooldownIconColor : readyIconColor;

        // Border color
        if (borderImage != null)
            borderImage.color = onCooldown ? cooldownBorderColor : readyBorderColor;

        // Flash when coming off cooldown
        if (_wasOnCooldown && !onCooldown)
        {
            OnAbilityReady();
        }
        _wasOnCooldown = onCooldown;
    }

    private void OnAbilityReady()
    {
        // Quick scale punch to signal ready
        if (iconImage != null)
            StartCoroutine(ReadyPulse());
    }

    private System.Collections.IEnumerator ReadyPulse()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 punchScale = originalScale * 1.2f;
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(punchScale, originalScale, t * t);
            yield return null;
        }
        transform.localScale = originalScale;
    }
}
