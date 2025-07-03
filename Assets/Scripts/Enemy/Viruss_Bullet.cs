using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Viruss_Bullet : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;
    private float force = 5;
    private float time = 0;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D>();

        Vector3 direction = player.transform.position - transform.position;
        rb.velocity = direction.normalized * force;
    }
    private void Update()
    {
        time += Time.deltaTime;
        if (time > 15)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Main Bullet") || collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
