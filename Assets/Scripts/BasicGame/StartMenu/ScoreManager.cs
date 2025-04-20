using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    //[SerializeField] private TextMeshProUGUI[] totalScoreText;
    [SerializeField] private GameObject[] starManager;
    private void Start()
    {
        /*for(int i = 0; i < totalScoreText.Length; i++)
        {
            totalScoreText[i].text = PlayerPrefs.GetInt("Star" + (i+1).ToString(), 0).ToString();
        }*/
        for(int i = 0; i < starManager.Length;i++)
        {
            int star = PlayerPrefs.GetInt("Star" + (i).ToString(), 0);
            if(star == 3)
            {
                    starManager[i].transform.GetChild(2).gameObject.SetActive(true);
                
            }
            else if(star == 2)
            {
              
                        starManager[i].transform.GetChild(1).gameObject.SetActive(true);
                
            }
            else if(star == 1)
            {
                        starManager[i].transform.GetChild(0).gameObject.SetActive(true);
                
            }
        }
    }
    public void ResetStar()
    {
        PlayerPrefs.DeleteAll();
    }
}
