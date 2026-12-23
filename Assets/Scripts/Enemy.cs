using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Min(1)] public int health = 4;
    [Min(0)] public int extraHealthPerFloor = 2;
    [Min(1)] public int damage = 1;
    public Text healthLabel;
    int hp;

    public Vector2Int Cell => Vector2Int.RoundToInt(transform.position);

    public void Place(Vector2Int p, int floor)
    {
        transform.position = (Vector2)p;
        hp = health + extraHealthPerFloor * (floor - 1);
        healthLabel.text = hp.ToString();
        gameObject.SetActive(true);
    }

    public void Hit(int amount)
    {
        hp -= amount;
        healthLabel.text = hp.ToString();
        if (hp <= 0) gameObject.SetActive(false);
    }

    public void Approach(Vector2Int player, Board board)
    {
        Vector2Int delta = player - Cell;
        Vector2Int x = new Vector2Int(System.Math.Sign(delta.x), 0);
        Vector2Int y = new Vector2Int(0, System.Math.Sign(delta.y));
        if (Mathf.Abs(delta.x) < Mathf.Abs(delta.y)) (x, y) = (y, x);

        if (board.Free(Cell + x)) transform.position = (Vector2)(Cell + x);
        else if (board.Free(Cell + y)) transform.position = (Vector2)(Cell + y);
        else if (board.Blocked(Cell + x))
        {
            var side = new Vector2Int(x.y, -x.x);
            if (board.Free(Cell + side)) transform.position = (Vector2)(Cell + side);
            else if (board.Free(Cell - side)) transform.position = (Vector2)(Cell - side);
        }
    }
}
