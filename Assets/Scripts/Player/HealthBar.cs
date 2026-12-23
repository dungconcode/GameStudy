using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField]private Health healthPlayer;
    [SerializeField]private Image currentHealth;
    [SerializeField]private Image totalHealth;

    private void Start()
    {
        totalHealth.fillAmount = healthPlayer.currentHealth / 10f;
    }
    private void Update()
    {
        currentHealth.fillAmount = healthPlayer.currentHealth / 10f;
    }
}
