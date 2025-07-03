using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Life : MonoBehaviour
{
    public static Player_Life instance;
    private Rigidbody2D rb;
    private Animator anim;

    private void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (transform.position.y <= -5f)
        {
            Die();
            RestartLevel();
        }
    }
    public void Die()
    {
        AudioManager.instance.PlaySFX("Die");
        rb.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("Die");
        gameObject.GetComponent<Player_Movement>().enabled = false;
        StartCoroutine(RestartAfterAnimation());
    }
    private IEnumerator RestartAfterAnimation()
    {
        yield return new WaitForSeconds(0.8f);
        RestartLevel();
    }
    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
