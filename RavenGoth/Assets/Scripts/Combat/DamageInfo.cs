/// <summary>
/// Immutable struct passed through the damage pipeline.
/// </summary>
public struct DamageInfo
{
    public float Amount;
    public DamageType Type;
    public UnityEngine.GameObject Source;
    public bool IsCritical;
    public float LifestealRatio; // 0 = no lifesteal, 0.1 = 10%

    public enum DamageType { Physical, Magical, True }
}
