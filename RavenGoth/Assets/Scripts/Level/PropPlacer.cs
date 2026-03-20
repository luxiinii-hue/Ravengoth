using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Places environmental props in generated rooms.
/// Props are placed on open floor tiles with some margin from walls.
/// </summary>
public class PropPlacer : MonoBehaviour
{
    [SerializeField] private Transform propContainer;

    private List<GameObject> _spawnedProps = new List<GameObject>();

    public void ClearProps()
    {
        foreach (var prop in _spawnedProps)
        {
            if (prop != null) Destroy(prop);
        }
        _spawnedProps.Clear();
    }

    public void PlaceProps(List<RectInt> rooms, HashSet<Vector2Int> floorPositions, DistrictData district)
    {
        if (district.propPrefabs == null || district.propPrefabs.Length == 0) return;

        Transform parent = propContainer != null ? propContainer : transform;

        foreach (var room in rooms)
        {
            // Skip the first room (player spawn) to keep it clear
            if (rooms.IndexOf(room) == 0) continue;

            for (int x = room.x + 2; x < room.x + room.width - 2; x++)
            {
                for (int y = room.y + 2; y < room.y + room.height - 2; y++)
                {
                    if (Random.value < district.propDensity)
                    {
                        var prefab = district.propPrefabs[Random.Range(0, district.propPrefabs.Length)];
                        var prop = Instantiate(prefab,
                            new Vector3(x + 0.5f, y + 0.5f, 0f),
                            Quaternion.identity, parent);
                        _spawnedProps.Add(prop);
                    }
                }
            }
        }
    }
}
