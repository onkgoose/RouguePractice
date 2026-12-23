using UnityEngine;
using TMPro;

public class Game : MonoBehaviour
{
    [Header("scene")]
    public Hero hero;
    public Board board;
    public Camera worldCamera;

    [Header("run")]
    [Min(1)] public int floors = 2;
    [Min(1)] public int roomsPerFloor = 3;
    [Tooltip("zero for random.")]
    [Min(0)] public int testSeed;
    public Reward[] rewards;

    [Header("canvas")]
    public GameObject status;
    public TextMeshProUGUI stats, depth, seedLabel;
    public GameObject choices;
    public TextMeshProUGUI choice1, choice2, result;

    System.Random random;
    int seed, hp, damage, range, room;
    Vector2Int start;
    Reward left, right;
    float cameraSize;

    int Floor => 1 + (room - 1) / roomsPerFloor;
    int Number => 1 + (room - 1) % roomsPerFloor;
    Vector2Int Player => Vector2Int.RoundToInt(hero.transform.position);
    bool Clear => board.enemies.Count == 0;
    bool Finished => hp <= 0 || (Clear && room == floors * roomsPerFloor);

    void Start()
    {
        Application.targetFrameRate = 60;
        start = Player;
        cameraSize = worldCamera.orthographicSize;
        if (testSeed > 0) Begin(testSeed);
        else NewRun();
    }

    public void NewRun()
    {
        int next = Random.Range(100000, 1000000);
        if (next == PlayerPrefs.GetInt("last seed")) next = next == 999999 ? 100000 : next + 1;
        Begin(next);
    }

    void Begin(int number)
    {
        seed = number;
        PlayerPrefs.SetInt("last seed", seed);
        random = new System.Random(seed);
        hp = hero.health + PlayerPrefs.GetInt("bonus");
        damage = hero.damage;
        range = hero.range;
        room = 0;
        NextRoom();
    }

    void NextRoom()
    {
        room++;
        hero.transform.position = (Vector2)start;
        board.Prepare(random, start, Floor, Number == roomsPerFloor);
        int a = random.Next(rewards.Length);
        int b = (a + random.Next(1, rewards.Length)) % rewards.Length;
        left = rewards[a];
        right = rewards[b];
        Refresh();
    }

    void Update()
    {
        worldCamera.orthographicSize = Mathf.Max(cameraSize, 6.6f / worldCamera.aspect);

        if (Input.GetKeyDown(KeyCode.R)) { NewRun(); return; }
        if (Finished) return;

        if (Clear)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) ChooseLeft();
            else if (Input.GetKeyDown(KeyCode.Alpha2)) ChooseRight();
            return;
        }

        if (Input.GetMouseButtonDown(0))
            Move(Vector2Int.RoundToInt(worldCamera.ScreenToWorldPoint(Input.mousePosition)));
    }

    void Move(Vector2Int p)
    {
        if (Board.Distance(p, Player) > 1 || !board.Free(p)) return;
        hero.transform.position = (Vector2)p;

        Enemy target = null;
        int closest = range + 1;
        foreach (var enemy in board.enemies)
        {
            int distance = Board.Distance(p, enemy.Cell);
            if (distance >= closest) continue;
            closest = distance;
            target = enemy;
        }
        if (target != null) target.Hit(damage);
        board.enemies.RemoveAll(e => !e.gameObject.activeSelf);
        foreach (var enemy in board.enemies)
        {
            if (Board.Distance(p, enemy.Cell) == 1) hp -= enemy.damage;
            else enemy.Approach(p, board);
            if (hp <= 0) break;
        }
        if (Finished)
        {
            PlayerPrefs.SetInt("bonus", 1);
            PlayerPrefs.Save();
        }
        Refresh();
    }

    public void ChooseLeft() => Take(left);
    public void ChooseRight() => Take(right);

    void Take(Reward item)
    {
        if (Finished || !Clear) return;
        damage += item.damage;
        range += item.range;
        hp += item.health;
        NextRoom();
    }

    void Refresh()
    {
        board.ShowDanger(Floor);
        status.SetActive(!Finished && !Clear);
        choices.SetActive(!Finished && Clear);
        result.gameObject.SetActive(Finished);
        stats.text = $"hp {hp}      damage {damage}      range {range}";
        depth.text = $"floor {Floor}/{floors}     room {Number}/{roomsPerFloor}";
        seedLabel.text = "seed " + seed;
        choice1.text = "[1]   " + left.title;
        choice2.text = "[2]   " + right.title;
        result.text = (hp <= 0 ? "dead" : "victory!") +
            $"       for the next run {hero.health + 1} HP       R = start again";
    }
}