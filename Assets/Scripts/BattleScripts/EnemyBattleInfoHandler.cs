using UnityEngine;

public enum Roles
{
    None,
    Player,
    Skullware,
    Normal,
    Wizard,
    Tank,
    Queen
}

public class EnemyBattleInfoHandler : MonoBehaviour
{
    public Roles enemyRole;

    public EnemyClass[] rolesScripts;

    void Update()
    {
        switch (enemyRole)
        {
            case Roles.Normal:
                if (rolesScripts[0].enabled == false)
                {
                    for (int i = 0; i < rolesScripts.Length; i++)
        	        {
		               rolesScripts[i].enabled = (i == 0);
        	        }
                }
                break;
            case Roles.Wizard:
                if (rolesScripts[1].enabled == false)
                {
                    for (int i = 0; i < rolesScripts.Length; i++)
        	        {
		               rolesScripts[i].enabled = (i == 1);
        	        }
                }
                break;
            case Roles.Tank:
                if (rolesScripts[2].enabled == false)
                {
                    for (int i = 0; i < rolesScripts.Length; i++)
        	        {
		               rolesScripts[i].enabled = (i == 2);
        	        }
                }
                break;
            case Roles.Queen:
                if (rolesScripts[3].enabled == false)
                {
                    for (int i = 0; i < rolesScripts.Length; i++)
        	        {
		               rolesScripts[i].enabled = (i == 3);
        	        }
                }
                break;
        }
    }
}
