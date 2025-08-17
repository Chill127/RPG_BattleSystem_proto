using UnityEngine;
[System.Serializable]

public class EnemyData : MonoBehaviour
{
    public string enemyName = "name";
    public int maxHP = 0;
    public int currentHP = 0;
    public int attack = 0;

    public EnemyData(string name, int hp, int atk)
    {
        enemyName = name;
        maxHP = hp;
        currentHP = hp;
        attack = atk;
    }
}

