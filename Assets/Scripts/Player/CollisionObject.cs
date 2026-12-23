using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionObject : MonoBehaviour
{
    private bool isPickable = false;

    public bool IsPickable => isPickable;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Apple"))
        {
            Destroy(collision.gameObject);
            isPickable = true;
        }
        else if(collision.gameObject.CompareTag("Trap"))
        {
            Health.instance.TakeDamage(1);
        }
    }
}
