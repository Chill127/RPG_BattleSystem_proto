using UnityEngine;
[System.Serializable]//インスペクターに表示できるようにする。
public class PlayerData
{
    public string playerName = "プレイヤー";

    public int maxHP = 30;//最大体力
    public int currentHP = 30;//現在の体力、多分ここいじってプレイヤーをいじめる。

    public int attack = 5;//攻撃力、基礎攻撃力として倍率をいじって扱おうかな。

    //初期化
    public PlayerData()
    {
        currentHP = maxHP;
    }




}
