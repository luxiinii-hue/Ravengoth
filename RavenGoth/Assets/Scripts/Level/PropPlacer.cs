using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Places environmental props in generated rooms.
/// Creates simple SpriteRenderer GameObjects from district sprite arrays,
/// so props can be assigned as Sprites directly (no prefab creation needed).
/// </summary>
public class PropPlacer : MonoBehaviour
{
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
        if (district.propSprites == null || district.propSprites.Length == 0) return;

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
                        var sprite = district.propSprites[Random.Range(0, district.propSprites.Length)];
                        if (sprite == null) continue;

                        var propObj = new GameObject(sprite.name);
                        propObj.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                        propObj.transform.SetParent(transform);

                        var sr = propObj.AddComponent<SpriteRenderer>();
                        sr.sprite = sprite;
                        sr.sortingOrder = -2; // above floor (-10), below entities (0)

                        _spawnedProps.Add(propObj);
                    }
                }
            }
        }
    }
}
