using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using DG.Tweening;
using UnityEngine.SceneManagement; 
public class ScreenManager : MonoBehaviour
{
    [SerializeField] private Image canclePick;
    [SerializeField] private Image loserScreen;
    [SerializeField] private Image winScreen;
    [SerializeField] private Image dangerousScreen;

    private Vector3 targetPosition;
    private float speed = 2000f;

    
    private void OnEnable()
    {
        canclePick.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(false);
        loserScreen.gameObject.SetActive(false);
        dangerousScreen.gameObject.SetActive(false);
        winScreen.rectTransform.anchoredPosition = new Vector2(-1096f, 43f);
    }
    
    void Update()
    {
        if(GameManager.instance.isWin && !GameManager.instance.isLose)
        {
            //StartCoroutine(TimeDeLay(1.5f));
            StartCoroutine(TimeDelayAfterWin(1.5f));
        }
        else if(GameManager.instance.isLose && !GameManager.instance.isWin)
        {
            //StartCoroutine(TimeDeLay(1f));
            StartCoroutine(TimeDelayAfterLose(1f));
        }
        if(TimeReduce.instance.currentTime < 10f)
        {
            dangerousScreen.gameObject.SetActive(true);
        }
        if(GameManager.instance.isLose || GameManager.instance.isWin)
        {
            dangerousScreen.gameObject.SetActive(false);
        }
    }
    private IEnumerator TimeDeLay(float delay)
    {
        yield return new WaitForSeconds(delay);
    }
    private IEnumerator TimeDelayAfterWin(float delay)
    {
        yield return new WaitForSeconds(delay);
        canclePick.gameObject.SetActive(true);
        winScreen.gameObject.SetActive(true);
        targetPosition = new Vector3(0, 43f, 0);
        winScreen.rectTransform.anchoredPosition = Vector3.MoveTowards(winScreen.rectTransform.anchoredPosition, targetPosition, speed * Time.deltaTime);
        //winScreen.rectTransform.DOAnchorPos(targetPosition, speed);

    }
    private IEnumerator TimeDelayAfterLose(float delay)
    {
        yield return new WaitForSeconds(delay);
        canclePick.gameObject.SetActive(true);
        loserScreen.gameObject.SetActive(true);
        //loserScreen.rectTransform.DOAnchorPos(targetPosition, speed);
        targetPosition = new Vector3(0, 43f, 0);
        loserScreen.rectTransform.anchoredPosition = Vector3.MoveTowards(loserScreen.rectTransform.anchoredPosition, targetPosition, speed * Time.deltaTime);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
}
