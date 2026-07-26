using UnityEngine;
using System.Collections;

public class EnemyBehaviourScript : MonoBehaviour
{
    public float moveSpeed;
    public float movementTime;
    public GameObject player;
    public int spotRange;
    public Collider2D playerCollider;
    public CameraHandlerScript camsHandler;
    public EnemyBattleInfoHandler infoHandler;
    public Roles role;
    public PlayerMovementScript pmScript;
    public PlayerBattleInfoHandler pbiHandler;

    public bool playerCollided = false;
    public float actualPos = 0;
    public bool playerSpotted = false;
    public SpriteRenderer sRenderer;

    void Start()
    {
        sRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(MovementLoop());
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider == playerCollider)
        {
            if (playerCollided) return;

            playerCollided = true;
            camsHandler.actualCam = 2;
            infoHandler.enemyRole = role;
            pbiHandler.playerRole = pmScript.playerRole;
            Destroy(gameObject);
        }
    }

    IEnumerator MovementLoop()
    {
        while (playerSpotted == false)
        {
            float distance = 0;
            while (actualPos <= movementTime && playerSpotted == false && camsHandler.actualCam == 1)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
                transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                actualPos++;
                distance = Vector3.Distance(player.transform.position, transform.position);
                if (distance <= 3)
                {
                    playerSpotted = true;
                }
                yield return new WaitForSeconds(0.0000001f);
            }
            while (actualPos >= -movementTime && playerSpotted == false && camsHandler.actualCam == 1)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
                transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                actualPos--;
                distance = Vector3.Distance(player.transform.position, transform.position);
                if (distance <= spotRange)
                {
                    playerSpotted = true;
                }
                yield return new WaitForSeconds(0.0000001f);
            }
            yield return null;
        }
        if (player.transform.position.x < transform.position.x)
        {
            while (player.transform.position.x <= transform.position.x && playerCollided == false && camsHandler.actualCam == 1)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
                transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                yield return new WaitForSeconds(0.0000001f);
            }
        }
        else if  (player.transform.position.x > transform.position.x)
        {
            while (player.transform.position.x >= transform.position.x && playerCollided == false && camsHandler.actualCam == 1)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
                transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                yield return new WaitForSeconds(0.0000001f);
            }
        }
    }
}
