using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class PauseScreen : MonoBehaviour
{
    public static PauseScreen instance;
    public bool isPause = false;
    //[SerializeField] private Image canclePick;
    [SerializeField] private Image pauseScreen;
    [SerializeField] private Image pauseImage;
    [SerializeField] private Button pauseButton2;

    private void Awake()
    {
        instance = this;
        pauseScreen.gameObject.SetActive(false);
        //canclePick.gameObject.SetActive(false);
        //pauseButton2 = GetComponent<Button>();
    }
    private void Update()
    {
        if (GameManager.instance.isWin || GameManager.instance.isLose)
        {
            pauseImage.color = new Color(1f, 1f, 1f, 0.3f);
            pauseButton2.interactable = false;
        }
        
    }
    public void PauseGame()
    {
        if(GameManager.instance.isWin || GameManager.instance.isLose)
        {
            pauseImage.color = new Color(1f, 1f, 1f, 0.3f);
            return;  
        }
        isPause = true;
        Time.timeScale = 0;
        //canclePick.gameObject.SetActive(true);
        pauseScreen.gameObject.SetActive(true);
        pauseImage.color = new Color(1f, 1f, 1f, 0.3f);
        //pauseButton2.interactable = false;

    }
    public void ResumeGame()
    {
        isPause = false;
        Time.timeScale = 1;
        //canclePick.gameObject.SetActive(false);
        pauseScreen.gameObject.SetActive(false);
        pauseImage.color = new Color(1f, 1f, 1f, 1f);
        //pauseButton2.interactable = true;
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //Application.LoadLevel(Application.loadedLevel);
        //GameManager.instance.correctPipe = 0;
        GameManager.instance.RestartGame();
    }
    public void MenuGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
}
