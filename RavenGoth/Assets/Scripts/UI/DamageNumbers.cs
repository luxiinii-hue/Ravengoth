using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// World-space floating damage numbers. Uses object pooling.
/// Spawns TMP text that floats upward, scales, and fades.
/// </summary>
public class DamageNumbers : MonoBehaviour
{
    public static DamageNumbers Instance { get; private set; }

    [SerializeField] private int poolSize = 20;
    [SerializeField] private TMP_FontAsset font;

    [Header("Animation")]
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatDuration = 0.8f;
    [SerializeField] private float startScale = 0.5f;
    [SerializeField] private float peakScale = 1.2f;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color critColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color healColor = new Color(0.3f, 1f, 0.3f, 1f);
    [SerializeField] private Color playerDamageColor = new Color(1f, 0.2f, 0.15f, 1f);

    private Queue<DamageNumberInstance> _pool = new Queue<DamageNumberInstance>();
    private List<DamageNumberInstance> _active = new List<DamageNumberInstance>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            _pool.Enqueue(CreateInstance());
        }
    }

    private DamageNumberInstance CreateInstance()
    {
        var obj = new GameObject("DmgNum");
        obj.transform.SetParent(transform);

        var tmp = obj.AddComponent<TextMeshPro>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 6f;
        tmp.sortingOrder = 100;
        tmp.enableWordWrapping = false;

        if (font != null)
            tmp.font = font;

        obj.SetActive(false);

        return new DamageNumberInstance { gameObject = obj, tmp = tmp };
    }

    /// <summary>
    /// Spawn a damage number at a world position.
    /// </summary>
    public void Spawn(Vector3 position, float amount, DamageNumberType type = DamageNumberType.Normal)
    {
        DamageNumberInstance instance;
        if (_pool.Count > 0)
        {
            instance = _pool.Dequeue();
        }
        else
        {
            instance = CreateInstance();
        }

        instance.gameObject.SetActive(true);
        instance.gameObject.transform.position = position + new Vector3(
            Random.Range(-0.3f, 0.3f), Random.Range(0f, 0.2f), 0f);

        // Format text
        string text;
        Color color;
        float scale = 1f;

        switch (type)
        {
            case DamageNumberType.Critical:
                text = Mathf.RoundToInt(amount).ToString() + "!";
                color = critColor;
                scale = 1.3f;
                break;
            case DamageNumberType.Heal:
                text = "+" + Mathf.RoundToInt(amount).ToString();
                color = healColor;
                scale = 0.9f;
                break;
            case DamageNumberType.PlayerDamage:
                text = Mathf.RoundToInt(amount).ToString();
                color = playerDamageColor;
                scale = 1.1f;
                break;
            default:
                text = Mathf.RoundToInt(amount).ToString();
                color = normalColor;
                scale = 1f;
                break;
        }

        instance.tmp.text = text;
        instance.tmp.color = color;
        instance.elapsed = 0f;
        instance.baseScale = scale;
        instance.startPos = instance.gameObject.transform.position;

        _active.Add(instance);
    }

    private void Update()
    {
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            var inst = _active[i];
            inst.elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(inst.elapsed / floatDuration);

            // Float upward
            inst.gameObject.transform.position = inst.startPos + Vector3.up * (floatSpeed * t);

            // Scale: punch up then settle
            float scaleT;
            if (t < 0.2f)
                scaleT = Mathf.Lerp(startScale, peakScale, t / 0.2f);
            else
                scaleT = Mathf.Lerp(peakScale, 0.8f, (t - 0.2f) / 0.8f);

            inst.gameObject.transform.localScale = Vector3.one * scaleT * inst.baseScale;

            // Fade out in last 40%
            if (t > 0.6f)
            {
                var c = inst.tmp.color;
                c.a = Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
                inst.tmp.color = c;
            }

            // Return to pool
            if (t >= 1f)
            {
                inst.gameObject.SetActive(false);
                _pool.Enqueue(inst);
                _active.RemoveAt(i);
            }
        }
    }

    private class DamageNumberInstance
    {
        public GameObject gameObject;
        public TextMeshPro tmp;
        public float elapsed;
        public float baseScale;
        public Vector3 startPos;
    }
}

public enum DamageNumberType
{
    Normal,
    Critical,
    Heal,
    PlayerDamage
}
