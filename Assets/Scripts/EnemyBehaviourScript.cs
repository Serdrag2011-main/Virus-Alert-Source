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

    [SerializeField] private bool facingRight = true;
    
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform grndCheck;
    [SerializeField] private LayerMask grndLayer;
    [SerializeField] private LayerMask wallLayer;

    public bool playerCollided = false;
    public float actualPos = 0;
    public bool playerSpotted = false;
    public SpriteRenderer sRenderer;

    void Start()
    {
        sRenderer = GetComponent<SpriteRenderer>();
        //StartCoroutine(MovementLoop());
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

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(grndCheck.position, 0.2f, grndLayer);
    }
    
    private void Flip()
    {
        if (facingRight || !facingRight)
        {
            facingRight = !facingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private bool IsBesideAWall()
    {
        return Physics2D.OverlapCircle(grndCheck.position, 0.2f, wallLayer);
    }
    
    void FixedUpdate()
    {
        
        if (facingRight == true)
        {
            rb.linearVelocity = new Vector2(1 * moveSpeed, rb.linearVelocity.y);
        }
        else if (facingRight == false)
        {
            rb.linearVelocity = new Vector2(-1 * moveSpeed, rb.linearVelocity.y);
        }
        
        if (!IsGrounded() || IsBesideAWall())
        {
            Flip();
        }
    }
}
