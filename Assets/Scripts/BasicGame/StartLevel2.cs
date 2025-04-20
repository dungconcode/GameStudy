using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class StartLevel2 : MonoBehaviour
{
    private Animator anim;
    private Color color;

    void Start()
    {

        anim = GetComponent<Animator>();
        color = GetComponent<Image>().color;
    }
    void Update()
    {
        StartCoroutine(StartLevel());
    }
    IEnumerator StartLevel()
    {
        anim.SetTrigger("StartLevel");
        yield return new WaitForSeconds(2f);
        color.a = 0f;
        //yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
    }
}
