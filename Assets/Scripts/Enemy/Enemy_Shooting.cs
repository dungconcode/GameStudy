using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Shooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private Animator anim;
    private float nextFireTime = 0f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if(Time.time >= nextFireTime && gameObject != null)
        {
            StartCoroutine(Shooting());
            nextFireTime = Time.time + 2f;
        }
    }
    private IEnumerator Shooting()
    {
        anim.SetBool("EnemyShooting", true);
        yield return new WaitForSeconds(0.6f);
        anim.SetBool("EnemyShooting", false);
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

    }
}
