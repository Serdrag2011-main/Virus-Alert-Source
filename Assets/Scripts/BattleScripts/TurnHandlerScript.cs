using UnityEngine;
using System.Collections.Generic;

public enum attackTypes
{
    Physic,
    Ranged,
    Heal,
    Defend
}

[System.Serializable]
public class attackInfo
{
    public string attackName;
    public int damage;
    public attackTypes type;
    [Range(-2, 2)]
    public int priority = 0;
}

public class TurnHandlerScript : MonoBehaviour
{

    [Header("Player Attack Info")]
    public PlayerBattleInfoHandler playerBattleInfo;
    public attackInfo plyrAttack;

    [Header("Enemy Attack Info")]
    public EnemyBattleInfoHandler battleInfo;
    public attackInfo[] enemyAttacks;
    public attackInfo enemyAttack;


    void OnEnable()
    {
        enemyAttacks = battleInfo.attacks;
        int selectedAttack = UnityEngine.Random.Range(0, enemyAttacks.Length);
        enemyAttack = enemyAttacks[selectedAttack];
    }
}
