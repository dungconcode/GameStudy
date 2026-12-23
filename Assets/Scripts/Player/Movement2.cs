using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement2 : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveSpeed = 5f;
    public float inputX;
    private bool isTurn = true;
    private bool isJump;
    private BoxCollider2D coll;
    private Animator anim;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }
    public void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(inputX * moveSpeed, rb.velocity.y);
        IsTurnAround();
        Jump();
        MoveAnimation();
    }
    private enum MovementState
    {
        Idle = 0,
        Run = 1,
    }
    private void IsTurnAround()
    {
        if(inputX < 0 && isTurn)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            isTurn = false;
        }
        else if(inputX > 0 && !isTurn)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            isTurn = true;
        }
    }
    private bool IsGround()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, LayerMask.GetMask("Ground"));
    }
    private void Jump()
    {
        if(IsGround() && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x, 5f);
        }
    }
    private void MoveAnimation()
    {
        MovementState state;
        if(inputX != 0f)
        {
            state = MovementState.Run;
        }
        else
        {
            state = MovementState.Idle;
        }
        anim.SetInteger("move", (int)state);
    }
}
