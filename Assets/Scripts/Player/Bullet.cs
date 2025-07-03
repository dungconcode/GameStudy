using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float bulletSpeed = 15f;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isDestroyed = false;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.velocity = transform.right * bulletSpeed;
        // Xóa dòng Destroy(gameObject, 1f); để animation có thời gian chạy
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed) return; // tránh chạy nhiều lần

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") ||
            collision.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(DestroyBullet());
            isDestroyed = true;
        }
    }

    IEnumerator DestroyBullet()
    {
        rb.velocity = Vector2.zero; // dừng đạn lại để animation rõ ràng hơn
        anim.SetTrigger("Delete");
        yield return new WaitForSeconds(0.5f); // thời gian chờ animation chạy (có thể chỉnh lại)
        Destroy(gameObject);
    }
}
