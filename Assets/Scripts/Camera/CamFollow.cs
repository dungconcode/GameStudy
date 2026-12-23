using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    public Movement_Player player;

    private void Update()
    {
        transform.position = new Vector3(player.transform.position.x, player.transform.position.y + 3f, transform.position.z);
    }
}
