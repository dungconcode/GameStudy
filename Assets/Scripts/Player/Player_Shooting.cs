using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Shooting : MonoBehaviour
{
    public static Player_Shooting instance;
    [Header("Player Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    public bool isShooting = false;
    public int bulletIndex = 6;
    private Animator anim;
    private void Awake()
    {
        instance = this;
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        Attack();
    }
    private void Attack()
    {
        if (Input.GetKeyDown(KeyCode.K) && !isShooting && bulletIndex > 0)
        {
            isShooting = true;
            AudioManager.instance.PlaySFX("Shooting");
            anim.SetTrigger("shoot");
            bulletIndex--;
        }
    }
    public void ShootBullet()
    {
        float direction = transform.localScale.x;
        Vector3 spawnPosition = new Vector3(transform.position.x + 0.65f * direction, transform.position.y, transform.position.z);
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);

        if (direction < 0)
        {
            bullet.transform.localRotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            bullet.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }
    public void EndShooting()
    {
        isShooting = false;
    }
}
