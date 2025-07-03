using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Moving : MonoBehaviour
{
    [SerializeField] private GameObject[] EnemyPosition;
    private int currentPositionIndex = 0;
    private float speed = 2f;
    private void Update()
    {
        MoveToNextPosition();
    }
    private void MoveToNextPosition()
    {
        float turnaround = 0;
        if (Vector2.Distance(transform.position, EnemyPosition[currentPositionIndex].transform.position) < 0.1f)
        {

            currentPositionIndex++;
            if (currentPositionIndex >= EnemyPosition.Length)
            {
                currentPositionIndex = 0;
            }
            if (currentPositionIndex == 0)
            {
                turnaround = 1;
            }
            else
            {
                turnaround = -1;
            }
            gameObject.transform.localScale = new Vector3(turnaround, 1, 1);
        }
        else
        {
            Vector2 targetPosition = EnemyPosition[currentPositionIndex].transform.position;
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }
}
