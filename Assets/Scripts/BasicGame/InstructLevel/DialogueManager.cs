using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Runtime.CompilerServices;

public class DialogueManager : MonoBehaviour
{
    
    public static DialogueManager instance;

    [SerializeField] private TextMeshProUGUI textComponent;

    [Header("PipeTotal")]
    [SerializeField] private GameObject pipeTotal;
    [SerializeField] private GameObject[] pipeTotalPrefabs;
    private float totalPipeTotal;

    [Header("Dialogue Lines")]
    private string[] lines = {
    "Hello! I am AI of GCC club. \nMy mission is to help you hack information of PTIT organization.",
    "First click on the tube to rotate it. \nMake a correct connection and you will pass the level.",
    "Next, some levels you will get help from the club",
    "First is the hacking machine, it helps you see the correct pipeline.",
    "",
    "Next to it is a black box that will help you stop time.\nThis black box helps you stop in 1 second",
    "Remember, finish as soon as possible.",
    "Finally, the hammer tool will help you decode any pipe.",
    ""};


    [Header("Text Speed")]
    public float textSpeed = 0.005f;
    public int currentLine;

    [Header("CancleButton")]
    [SerializeField] private Button PauseButton;
    [SerializeField] private Button PipeCorrect;
    [SerializeField] private Button PipeRandom;
    [SerializeField] private Button StopTime;

    [Header("Image")]
    private Image image;
    [SerializeField] private Image ScreenInstruct;
    [SerializeField] private Image SupportScreen;

    [Header("Mouth")]
    [SerializeField] private Animator animMouthSpeak;

    private void Awake()
    {
        instance = this;
        image = GetComponent<Image>();
        ScreenInstruct.gameObject.SetActive(false);
        SupportScreen.gameObject.SetActive(false);
    }
    private void Start()
    {
        pipeTotal = GameObject.Find("PipeTotal");
        textComponent.text = string.Empty;
        StartText();
        totalPipeTotal = pipeTotal.transform.childCount;
        pipeTotalPrefabs = new GameObject[(int)totalPipeTotal];


        for(int i = 0; i < totalPipeTotal; i++)
        {
            pipeTotalPrefabs[i] = pipeTotal.transform.GetChild(i).gameObject;
        }


        PipeCorrect.onClick.AddListener(OnPipeCorrectButtonClicked);
        StopTime.onClick.AddListener(OnStopTimeButtonClicked);
        PipeRandom.onClick.AddListener(OnPipeRandomButtonClicked);
    }

