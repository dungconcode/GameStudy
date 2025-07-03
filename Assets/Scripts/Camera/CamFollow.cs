using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    private Vector3 offset = new Vector3(5f,0.5f, -10);
    private void Update()
    {
        if (target.position.y < -3f)
        {
            gameObject.transform.position = new Vector3(target.transform.position.x + 5f, -1f, -10f);
        }
        if (transform.position.x <= 0)
        {
            gameObject.transform.position = new Vector3(0, transform.position.y, transform.position.z);
        }
    }
    private void FixedUpdate()
    {
        Follow();
    }
    private void Follow()
    {
        Vector3 targetPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, 0.125f);
        transform.position = targetPosition;
    }
}
