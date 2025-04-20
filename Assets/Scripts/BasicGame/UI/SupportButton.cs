using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using JetBrains.Annotations;

public class SupportButton : MonoBehaviour
{
    public static SupportButton instance;
    public GameObject supportButtonAni;
    private GameObject[] supportButtonAniPrefabs;
    private float totalSupportButtonAni;

    [Header("StopTime")]
    [SerializeField] private Image stopButtonImage;
    public Button stopButton;
    [SerializeField] private Animator stopButtonAnimator;
    [SerializeField] private Image disconnect;
    public bool stopButtonEnabled;

    [Header("PipeCorrect")]
    [SerializeField] private GameObject pipeCorrectToalImage;
    public Button pipeCorrectButton;
    [SerializeField] private GameObject[] pipeCorrectPrefabs;
    [SerializeField] private Animator pipeCorrectAnimator;
    private float totalPipeCorrect;
    public bool ischeckAppear;


    [Header("RandomPipeCorrect")]
    public Button randomPipeCorrect;
    [SerializeField] private GameObject[] randomPipeCorrectPrefabs;
    [SerializeField] private Animator randomPipeCorrectAnimator;
    private float totalRandomPipeCorrect;
    public bool isRandomPipeCorrect;

    AudioManager audioManager;


    private void Awake()
    {
        instance = this;
        DOTween.SetTweensCapacity(5000, 50);
        supportButtonAni.SetActive(false);
        disconnect.gameObject.SetActive(false);
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        if(GameManager.instance.levelData.levelNumber >= 1 && GameManager.instance.levelData.levelNumber < 3)
        {
            stopButton.interactable = false;
            pipeCorrectButton.interactable = false;
            randomPipeCorrect.interactable = false;
            stopButton.gameObject.SetActive(false);
            pipeCorrectButton.gameObject.SetActive(false);
            randomPipeCorrect.gameObject.SetActive(false);
        }
        else if(GameManager.instance.levelData.levelNumber == 4 || GameManager.instance.levelData.levelNumber == 3)
        {
            stopButton.interactable = true;
            pipeCorrectButton.interactable = true;
            randomPipeCorrect.interactable = false;
            stopButton.gameObject.SetActive(true);
            pipeCorrectButton.gameObject.SetActive(true);
            randomPipeCorrect.gameObject.SetActive(false);
        }
        else if(GameManager.instance.levelData.levelNumber == 5)
        {
            stopButton.interactable = true;
            pipeCorrectButton.interactable = false;
            randomPipeCorrect.interactable = true;
            stopButton.gameObject.SetActive(true);
            pipeCorrectButton.gameObject.SetActive(false);
            randomPipeCorrect.gameObject.SetActive(true);
        }
        else if(GameManager.instance.levelData.levelNumber == 6)
        {
            stopButton.interactable = true;
            pipeCorrectButton.interactable = true;
            randomPipeCorrect.interactable = true;
            stopButton.gameObject.SetActive(true);
            pipeCorrectButton.gameObject.SetActive(true);
            randomPipeCorrect.gameObject.SetActive(true);
        }
        else if(GameManager.instance.levelData.levelNumber == 0)
        {
            stopButton.interactable = true;
            pipeCorrectButton.interactable = true;
            randomPipeCorrect.interactable = true;
        }

        pipeCorrectToalImage = GameObject.Find("PipeCorrect");
        totalPipeCorrect = pipeCorrectToalImage.transform.childCount;
        pipeCorrectPrefabs = new GameObject[(int)totalPipeCorrect];
        for(int i = 0; i < totalPipeCorrect; i++)
        {
            pipeCorrectPrefabs[i] = pipeCorrectToalImage.transform.GetChild(i).gameObject;
            pipeCorrectPrefabs[i].GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f);
        }

