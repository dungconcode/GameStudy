using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{
    [SerializeField] private GameObject settingScreen;
    [SerializeField] private GameObject cancleImage;
    [SerializeField] private GameObject cancleHelp;

    private void Start()
    {
        settingScreen.gameObject.SetActive(false);
        cancleImage.gameObject.SetActive(false);
    }
    public void Set()
    {
        settingScreen.gameObject.SetActive(true);
        cancleImage.gameObject.SetActive(true);
        cancleHelp.gameObject.SetActive(false);
    }
    public void Cancle()
    {
        settingScreen.gameObject.SetActive(false);
        cancleImage.gameObject.SetActive(false);
    }
}