    private void OnPipeCorrectButtonClicked()
    {
        if(currentLine == 3 && SupportButton.instance.pipeCorrectButton.interactable == false)
        {
            currentLine = 4;
            textComponent.text = string.Empty;
            StartCoroutine(TypeText());
            image.color = new Color(1f, 1f, 1f, 0f);
        }
    }
    private void OnStopTimeButtonClicked()
    {
        if (currentLine == 5 && SupportButton.instance.stopButton.interactable == false)
        {
            SupportButton.instance.stopButton.interactable = false;
            currentLine++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeText());

        }
    }
    private void OnPipeRandomButtonClicked()
    {
        if(currentLine == 7 && SupportButton.instance.randomPipeCorrect.interactable == false)
        {
            SupportScreen.gameObject.SetActive(false);
            currentLine++;
            textComponent.text = string.Empty;
            image.color = new Color(1f, 1f, 1f, 0f);
            
        }
    }

    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            if(textComponent.text == lines[currentLine])
            {
                NextLine();
                
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[currentLine];
                animMouthSpeak.SetBool("MouthSpeaking", false);
            }
        }
        StopActive();
        StopTimeFunction();
    }

    private void StartText()
    {
        currentLine = 0;
        StartCoroutine(TypeText());
    }

    private IEnumerator TypeText()
    {
        animMouthSpeak.SetBool("MouthSpeaking", true);
        foreach (char c in lines[currentLine].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        animMouthSpeak.SetBool("MouthSpeaking", false);
    }
    
    private void NextLine()
    {
        if (currentLine < lines.Length - 1)
        {
            if(currentLine == 1)
            {
                if (pipeTotalPrefabs[0].GetComponent<TurnPipe>().isCorrect == true)
                {
                    currentLine++;
                    textComponent.text = string.Empty;
                    StartCoroutine(TypeText());
                }
            }
            else if(currentLine == 3 || currentLine == 5 || currentLine == 7)
            {
                image.color = new Color(1f, 1f, 1f, 1f);
            }
            else if(currentLine == 4)
            {
                if(!SupportButton.instance.ischeckAppear)
                {
                    currentLine++;
                    image.color = new Color(1f, 1f, 1f, 1f);
                    textComponent.text = string.Empty;
                    StartCoroutine(TypeText());
                }
            }
            else if(currentLine == 6)
            {
                if(!SupportButton.instance.stopButtonEnabled)
                {
                    currentLine++;
                    image.color = new Color(1f, 1f, 1f, 1f);
                    textComponent.text = string.Empty;
                    StartCoroutine(TypeText());
                }
            }
            else
            {
                currentLine++;
                textComponent.text = string.Empty;
                StartCoroutine(TypeText());
            }
        }
        else
        { 
            gameObject.SetActive(false);
        }
    }
    
    private void StopActive()
    {
        if (currentLine == 0)
        {
            pipeTotalPrefabs[0].GetComponent<BoxCollider2D>().enabled = false;
            pipeTotalPrefabs[1].GetComponent<BoxCollider2D>().enabled = false;
            pipeTotalPrefabs[2].GetComponent<BoxCollider2D>().enabled = false;

            PauseButton.interactable = false;
            PipeCorrect.interactable = false;
            PipeRandom.interactable = false;
            StopTime.interactable = false;
        }
        else if (currentLine == 1)
        {
            ScreenInstruct.gameObject.SetActive(true);
            StartCoroutine(DelayTurnPipe());
            //pipeTotalPrefabs[2].GetComponent<BoxCollider2D>().enabled = true;
        }
        else if(currentLine == 2)
        {
            ScreenInstruct.gameObject.SetActive(false);
            pipeTotalPrefabs[0].GetComponent<BoxCollider2D>().enabled = false;
        }
        else if(currentLine == 3)
        {
            SupportScreen.gameObject.SetActive(true);
            StartCoroutine(DelayPipeCorrect());
        }
        else if(currentLine == 4)
        {
            SupportScreen.gameObject.SetActive(false);
        }
        else if(currentLine == 5)
        {
            SupportScreen.gameObject.SetActive(true);
            StartCoroutine(DelayStopTime());
        }
        else if(currentLine == 6)
        {
            SupportScreen.gameObject.SetActive(false);
            SupportButton.instance.stopButton.interactable = false;
        }
        else if(currentLine == 7)
        {
            SupportScreen.gameObject.SetActive(true);
            StartCoroutine(DelayPipeRandom());
        }
    }
    private void StopTimeFunction()
    {
        if(currentLine < 5)
        {
            TimeReduce.instance.currentTime = GameManager.instance.levelData.timeLimit;
        }
    }

    IEnumerator DelayStopTime()
    {
        yield return new WaitForSeconds(0.3f);
        
        SupportButton.instance.stopButton.interactable = true;
    }
    IEnumerator DelayPipeRandom()
    {
        yield return new WaitForSeconds(0.3f);
        SupportButton.instance.randomPipeCorrect.interactable = true;
    }
    IEnumerator DelayPipeCorrect()
    {
        yield return new WaitForSeconds(0.3f);
        SupportButton.instance.pipeCorrectButton.interactable = true;
    }
    IEnumerator DelayTurnPipe()
    {
        yield return new WaitForSeconds(0.4f);
        pipeTotalPrefabs[0].GetComponent<BoxCollider2D>().enabled = true;
    }
}
