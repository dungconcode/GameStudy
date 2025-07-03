using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Viruss_Shotting : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private float time = 0;
    private Animator anim;
    private void Start()
    {
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);
        if (distance < 10f )
        {
            time += Time.deltaTime;
            if (time > 1.5f)
            {
                time = 0;
                StartCoroutine(Shooting());
            }
        }
        
    }
    private IEnumerator Shooting()
    {
        anim.SetBool("EnemyShooting", true);
        yield return new WaitForSeconds(0.6f);
        anim.SetBool("EnemyShooting", false);
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }
}
