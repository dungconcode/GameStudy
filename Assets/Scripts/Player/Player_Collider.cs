using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Collider : MonoBehaviour
{
    private GameObject item;
    [SerializeField]private GameObject fakeCandy;
    [SerializeField] private Image candyBar;
    private GameObject playerMove;
    private Player_Life playlife;
    private Color originalColor;
    private void Awake()
    {
        playlife = GetComponent<Player_Life>();
        Player_Life.instance = playlife;
        item = GameObject.FindGameObjectWithTag("Item");
        playerMove = GameObject.Find("Player");
        candyBar.gameObject.SetActive(false);
        if (playerMove != null)
        {
            originalColor = playerMove.GetComponent<SpriteRenderer>().color;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap") || collision.gameObject.CompareTag("Enemy"))
        {
            playlife.Die();
        }
        else if (collision.gameObject.CompareTag("BulletEnemy"))
        {
            Destroy(collision.gameObject);
            playlife.Die();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Item"))
        {
            AudioManager.instance.PlaySFX("coin");
            Destroy(item);
            candyBar.gameObject.SetActive(true);
        }
        if (collision.gameObject.CompareTag("FakeCandy"))
        {
            playlife.Die();
            Destroy(fakeCandy);
        }
        if (collision.gameObject.CompareTag("Clock"))
        {
            StartCoroutine(StopTIme(3f));
            Destroy(collision.gameObject);
            
        }
        if (collision.CompareTag("Bullet"))
        {
            if(Player_Shooting.instance.bulletIndex < 6)
            {
                AudioManager.instance.PlaySFX("coin");
                Destroy(collision.gameObject);
                Player_Shooting.instance.bulletIndex++;
            }
        }
    }
    IEnumerator StopTIme(float _time)
    {
        SpriteRenderer sr = playerMove.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.blue;
        }
        Time.timeScale = 0f;
        playerMove.GetComponent<Player_Movement>().enabled = false; // Disable player movement
        yield return new WaitForSecondsRealtime(_time);
        Time.timeScale = 1f;
        playerMove.GetComponent<Player_Movement>().enabled = true; // Enable player movement
        if (sr != null)
        {
            sr.color = originalColor;
        }
    }
}
