using UnityEngine;
using System.Collections;

public class CameraHandlerScript : MonoBehaviour
{
    public int actualCam;

    public GameObject player;

    public Camera[] cams;

    void Update()
    {
        if (actualCam == 1)
        {  
            cams[0].transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10);
        }
        
        if (actualCam == 1 && cams[0].enabled == false)
        {
            for (int i = 0; i < cams.Length; i++)
        	{
		        cams[i].enabled = (i == 0);
        	}
        }
        else if (actualCam == 2 && cams[1].enabled == false)
        {
            for (int i = 0; i < cams.Length; i++)
        	{
		        cams[i].enabled = (i == 1);
        	}
        }
        else if (actualCam == 3 && cams[2].enabled == false)
        {
            for (int i = 0; i < cams.Length; i++)
        	{
		        cams[i].enabled = (i == 2);
        	}
        }
        else if (actualCam == 4 && cams[3].enabled == false)
        {
            for (int i = 0; i < cams.Length; i++)
        	{
		        cams[i].enabled = (i == 3);
        	}
        }
        else if (actualCam == 5 && cams[4].enabled == false)
        {
            for (int i = 0; i < cams.Length; i++)
        	{
		        cams[i].enabled = (i == 4);
        	}
        } 
    }
}