        totalSupportButtonAni = supportButtonAni.transform.childCount;
        supportButtonAniPrefabs = new GameObject[(int)totalSupportButtonAni];
        for(int i = 0; i < totalSupportButtonAni; i++)
        {
            supportButtonAniPrefabs[i] = supportButtonAni.transform.GetChild(i).gameObject;
            supportButtonAniPrefabs[i].SetActive(false);
        }
        
    }
    public void StopTime()
    {
        audioManager.PlayTouch(audioManager.touch);
        supportButtonAni.SetActive(true);
        StartCoroutine(TimeDelay());
        Color color = stopButtonImage.color;
        color.a = 0f;
        stopButtonImage.color = color;
        stopButton.interactable = false;
    }
    
    IEnumerator TimeDelay()
    {
        yield return new WaitForSeconds(0.5f);
        stopButtonEnabled = true;
        supportButtonAniPrefabs[1].SetActive(true);
        stopButtonAnimator.SetTrigger("StopTime");
        yield return new WaitForSeconds(3.12f);
        disconnect.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        disconnect.gameObject.SetActive(false);
        stopButtonEnabled = false;
        supportButtonAniPrefabs[1].SetActive(false);
        supportButtonAni.SetActive(false);
    }

    public void PipeCorrect()
    {
        audioManager.PlayTouch(audioManager.touch);
        supportButtonAni.SetActive(true);
        StartCoroutine(PipeCorrectDelay());
        Color color = pipeCorrectButton.image.color;
        color.a = 0f;
        pipeCorrectButton.image.color = color;
        pipeCorrectButton.interactable = false;
    }
    IEnumerator PipeCorrectDelay()
    {
        ischeckAppear = true;
        supportButtonAniPrefabs[0].SetActive(true);
        pipeCorrectAnimator.SetTrigger("PipeCorrect");
        yield return new WaitForSeconds(3.05f);
        for (int i = 0; i < totalPipeCorrect; i++)
        {
            pipeCorrectPrefabs[i].SetActive(true);
            Color color = pipeCorrectPrefabs[i].GetComponent<SpriteRenderer>().color;
            Color targetColor = new Color(color.r, color.g, color.b, 0.6f);
            pipeCorrectToalImage.transform.GetChild(i).GetComponent<SpriteRenderer>().DOColor(targetColor, 1.5f);
        }
        yield return new WaitForSecondsRealtime(1f);
        for (int i = 0; i < totalPipeCorrect; i++)
        {
            Color color = pipeCorrectPrefabs[i].GetComponent<SpriteRenderer>().color;
            Color targetColor = new Color(color.r, color.g, color.b, 0f);
            pipeCorrectToalImage.transform.GetChild(i).GetComponent<SpriteRenderer>().DOColor(targetColor, 1.5f);
            if( i == totalPipeCorrect - 1)
            {
                yield return new WaitForSecondsRealtime(0.7f);
                ischeckAppear = false;
            }
        }
        supportButtonAniPrefabs[0].SetActive(false);
        //supportButtonAni.SetActive(false);
    }

    public void RandomPipe()
    {
        audioManager.PlayTouch(audioManager.touch);
        supportButtonAni.SetActive(true);
        StartCoroutine(RandomPipeDelay());
        randomPipeCorrect.interactable = false;
    }

    IEnumerator RandomPipeDelay()
    {
        isRandomPipeCorrect = true;
        supportButtonAniPrefabs[2].SetActive(true);
        randomPipeCorrectAnimator.SetTrigger("RandomPipeCorrect");
        yield return new WaitForSeconds(3.2f);
        Color color = randomPipeCorrect.image.color;
        color.a = 0f;
        randomPipeCorrect.image.color = color;
        randomPipeCorrect.interactable = false;
        totalRandomPipeCorrect = GameManager.instance.totalPipe;
        randomPipeCorrectPrefabs = new GameObject[(int)totalRandomPipeCorrect];
        for (int i = 0; i < totalRandomPipeCorrect; i++)
        {
            randomPipeCorrectPrefabs[i] = GameManager.instance.pipePrefabs[i];
            TurnPipe turnPipe = randomPipeCorrectPrefabs[i].GetComponent<TurnPipe>();
            if (!turnPipe.isCorrect)
            {
                float correct = turnPipe.correctrotation[0];
                turnPipe.transform.rotation = Quaternion.Euler(0, 0, correct);
                GameManager.instance.MoveCorrect();
                break;
            }
        }
        
        
        
        supportButtonAniPrefabs[2].SetActive(false);
        //supportButtonAni.SetActive(false);
        isRandomPipeCorrect = false;
    }
}
