using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageManager : MonoBehaviour
{
    [Header("Image Level")]
    public GameObject imageLevel;
    [SerializeField] private GameObject[] imageLevels;
    [SerializeField] private float imageLevelWidth;

    [SerializeField] private GameObject LoadScreenPrefabs;
    private void Start()
    {
        LoadScreenPrefabs.SetActive(false);
        imageLevelWidth = imageLevel.transform.childCount;
        imageLevels = new GameObject[(int)imageLevelWidth];
        for (int i = 0; i < imageLevelWidth; i++)
        {
            imageLevels[i] = imageLevel.transform.GetChild(i).gameObject;
        }
    }
    private void Update()
    {
        if(ButtonScreenManager.instance.isPlayClicked)
        {
            LoadScreenPrefabs.SetActive(true);
            for(int i = 0; i < imageLevelWidth; i++)
            {
                imageLevels[i].SetActive(false);
            }
        }
        else
        {
            for(int i = 0; i < imageLevelWidth; i++)
            {
                imageLevels[i].SetActive(true);
            }
        }
    }
}
