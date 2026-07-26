using UnityEngine;

public class TurnHandlerScript : MonoBehaviour
{
    public attackInfo plyrAttack;
    public attackInfo[] enemyAttacks;
    public attackInfo enemyAttack;

    [Header("Enemy Attack Scripts")]
    public PlayerClass[] playerRolesScripts;
    public PlayerBattleInfoHandler playerBattleInfo;

    [Header("Player Attack Scripts")]
    public EnemyBattleInfoHandler battleInfo;
    public EnemyClass[] enemyRolesScripts;

    // Update is called once per frame
    void OnEnable()
    {
        int selectedAttack = UnityEngine.Random.Range(0, enemyAttacks.Length);
        enemyAttack = enemyAttacks[selectedAttack];

        if (plyrAttack.priority > enemyAttack.priority && plyrAttack.type != attackTypes.Defend)
        {
            switch (battleInfo.enemyRole)
            {
                case Roles.Normal:
                    enemyRolesScripts[0].actualHealth -= plyrAttack.damage;
                    break;
                case Roles.Wizard:
                    enemyRolesScripts[1].actualHealth -= plyrAttack.damage;
                    break;
                case Roles.Tank:
                    enemyRolesScripts[2].actualHealth -= plyrAttack.damage;
                    break;
                case Roles.Queen:
                    enemyRolesScripts[3].actualHealth -= plyrAttack.damage;
                    break;
            }
            
            switch (enemyAttack.type)
            {
                case attackTypes.Physic:
                    switch (playerBattleInfo.playerRole)
                    {
                        case Roles.Normal:
                            playerRolesScripts[0].actualHealth -= enemyAttack.damage;
                            break;
                        case Roles.Wizard:
                            playerRolesScripts[1].actualHealth -= enemyAttack.damage;
                            break;
                        case Roles.Tank:
                            playerRolesScripts[2].actualHealth -= enemyAttack.damage;
                            break;
                    }
                    break;
                case attackTypes.Ranged:
                    switch (playerBattleInfo.playerRole)
                    {
                        case Roles.Normal:
                            playerRolesScripts[0].actualHealth -= enemyAttack.damage;
                            break;
                        case Roles.Wizard:
                            playerRolesScripts[1].actualHealth -= enemyAttack.damage;
                            break;
                        case Roles.Tank:
                            playerRolesScripts[2].actualHealth -= enemyAttack.damage;
                            break;
                    }
                    break;
            }
            this.enabled = false;
        }
        else if (plyrAttack.priority > enemyAttack.priority && plyrAttack.type == attackTypes.Defend)
        {
            this.enabled = false;
        }
        else if (plyrAttack.priority < enemyAttack.priority && enemyAttack.type == attackTypes.Heal)
        {
            switch (enemyAttack.type)
            {
                case attackTypes.Heal:
                    switch (playerBattleInfo.playerRole)
                    {
                        case Roles.Normal:
                            enemyRolesScripts[0].actualHealth += enemyAttack.damage;
                            break;
                        case Roles.Wizard:
                            enemyRolesScripts[1].actualHealth += enemyAttack.damage;
                            break;
                        case Roles.Tank:
                            enemyRolesScripts[2].actualHealth += enemyAttack.damage;
                            break;
                    }
                    break;
            }
            switch (battleInfo.enemyRole)
            {
                case Roles.Normal:
                    enemyRolesScripts[0].actualHealth -= plyrAttack.damage;
                    break;
                case Roles.Wizard:
                    enemyRolesScripts[1].actualHealth -= plyrAttack.damage;
                    break;
                case Roles.Tank:
                    enemyRolesScripts[2].actualHealth -= plyrAttack.damage;
                    break;
            }
            this.enabled = false;
        }
        else if (plyrAttack.priority < enemyAttack.priority && enemyAttack.type == attackTypes.Defend)
        {
            this.enabled = false;
        }
    }
}
