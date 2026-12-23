using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ItemConect : MonoBehaviour
{
    [SerializeField]private Image imageItem;
    [SerializeField]private CollisionObject collisionObject;
    void Start()
    {
        imageItem.enabled = false;
    }
    void Update()
    {
        if (collisionObject.IsPickable)
        {
            imageItem.enabled = true;
        }
    }
}
