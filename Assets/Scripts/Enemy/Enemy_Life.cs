using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Life : MonoBehaviour
{
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Main Bullet"))
        {
            StartCoroutine(DelayDie());
        }
    }
    IEnumerator DelayDie()
    {
        anim.SetTrigger("Die");
        Vector3 newPos = transform.position;
        newPos.y -= 0.6f;
        transform.position = newPos;
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
    }
}
