using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    public static Health instance;
    public float startingHealth;
    public float currentHealth { get; set; }
    private void Awake()
    {
        instance = this;
        currentHealth = startingHealth;
    }
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth); // Clamp the health to be between 0 and startingHealth
        if (currentHealth <= 0)
        {
            Debug.Log("Player is dead");
        }
    }
    public void Heal(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth + damage, 0, startingHealth);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            TakeDamage(1);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Heart"))
        {
            if(currentHealth < startingHealth)
            {
                Heal(1);
                Destroy(collision.gameObject);
            }
            else
            {
                return;
            }
            
        }
    }
}
