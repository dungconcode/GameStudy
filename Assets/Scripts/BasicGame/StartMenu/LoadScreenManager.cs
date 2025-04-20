using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadScreenManager : MonoBehaviour
{
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        /*if (UnlockLevel.instance.levelButton[SwipLevel2.instance.levelPicker].interactable == true)
        {
            LoadScreenAnimation();
        }*/
        LoadScreenAnimation();
    }
    private void LoadScreenAnimation()
    {
        if(ButtonScreenManager.instance.isPlayClicked)
        {
            anim.SetTrigger("LoadScreen");
        }
    }
}
