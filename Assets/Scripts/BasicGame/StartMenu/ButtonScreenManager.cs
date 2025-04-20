using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ButtonScreenManager : MonoBehaviour
{
    public static ButtonScreenManager instance;
    [SerializeField] private Button playButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private Button noADButton;
    private int currentlevel;
    [SerializeField] private Image optionScreen;
    public bool isPlayClicked = false;
    private bool isOptionClicked = false;
    private void Awake()
    {
        instance = this;
        optionScreen.gameObject.SetActive(false);
    }
    private void Update()
    {
        //Debug.Log(UnlockLevel.instance.levelButton[SwipLevel2.instance.levelPicker].interactable);
        currentlevel = SwipLevel2.instance.levelPicker;
        
        if(isOptionClicked)
        {
            playButton.interactable = false;
            optionButton.interactable = false;
            noADButton.interactable = false;
        }
        else
        {
            playButton.interactable = true;
            optionButton.interactable = true;
            noADButton.interactable = true;
        }
    }
    public void SkipScence()
    {
        StartCoroutine(LoadScene());
    }
    public void OptionButtonOn()
    {
        optionScreen.gameObject.SetActive(true);
        isOptionClicked = true;
    }
    public void OptionButtonOff()
    {
        optionScreen.gameObject.SetActive(false);
        isOptionClicked = false;
    }
    IEnumerator LoadScene()
    {
        
        if (UnlockLevel.instance.levelButton[currentlevel].interactable == true)
        {
            //Debug.Log("LoadScene");
            isPlayClicked = true;
            yield return new WaitForSeconds(1.8f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + currentlevel + 1);
            isPlayClicked = false;
        }
        
    }
}
