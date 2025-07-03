using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    private Collider2D coll;
    private float speed = 15f;
    private Rigidbody2D rb;
    private float time = 0;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        rb.velocity = -1 * transform.right * speed;
        Destroy(gameObject, 1f); // Hủy đạn sau 3 giây nếu không va chạm
    }
    private void Update()
    {
        time += Time.deltaTime;
        if (time > 10)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player_Life.instance.Die();
            Destroy(gameObject);
        }
        else if(collision.gameObject.CompareTag("Main Bullet") || collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
