using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartLevel_Animation : MonoBehaviour
{

    private Animator anim;
    [SerializeField] private GameObject dialogueText;
    private Color color;

    void Start()
    {
        
        dialogueText.SetActive(false);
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
        yield return new WaitForSeconds(0.2f);
        dialogueText.SetActive(true);
        gameObject.SetActive(false);
    }
}
