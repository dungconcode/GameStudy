using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    [SerializeField] private Health healthPlayer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(healthPlayer.currentHealth < healthPlayer.startingHealth)
            {
                healthPlayer.Heal(1);
                gameObject.SetActive(false);
            }
            else
            {
                return;
            }
        }
    }
}
