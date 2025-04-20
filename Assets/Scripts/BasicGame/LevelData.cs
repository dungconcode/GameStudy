using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Level")] 
public class LevelData : ScriptableObject
{
    public int width;
    public int height;
    public int timeLimit;
    public int stepLimit;
    public int levelNumber;
}
