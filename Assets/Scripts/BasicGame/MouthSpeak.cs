using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouthSpeak : MonoBehaviour
{
    public static MouthSpeak instance;
    public Animator animMouthSpeak;
    void Start()
    {
        animMouthSpeak = GetComponent<Animator>();
    }
    private void Update()
    {
        
    }

    public IEnumerator MouthSpeakAnimation()
    {
        animMouthSpeak.SetBool("MouthSpeaking", true);
        yield return new WaitForSeconds(1f);
        animMouthSpeak.SetBool("MouthSpeaking", false);
    }
}
