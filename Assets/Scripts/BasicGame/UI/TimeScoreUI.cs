using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class TimeScoreUI : MonoBehaviour
{

    [Header("TimeScore")]
    [SerializeField] private TextMeshProUGUI timeScoreText;
    [SerializeField] private TextMeshProUGUI stepNumber;
    private float timeScore = 0;
    private float step = 1;
    private float tweenDuration = 2f;

    [Header("StampAnimation")]
    [SerializeField] private Animator stampAnimation;
    private bool isStamping = false;

    [Header("Star")]
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;
    private int star = 0;

    private void Awake()
    {
        DOTween.SetTweensCapacity(5000, 50);
    }

    void Start()
    {
        stampAnimation.gameObject.SetActive(false);
        star1.gameObject.SetActive(false);
        star2.gameObject.SetActive(false);
        star3.gameObject.SetActive(false);
        
    }
    void Update()
    {
        
        if (GameManager.instance.isWin && TimeReduce.instance.currentTime > 0)
        {
            StartCoroutine(DelayScore());
        }
    }
    private void UpdateTimeScore()
    {
        DOTween.To(() => timeScore, x => timeScore = x, Mathf.Round(TimeReduce.instance.currentTime), tweenDuration);
        timeScoreText.text = Mathf.FloorToInt(timeScore).ToString() + " s"; 
    }
    private void UpdateStepNumber()
    {
        DOTween.To(() => step, x => step = x, Mathf.Round(GameManager.instance.stepPipe), tweenDuration);
        stepNumber.text = Mathf.FloorToInt(step + 1).ToString() + " steps";
    }
    IEnumerator DelayScore()
    {
        yield return new WaitForSeconds(0.5f);
        UpdateTimeScore();
        UpdateStepNumber();
    }
    private void LateUpdate()
    {
        if(!isStamping)
        {
            stampAnimation.gameObject.SetActive(true);
            StartCoroutine(DelayStar());
            GetStar();
        }
        else
        {
            stampAnimation.gameObject.SetActive(false);
        }
        
    }
    IEnumerator DelayStar()
    {
        
        yield return new WaitForSeconds(2.4f);
        //Debug.Log("Step: " + step);
        //Debug.Log("Time: " + timeScore);
        stampAnimation.SetTrigger("Stampping");
        
        if (step <= GameManager.instance.levelData.stepLimit + 3 && timeScore >= GameManager.instance.levelData.timeLimit / 2)
        {
            yield return new WaitForSeconds(1f);
            star3.gameObject.SetActive(true);
            star = 3;
        }
        else if(step <= GameManager.instance.levelData.stepLimit + 7 && timeScore >= GameManager.instance.levelData.timeLimit / 3)
        {
            yield return new WaitForSeconds(1f);
            star2.gameObject.SetActive(true);
            star = 2;
        }
        else 
        {
            yield return new WaitForSeconds(1f);
            star1.gameObject.SetActive(true);
            star = 1;
        }
        yield return new WaitForSeconds(1.04f);
        isStamping = true;
    }
    private void GetStar()
    {
        if(star > PlayerPrefs.GetInt("Star" + GameManager.instance.levelData.levelNumber, 0))
        {
            PlayerPrefs.SetInt("Star" + GameManager.instance.levelData.levelNumber, star);
            Debug.Log("Star: " + PlayerPrefs.GetInt("Star" + GameManager.instance.levelData.levelNumber, 0));
        }
    }
    
}
