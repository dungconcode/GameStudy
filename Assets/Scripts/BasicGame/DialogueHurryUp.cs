using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
public class DialogueHurryUp : MonoBehaviour
{
    public static DialogueHurryUp instance;
    [SerializeField] Animator mouthSpeak;
    [SerializeField] private TextMeshProUGUI textComponent;
    private string[] dialogue = {"Hurry Up!!!!"};
    private int index = 0;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        StartCoroutine(TypeText());
    }
    public IEnumerator TypeText()
    {
        if(gameObject.activeSelf == true)
        {
            mouthSpeak.SetBool("MouthSpeaking", true);
            textComponent.text = dialogue[index];
            yield return new WaitForSeconds(2f);
            mouthSpeak.SetBool("MouthSpeaking", false);
        }
        
        
    }
}
