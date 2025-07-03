using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanclePlatform : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(SetParentAfterDelay(collision.transform, transform));
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(SetParentAfterDelay(collision.transform, null));
        }
    }

    private IEnumerator SetParentAfterDelay(Transform child, Transform newParent)
    {
        yield return new WaitForEndOfFrame(); // hoặc yield return null;
        child.SetParent(newParent);
    }

}
