using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ScalePrefabs : MonoBehaviour
{
    private float scale = 1f;

    private void Start()
    {
        if (GameManager.instance.width > 3)
        {
            scale -= (GameManager.instance.width - 3) * 0.1f;
        }
        transform.localScale = new Vector3(scale, scale, 1);
    }
}
