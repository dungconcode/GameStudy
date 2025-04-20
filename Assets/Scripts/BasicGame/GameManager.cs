using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.ComponentModel;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("AddLevelData")]
    public LevelData levelData;

    [Header("Pipe Holder")]
    public GameObject pipeHolder;
    public GameObject[] pipePrefabs;
    public float totalPipe;
    public float correctPipe = 0;

    [Header("Pipe Trash")]
    [SerializeField] private GameObject pipeHolderTrash;
    private float totalPipeTrash;
    [SerializeField]private GameObject[] pipeTrashPrefabs;




    [Header("StepPipe")]
    public int stepPipe = 1;
    public int stepLimit;

    [Header("Time Limit")]
    private float timeLimit;
    private float currentTime;

    [Header("GenMap")]
    public int width;
    public int height;


    [Header("CheckWin")]
    public bool isWin = false;
    public bool isLose = false;

    [Header("Audio")]
    AudioManager audioManager;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        pipeHolder = GameObject.Find("PipeTotal");
        
        pipeHolderTrash = GameObject.Find("PipeTrash");
        
        AddValue();
        
    }
    private void Start()
    {
        
        stepLimit = levelData.stepLimit;
        StartTime();
        totalPipe = pipeHolder.transform.childCount;
        pipePrefabs = new GameObject[(int)totalPipe];
        for(int i = 0; i < totalPipe; i++)
        {
            pipePrefabs[i] = pipeHolder.transform.GetChild(i).gameObject;
        }

        totalPipeTrash = pipeHolderTrash.transform.childCount;
        pipeTrashPrefabs = new GameObject[(int)totalPipeTrash];
        for(int i = 0; i < totalPipeTrash; i++)
        {
            pipeTrashPrefabs[i] = pipeHolderTrash.transform.GetChild(i).gameObject;
        }

    }

    public void MoveCorrect()
    {
        correctPipe++;
        if(correctPipe == totalPipe && currentTime >= 0)
        {
            //Debug.Log("You Win");
            if(totalPipeTrash > 0)
            {
                for (int i = 0; i < totalPipeTrash; i++)
                {
                    Color color = pipeTrashPrefabs[i].GetComponent<SpriteRenderer>().color;
                    Color targetColor = new Color(color.r, color.g, color.b, 0f);
                    pipeHolderTrash.transform.GetChild(i).GetComponent<SpriteRenderer>().DOColor(targetColor, 1.5f);
                    //pipeTrashPrefabs[i].GetComponent<SpriteRenderer>().color = Color.Lerp(color,targetColor,0.8f);
                }
            }
            isWin = true;
            audioManager.PlayTouch(audioManager.win);
            UnLockLevel();
        }
       
    }
    public void MoveWrong()
    {

        correctPipe--;

    }
    private void Update()
    {
        currentTime = TimeReduce.instance.CurrentTime();
        if(currentTime <= 0)
        {
            Debug.Log("You Lose");
            isLose = true;
            isWin = false;
        }
    }
    private void StartTime()
    {
        currentTime = timeLimit;
    }
    private void AddValue()
    {
        if (levelData != null)
        {
            width = levelData.width;
            height = levelData.height;
            timeLimit = levelData.timeLimit;
        }
        else
        {
            Debug.LogError("LevelData is not assigned!");
        }
    }
    private void ClearPipeHolder()
    {
        foreach (Transform child in pipeHolder.transform)
        {
            Destroy(child.gameObject);
        }
    }
    private void ClearPipeTrash()
    {
        foreach (Transform child in pipeHolderTrash.transform)
        {
            Destroy(child.gameObject);
        }
    }
    public void RestartGame()
    {
        ClearPipeHolder();
        ClearPipeTrash();
        pipeHolderTrash.SetActive(true);
        isWin = false;
        isLose = false;
        correctPipe = 0;
        StartTime();
    }

    void UnLockLevel()
    {
        if(SceneManager.GetActiveScene().buildIndex >= PlayerPrefs.GetInt("ReachedIndex"))
        {
            PlayerPrefs.SetInt("ReachedIndex", SceneManager.GetActiveScene().buildIndex + 1);
            PlayerPrefs.SetInt("UnlockLevel", PlayerPrefs.GetInt("UnlockLevel",1) + 1);
            PlayerPrefs.Save();
        }
    }
}
