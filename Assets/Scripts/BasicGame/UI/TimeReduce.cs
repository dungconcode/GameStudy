using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class TimeReduce : MonoBehaviour
{
    public static TimeReduce instance;
    [SerializeField] private GameObject dialogue;
    [SerializeField] private Image timeBar;
    private float timeLimit;
    public float currentTime;
    private bool isWaiting;

    [Header("Audio")]
    AudioManager audioManager;
    void Awake()
    {
        instance = this;
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        timeLimit = GameManager.instance.levelData.timeLimit;
        StartTime();
        dialogue.SetActive(false);
    }
    private void Update()
    {
        //Debug.Log(currentTime);
        if (currentTime > 0 && !GameManager.instance.isWin)
        {
            if (SupportButton.instance.stopButtonEnabled)
            {
                float tmp = currentTime;
                currentTime = tmp;
            }
            else
            {
                if (!isWaiting)
                {
                    StartCoroutine(DelayTime(1f));
                }
                currentTime -= Time.deltaTime;
                timeBar.fillAmount = currentTime / timeLimit;
                //DOTween.To(() => timeBar.fillAmount, x => timeBar.fillAmount = x, currentTime / timeLimit, 0.1f).SetEase(Ease.Linear);
                //Debug.Log(currentTime);
                if (Mathf.Abs(currentTime - 10f) < 0.1f && !GameManager.instance.isWin)
                {
                    StartCoroutine(AudioTime());
                    StartCoroutine(DelayDialogue());
                    StartCoroutine(DialogueHurryUp.instance.TypeText());
                }

            }

        }
        else if (GameManager.instance.isWin && currentTime > 0)
        {
            float min = Mathf.Floor(currentTime);
            StopAllCoroutines();
            //Debug.Log(min);
        }
    }
    private void StartTime()
    {
        currentTime = timeLimit;
        isWaiting = false;
    }
    public float CurrentTime()
    {
        return currentTime;
    }

    private IEnumerator DelayTime(float time)
    {

        yield return new WaitForSeconds(time);
        currentTime = timeLimit;
        isWaiting = true;
    }

    private IEnumerator DelayDialogue()
    {
        dialogue.SetActive(true);
        yield return new WaitForSeconds(3f);
        dialogue.SetActive(false);
    }
    IEnumerator AudioTime()
    {
        while (currentTime > 0 && currentTime <= 10f)
        {
            audioManager.PlayTouch(audioManager.timeReduce); // Phát âm thanh
            yield return new WaitForSeconds(2f); // Phát mỗi 2 giây, tránh spam
        }
    }
}
