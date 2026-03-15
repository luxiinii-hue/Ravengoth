using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Simple object pool for projectiles. Avoids Instantiate/Destroy overhead.
/// </summary>
public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int initialPoolSize = 50;

    private Queue<Projectile> _pool = new Queue<Projectile>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Pre-warm pool
        for (int i = 0; i < initialPoolSize; i++)
        {
            var obj = Instantiate(projectilePrefab, transform);
            obj.SetActive(false);
            _pool.Enqueue(obj.GetComponent<Projectile>());
        }
    }

    public Projectile Get(ProjectileData data, Vector2 position, Vector2 direction, GameObject owner)
    {
        Projectile proj;

        if (_pool.Count > 0)
        {
            proj = _pool.Dequeue();
        }
        else
        {
            // Pool exhausted — expand
            var obj = Instantiate(projectilePrefab, transform);
            proj = obj.GetComponent<Projectile>();
        }

        proj.transform.position = position;
        proj.gameObject.SetActive(true);
        proj.Initialize(data, direction, owner);
        return proj;
    }

    public void Return(Projectile proj)
    {
        proj.gameObject.SetActive(false);
        _pool.Enqueue(proj);
    }
}
