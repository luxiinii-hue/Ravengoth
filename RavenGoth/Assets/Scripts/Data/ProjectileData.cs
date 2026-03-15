using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectile", menuName = "Ravengoth/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    public string projectileName;
    public Sprite sprite;
    public float speed = 12f;
    public float damage = 10f;
    public float lifetime = 3f;        // seconds before auto-despawn
    public float size = 0.3f;          // collider radius
    public int pierceCount = 0;        // 0 = destroyed on first hit, 1 = pierces one enemy, etc.
    public bool rotateToFaceDirection = true;
    public DamageInfo.DamageType damageType = DamageInfo.DamageType.Magical;
    public float lifestealRatio = 0f;
}
