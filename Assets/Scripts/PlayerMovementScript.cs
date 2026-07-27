using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovementScript : MonoBehaviour
{ 
    public Roles playerRole;

    private float h;
    private float moveSpeed = 10f;
    private float jumpPower = 8f;
    private bool facingRight = true;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform grndCheck;
    [SerializeField] private LayerMask grndLayer;

    public CameraHandlerScript camsHandler;

    void Update()
    {
        h = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            print("Jumped");
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            print("Falling");
        }

        Flip();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(h * moveSpeed, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(grndCheck.position, 0.2f, grndLayer);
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
