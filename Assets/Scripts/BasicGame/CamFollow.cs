using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    private float width;
    private float height;
    private float spacing;

    private void Start()
    {
        //Debug.Log(genMap.Spacing);
        width = (GameManager.instance.width - 1);
        height = (GameManager.instance.height - 1);
        spacing = (0.9f - 0.1f * (width - 3)) - 0.037f;
        //Debug.Log(width * spacing + " " + height * spacing);
        transform.position = new Vector3(width * spacing / 2, height * spacing / 2, -10);
    }
}
