using UnityEngine;
using System.Collections; // ← コルーチン用

public class BattleSystem : MonoBehaviour
{
    EnemyData currentEnemy;

    bool isPlayerTurn = true;
    bool battleEnded = false;

    void Start()
    {
        EnemyData enemy = new EnemyData("スライム", 30, 3);
        StartBattle(enemy);
    }

    // プレイヤーの攻撃（ボタンから呼ばれる）
    public void OnAttackButton(ActionData action)
    {
        if (battleEnded || !isPlayerTurn) return;

        PlayerAttack(action);
        isPlayerTurn = false;

        // 敵の行動を数秒後に発動
        StartCoroutine(EnemyTurnAfterDelay(2f));
    }

    public void StartBattle(EnemyData enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentHP = currentEnemy.maxHP;
        isPlayerTurn = true;
        battleEnded = false;
    }

    void PlayerAttack(ActionData action)
    {
        // ダメージ計算
        int damage = Mathf.RoundToInt(
            (GameManager.Instance.playerData.attack + action.baseDamage) * action.damageMultiplier
        );

        // クリティカル判定
        if (Random.value < action.criticalChance)
        {
            damage *= 2;
            Debug.Log("クリティカルヒット！");
        }

        currentEnemy.currentHP -= damage;
        Debug.Log($"{GameManager.Instance.playerData.playerName} の {action.actionName}！ {damage} のダメージ！");

        CheckBattleEnd();
    }

    IEnumerator EnemyTurnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!battleEnded)
        {
            EnemyAttack();
            isPlayerTurn = true;
        }
    }

    void EnemyAttack()
    {
        int damage = currentEnemy.attack;
        GameManager.Instance.playerData.currentHP -= damage;
        Debug.Log($"{currentEnemy.enemyName} の攻撃！ {damage} のダメージ！");

        CheckBattleEnd();
    }

    void CheckBattleEnd()
    {
        if (currentEnemy.currentHP <= 0)
        {
            Debug.Log($"{currentEnemy.enemyName} を倒した！");
            battleEnded = true;
        }
        else if (GameManager.Instance.playerData.currentHP <= 0)
        {
            Debug.Log($"{GameManager.Instance.playerData.playerName} は倒れた…");
            battleEnded = true;
        }
    }
}
