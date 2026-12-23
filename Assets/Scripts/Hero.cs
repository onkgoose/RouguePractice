using UnityEngine;

public class Hero : MonoBehaviour
{
    [Min(1)] public int health = 6;
    [Min(1)] public int damage = 2;
    [Min(1)] public int range = 3;
}
