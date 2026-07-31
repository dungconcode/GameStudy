using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node 
{
    public bool isWalkable;
    public Vector3Int girdPosition;
    public Node parentNode;

    public int gCost;
    public int hCost;
    public int fCost
    {
        get
        {
            return (gCost + hCost);
        }
    }

    public Node(bool isWalkable, Vector3Int girdPosition)
    {
        this.isWalkable = isWalkable;
        this.girdPosition = girdPosition;
    }
}
