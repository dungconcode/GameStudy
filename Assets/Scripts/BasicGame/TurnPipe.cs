using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnPipe : MonoBehaviour
{
    //private float[] rotation = { 0, 90, 180, 270 };
    public float[] correctrotation;
    [SerializeField] private int type;
    public bool isCorrect = false;
    private GameManager manager;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Start()
    {
        manager = GameObject.Find("GameManager").GetComponent<GameManager>();
        //int ran = Random.Range(0, 4);
        //transform.Rotate(0, 0, rotation[ran]);
        type = correctrotation.Length;
        if (type == 2)
        {
            if (Mathf.Round(transform.eulerAngles.z) == correctrotation[0] || Mathf.Round(transform.eulerAngles.z) == correctrotation[1])
            {
                isCorrect = true;
                manager.MoveCorrect();
            }
            else if (isCorrect)
            {
                isCorrect = false;
                manager.MoveWrong();
            }
        }
        else if(type == 1)
        {
            if (Mathf.Round(transform.eulerAngles.z) == correctrotation[0])
            {
                isCorrect = true;
                manager.MoveCorrect();
            }
            else if (isCorrect)
            {
                isCorrect = false;
                manager.MoveWrong();
            }
        }
        else if(type == 4)
        {
            if (Mathf.Round(transform.eulerAngles.z) == correctrotation[0] || Mathf.Round(transform.eulerAngles.z) == correctrotation[1] || Mathf.Round(transform.eulerAngles.z) == correctrotation[2] || Mathf.Round(transform.eulerAngles.z) == correctrotation[3])
            {
                isCorrect = true;
                manager.MoveCorrect();
            }
            else if (isCorrect)
            {
                isCorrect = false;
                manager.MoveWrong();
            }
        }
    }
    private void OnMouseDown()
    {
        if(GameManager.instance.isWin || GameManager.instance.isLose)
        {
            return;
        }
        if(!PauseScreen.instance.isPause)
        {
            transform.Rotate(0, 0, 90);
            audioManager.PlayTouch(audioManager.touch);
        }
        GameManager.instance.stepPipe += 1;
        //Debug.Log(Mathf.Round(transform.eulerAngles.z));
        CheckRotation();
        
    }
    private void CheckRotation()
    {
        if (type == 2)
        {
            if (Mathf.Round(transform.eulerAngles.z) == Mathf.Abs(correctrotation[0]) && !isCorrect || (int)Mathf.Round(transform.eulerAngles.z) == correctrotation[1] && !isCorrect)
            {
                isCorrect = true;
                manager.MoveCorrect();

            }
            else if (isCorrect)
            {
                isCorrect = false;
                manager.MoveWrong();
            }
        }
        else if (type == 1)
        {
            if (Mathf.Round(transform.eulerAngles.z) == correctrotation[0] && !isCorrect)
            {
                isCorrect = true;
                manager.MoveCorrect();
            }
            else if (isCorrect)
            {
                isCorrect = false;
                manager.MoveWrong();
            }
        }
    }
}
