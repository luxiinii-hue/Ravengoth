using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Smooth health/resource bar with ghost damage indicator.
/// The ghost bar shows recent damage as a lighter color that drains after the main bar.
/// </summary>
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private Image ghostFillImage;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float ghostDelay = 0.5f;
    [SerializeField] private float ghostDrainSpeed = 2f;

    [Header("Colors")]
    [SerializeField] private Color healthColor = new Color(0.8f, 0.15f, 0.15f);
    [SerializeField] private Color manaColor = new Color(0.2f, 0.4f, 0.9f);
    [SerializeField] private Color rageColor = new Color(0.9f, 0.3f, 0.1f);
    [SerializeField] private Color ghostColor = new Color(1f, 0.85f, 0.85f, 0.6f);

    private float _targetFill = 1f;
    private float _currentFill = 1f;
    private float _ghostFill = 1f;
    private float _ghostTimer;

    public void SetColor(Color color)
    {
        if (fillImage != null)
            fillImage.color = color;
    }

    public void SetColorForResourceType(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Mana: SetColor(manaColor); break;
            case ResourceType.Rage: SetColor(rageColor); break;
            default: SetColor(healthColor); break;
        }
    }

    public void SetFill(float current, float max)
    {
        _targetFill = max > 0f ? Mathf.Clamp01(current / max) : 0f;

        // If health dropped, start ghost timer
        if (_targetFill < _currentFill)
        {
            _ghostTimer = ghostDelay;
            // Ghost stays at old value
        }
    }

    public void SetFillImmediate(float current, float max)
    {
        float fill = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        _targetFill = fill;
        _currentFill = fill;
        _ghostFill = fill;

        if (fillImage != null) fillImage.fillAmount = fill;
        if (ghostFillImage != null) ghostFillImage.fillAmount = fill;
    }

    private void Update()
    {
        // Smooth main fill
        _currentFill = Mathf.Lerp(_currentFill, _targetFill, smoothSpeed * Time.deltaTime);
        if (fillImage != null)
            fillImage.fillAmount = _currentFill;

        // Ghost fill drains after delay
        if (_ghostTimer > 0f)
        {
            _ghostTimer -= Time.deltaTime;
        }
        else if (_ghostFill > _targetFill)
        {
            _ghostFill = Mathf.MoveTowards(_ghostFill, _targetFill, ghostDrainSpeed * Time.deltaTime);
        }
        else
        {
            _ghostFill = _currentFill;
        }

        if (ghostFillImage != null)
            ghostFillImage.fillAmount = _ghostFill;
    }
}
