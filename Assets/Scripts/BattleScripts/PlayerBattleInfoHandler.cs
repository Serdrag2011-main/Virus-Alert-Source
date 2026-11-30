using UnityEngine;

public class PlayerBattleInfoHandler : MonoBehaviour
{
    public Roles playerRole;

    public PlayerClass[] rolesScripts;

    void Update()
    {
        if (rolesScripts[(int)playerRole].enabled == false)
        {
            for (int i = 0; i < rolesScripts.Length; i++)
            {
		        rolesScripts[i].enabled = (i == (int)playerRole);
            }
        }
        //switch (playerRole)
        //{
        //    case Roles.Normal:
        //        if (rolesScripts[0].enabled == false)
        //        {
        //            for (int i = 0; i < rolesScripts.Length; i++)
        //	        {
		//               rolesScripts[i].enabled = (i == 0);
        //	        }
        //       }
        //        break;
        //    case Roles.Wizard:
        //       if (rolesScripts[1].enabled == false)
        //        {
        //            for (int i = 0; i < rolesScripts.Length; i++)
        //	        {
		//               rolesScripts[i].enabled = (i == 1);
        //	        }
        //        }
        //        break;
        //    case Roles.Tank:
        //        if (rolesScripts[2].enabled == false)
        //        {
        //            for (int i = 0; i < rolesScripts.Length; i++)
        //	        {
		//               rolesScripts[i].enabled = (i == 2);
        //	        }
        //        }
        //        break;
        //}
    }
}
