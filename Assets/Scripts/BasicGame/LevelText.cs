using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelText : MonoBehaviour
{
    private Text levelTxT;
    // Start is called before the first frame update
    void Start()
    {
        levelTxT = GetComponent<Text>();
        StartLevelTxT();
    }
    void StartLevelTxT()
    {
        levelTxT.text = "Level " + Mathf.FloorToInt(GameManager.instance.levelData.levelNumber + 1);
    }
}
