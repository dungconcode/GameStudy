using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UnlockLevel : MonoBehaviour
{
    //View
    public static UnlockLevel instance;
    private int levelToUnlock;
    [SerializeField] private GameObject content;
    public Button[] levelButton;

    private void Awake()
    {
        instance = this;
        int unLockLevel = PlayerPrefs.GetInt("UnlockLevel", 1);
        levelToUnlock = content.transform.childCount;
        levelButton = new Button[levelToUnlock];
        for (int i = 0; i < levelToUnlock; i++)
        {
            levelButton[i] = content.transform.GetChild(i).GetComponent<Button>();
            levelButton[i].interactable = false;
        }
        unLockLevel = Mathf.Clamp(unLockLevel, 1, Mathf.Min(7, levelToUnlock));
        for (int i = 0; i < unLockLevel; i++)
        {
            levelButton[i].interactable = true;
        }
    }

}
