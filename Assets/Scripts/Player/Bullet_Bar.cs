using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bullet_Bar : MonoBehaviour
{
    [SerializeField]private Image bulletBar;
    [SerializeField]private Player_Shooting playerShooting;
    private void Start()
    {
        
        playerShooting = Player_Shooting.instance;
    }
    private void Update()
    {
        bulletBar.fillAmount = (float)playerShooting.bulletIndex / 6f;
    }
}
