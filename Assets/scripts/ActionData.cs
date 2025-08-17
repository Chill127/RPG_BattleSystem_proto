using UnityEngine;

[CreateAssetMenu(fileName = "NewAction", menuName = "Battle/Action Data")]
public class ActionData : ScriptableObject
{
    public string actionName = "攻撃";
    public int baseDamage = 5;       // 基礎ダメージ
    public float criticalChance = 0; // クリティカル率（0〜1）
    public float damageMultiplier = 1f; // ダメージ倍率
}
