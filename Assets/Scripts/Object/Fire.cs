using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    private Animator animator;
    private bool isFire = false;
    private bool isTrigger = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(!isTrigger)
            {
                StartCoroutine(DelayFire());
            }
            if(isFire)
            {
                Health.instance.TakeDamage(3);
                Debug.Log("Fire");
            }
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (!isTrigger)
            {
                StartCoroutine(DelayFire());
            }
            if (isFire)
            {
                Health.instance.TakeDamage(3);
            }
        }
    }
    private IEnumerator DelayFire()
    {
        yield return new WaitForSeconds(1f);
        isTrigger = true;
        gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(1.5f);
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        animator.SetBool("IsFire", true);
        isFire = true;
        yield return new WaitForSeconds(2f);
        animator.SetBool("IsFire", false);
        isFire = false;
        isTrigger = false;
    }
    
}
