using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GameObject victoryScreen;
    private void Start()
    {
        victoryScreen.gameObject.SetActive(true);
    }
    public void NextClick()
    {
        victoryScreen.gameObject.SetActive(false);
    }
    public void VictoryClick()
    {
        victoryScreen.gameObject.SetActive(true);
    }
    public void HomeClick()
    {
        SceneManager.LoadScene("StartScreen");
    }
    public void QuitGame()
    {
        PlayerPrefs.DeleteAll();
        int tmp = PlayerPrefs.GetInt("UnlockedLevel", 0);
        Debug.Log(tmp);
    }
}
