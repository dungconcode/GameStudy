using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwipLevel : MonoBehaviour
{
    public static SwipLevel instance;
    [SerializeField] private GameObject scrollView;
    private float distance;
    private float[] pos;
    private float scrollPos = 0f;
    private float targetPos;
    public int levelPicker;

    private bool isMouseClick = true;
    private void Awake()
    {
        instance = this;
        levelPicker = 0;
    }

    private void Update()
    {
        pos = new float[transform.childCount];
        distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }
        if (Input.GetMouseButton(0))
        {
            //scrollPos = scrollView.GetComponent<RectTransform>().position.x / Screen.width;
            scrollPos = scrollView.GetComponent<Scrollbar>().value;
            isMouseClick = true;
        }
        else if (isMouseClick) // Chỉ tự động cuộn nếu không trong chế độ cuộn thủ công
        {
            for (int i = 0; i < pos.Length; i++)
            {
                if (scrollPos < pos[i] + (distance / 2) && scrollPos > pos[i] - (distance / 2))
                {
                    levelPicker = i;
                    targetPos = pos[i];
                }
            }
        }
        scrollView.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollView.GetComponent<Scrollbar>().value, targetPos, 0.1f);
    }
    public void NextLevel()
    {
        if(levelPicker < pos.Length - 1)
        {
            levelPicker++;
            isMouseClick = false;
            targetPos = pos[levelPicker];
            //scrollView.GetComponent<Scrollbar>().value = pos[levelPicker];
        }
    }
    public void PreviousLevel()
    {
        if(levelPicker > 0)
        {
            levelPicker--;
            isMouseClick = false;
            targetPos = pos[levelPicker];
            //scrollView.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollView.GetComponent<Scrollbar>().value, pos[levelPicker], 0.1f);
            //scrollView.GetComponent<Scrollbar>().value = pos[levelPicker];
        }
    }
}
