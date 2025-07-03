using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingButton : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;
    private Player_Movement cancleplayermove;
    private void Awake()
    {
        cancleplayermove = FindObjectOfType<Player_Movement>();
    }
    // Start is called before the first frame update
    void Start()
    {
        settingPanel.SetActive(false);
        cancleplayermove.enabled = true; // Enable player movement
        Time.timeScale = 1; // Pause the game
    }
    public void OpenSettingPanel()
    {
        settingPanel.SetActive(true);
        cancleplayermove.enabled = false; // Disable player movement
        Time.timeScale = 0; // Pause the game
    }
    public void CloseSettingPanel()
    {
        settingPanel.SetActive(false);
        cancleplayermove.enabled = true; // Enable player movement
        Time.timeScale = 1; // Pause the game
    }
    public void QuitGame()
    {
        SceneManager.LoadScene("StartScreen");
    }
    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
