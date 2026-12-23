using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Movement_Player : MonoBehaviour
{
    [Header("Add Components")]
    private Rigidbody2D rb;
    private Collider2D coll;
    private Animator anim;
    [SerializeField] private LayerMask groundLayer;

    [Header("Player Movement")]
    private float speed = 5f;
    private float jumpForce = 15f;
    private float moveInput;
    

    [Header("Player Check")]
    private bool isTurn = true;

    private enum MovementState
    {
        Idle = 0,
        Run = 1,
        Jump = 2,
        Fall
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
        IsTurnAround();
        IsJump();
        MoveAnimation();
    }
    private void IsTurnAround()
    {
        if (moveInput < 0 && isTurn)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            isTurn = false;
        }
        else if (moveInput > 0 && !isTurn)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            isTurn = true;
        }
    }
    private void IsJump()
    {
        if(IsGround())
        {
            if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
        }
    }
    private bool IsGround()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, groundLayer);
    }
    private void MoveAnimation()
    {
        MovementState state;
        
        if(moveInput != 0f)
        {
            state = MovementState.Run;
        }
        else
        {
            state = MovementState.Idle;
        }

        if(rb.velocity.y > .1f)
        {
            state = MovementState.Jump;
        }
        else if(rb.velocity.y < -.1f)
        {
            state = MovementState.Fall;
        }
        anim.SetInteger("state", (int)state);
        
    }
}
