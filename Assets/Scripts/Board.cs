using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("scene objects")]
    public Transform tiles;
    public Transform stones;
    public Transform bats;
    public Enemy boss;

    [Header("placement")]
    [Range(0, 100)] public int stoneChance = 50;
    [Min(1)] public int minSpawnDistance = 4;
    [Min(1)] public int firstRoomEnemies = 2;
    public Color secondFloor;
    public Color danger;

    readonly Dictionary<Vector2Int, SpriteRenderer> cells = new Dictionary<Vector2Int, SpriteRenderer>();
    readonly Dictionary<Vector2Int, Color> original = new Dictionary<Vector2Int, Color>();
    readonly HashSet<Vector2Int> walls = new HashSet<Vector2Int>();
    public readonly List<Enemy> enemies = new List<Enemy>();

    void Awake()
    {
        foreach (var tile in tiles.GetComponentsInChildren<SpriteRenderer>())
        {
            var p = Vector2Int.RoundToInt(tile.transform.position);
            cells.Add(p, tile);
            original.Add(p, tile.color);
        }
    }

    public static int Distance(Vector2Int a, Vector2Int b) =>
        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    public bool Blocked(Vector2Int p) => walls.Contains(p);

    public bool Free(Vector2Int p) =>
        cells.ContainsKey(p) && !Blocked(p) && !enemies.Exists(e => e.Cell == p);

    public void Prepare(System.Random rng, Vector2Int start, int floor, bool bossRoom)
    {
        walls.Clear();
        enemies.Clear();
        foreach (Transform rock in stones)
        {
            var p = Vector2Int.RoundToInt(rock.position);
            bool show = cells.ContainsKey(p) && Distance(p, start) > 1 && rng.Next(100) < stoneChance;
            rock.gameObject.SetActive(show);
            if (show) walls.Add(p);
        }

        var spots = new List<Vector2Int>();
        foreach (var p in cells.Keys)
            if (!Blocked(p) && Distance(p, start) >= minSpawnDistance) spots.Add(p);
        if (spots.Count == 0)
            foreach (var p in cells.Keys)
                if (!Blocked(p) && p != start) spots.Add(p);
        spots.Sort((a, b) => a.x == b.x ? b.y.CompareTo(a.y) : a.x.CompareTo(b.x));

        int count = bossRoom ? floor - 1 : firstRoomEnemies + floor - 1 + rng.Next(2);
        var group = bats.GetComponentsInChildren<Enemy>(true);
        foreach (var bat in group) bat.gameObject.SetActive(false);
        boss.gameObject.SetActive(false);
        if (bossRoom && spots.Count > 0) enemies.Add(boss);
        for (int i = 0; i < count && i < group.Length && enemies.Count < spots.Count; i++)
            enemies.Add(group[i]);

        foreach (var enemy in enemies)
        {
            int index = rng.Next(spots.Count);
            enemy.Place(spots[index], floor);
            spots.RemoveAt(index);
        }
    }

    public void ShowDanger(int floor)
    {
        foreach (var cell in cells)
        {
            bool hit = enemies.Exists(e => Distance(e.Cell, cell.Key) == 1);
            cell.Value.color = hit ? danger : floor == 1 ? original[cell.Key] : secondFloor;
        }
    }
}
