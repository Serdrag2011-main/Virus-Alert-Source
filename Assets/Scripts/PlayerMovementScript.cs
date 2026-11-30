using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovementScript : MonoBehaviour
{ 
    public Roles playerRole;

    private float h;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpPower = 10f;
    private bool facingRight = true;
    private bool doubleJumpPossible = true;
    private bool isWallJumping = false;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform grndCheck;
    [SerializeField] private LayerMask grndLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private LayerMask wallLayer;

    public CameraHandlerScript camsHandler;

    void Update()
    {
        h = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            print("Jumped");
        }
        else if (Input.GetButtonDown("Jump") && !IsGrounded() && doubleJumpPossible && !IsBesideAWall())
        {
            doubleJumpPossible = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower * 0.75f);
            print("Double-Jumped");
        }
        else if (Input.GetButtonDown("Jump") && !IsGrounded() && IsBesideAWall())
        {
            StartCoroutine(WallJump());
        }

        //if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f && !isWallJumping)
        //{
        //    rb.linearVelocity = new Vector2(rb.linearVelocity.x / 2, rb.linearVelocity.y * 0.5f);
        //    print("Falling");
        //}

        if (IsGrounded())
        {
            doubleJumpPossible = true;
        }

        Flip();
    }

    private IEnumerator WallJump()
    {
        isWallJumping = true;
        if (facingRight)
        { 
            rb.linearVelocity = new Vector2(-2, jumpPower);
        }
        else if (!facingRight)
        {
            rb.linearVelocity = new Vector2(2, jumpPower);
        }
        print("Wall-Jumped");
        yield return new WaitForSeconds(0.5f);
        isWallJumping = false;
    }

    void FixedUpdate()
    {
        if (isWallJumping == false && !IsBesideAWall())
        {
            rb.linearVelocity = new Vector2(h * moveSpeed, rb.linearVelocity.y);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(grndCheck.position, 0.2f, grndLayer);
    }

    private bool IsBesideAWall()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);
    }

    private void Flip()
    {
        if (facingRight && h < 0f || !facingRight && h > 0f)
        {
            facingRight = !facingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
