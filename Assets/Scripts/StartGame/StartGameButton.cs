using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameButton : MonoBehaviour
{
    [SerializeField] private GameObject selectedScreen;
    [SerializeField] private GameObject tutoScreen;
    [SerializeField] private GameObject CancleImage;

    private void Start()
    {
        selectedScreen.SetActive(false);
        tutoScreen.SetActive(false);
        CancleImage.SetActive(false);
    }
    public void StartGame()
    {
        selectedScreen.SetActive(true);
    }
    public void CancleSelected()
    {
        selectedScreen.SetActive(false);
    }
    public void QuitGame()
    {
        PlayerPrefs.DeleteAll();
        Application.Quit();
        int tmp = PlayerPrefs.GetInt("UnlockedLevel", 0);
        Debug.Log(tmp);
    }
    public void Help()
    {
        tutoScreen.SetActive(true);
        CancleImage.SetActive(true);
    }
    public void CloseHelp()
    {
        tutoScreen.SetActive(false);
        CancleImage.SetActive(false);
    }
}
