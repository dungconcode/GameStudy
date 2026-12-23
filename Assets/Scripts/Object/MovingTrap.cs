using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingTrap : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject[] pointToMove;
    private int currentPoint = 0;
    private float speed = 2f;
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Vector2.Distance(transform.position, pointToMove[currentPoint].transform.position) < 0.1f)
        {
            currentPoint++;
            if (currentPoint >= pointToMove.Length)
            {
                currentPoint = 0;
            }
            
        }
        if (currentPoint == 1)
        {
            anim.SetBool("Blink", true);
            speed = 6f;
        }
        else if (currentPoint == 0)
        {
            speed = 2f;
            anim.SetBool("Blink", false);
        }
        transform.position = Vector2.MoveTowards(transform.position, pointToMove[currentPoint].transform.position, speed * Time.deltaTime);
    }
}
