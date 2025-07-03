using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Player_Life), typeof(Player_Collider))]
public class Player_Movement : MonoBehaviour
{
    public static Player_Movement instance;
    [Header("GetComponent")]
    private Rigidbody2D rb;
    private Collider2D coll;
    private Animator anim;

    [Header("Movement")]
    public float moveX;
    private float moveSpeed = 5f;
    private float jumpForce = 14f;

    [Header("Ground Check")]
    private LayerMask layerMask;
    private enum PlayerState
    {
        Idle,
        Walk,
        Jump,
        Fall
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        layerMask = LayerMask.GetMask("Ground");
        instance = this;
    }
    private void Update()
    {
        if(Player_Shooting.instance.isShooting) moveSpeed = 0f;
        else moveSpeed = 5f;
        Movement();
        Jump();
        AnimationMovement();
    }
    private void Movement()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        if (IsGrounded(layerMask))
        {
            rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);
        }
        else
        {
            if(moveX != 0)
            {
                rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);
            }
        }
        

        if(moveX > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if(moveX < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    public bool IsGrounded(LayerMask layer)
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f,layer);
    }
    private void Jump()
    {
        if(IsGrounded(layerMask))
        {
            if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                AudioManager.instance.PlaySFX("Jump");
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
        }
    }
    private void AnimationMovement()
    {
        PlayerState playerState;
        if(moveX > 0 || moveX < 0)
        {
            playerState = PlayerState.Walk;
        }
        else
        {
            playerState = PlayerState.Idle;
        }
        if (rb.velocity.y > 0.1f)
        {
            playerState = PlayerState.Jump;
        }
        else if (rb.velocity.y < -0.1f)
        {
            playerState = PlayerState.Fall;
        }
        anim.SetInteger("state", (int)playerState);
    }
   
}
