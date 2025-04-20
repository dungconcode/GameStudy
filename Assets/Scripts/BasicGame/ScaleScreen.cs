using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleScreen : MonoBehaviour
{
    void Start()
    {
        Screen.SetResolution(540, 960, false);
        Screen.fullScreenMode = FullScreenMode.Windowed;
    }

}
