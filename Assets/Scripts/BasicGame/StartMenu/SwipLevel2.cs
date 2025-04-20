using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwipLevel2 : MonoBehaviour
{
    public static SwipLevel2 instance;
    [SerializeField] private GameObject scrollView;
    [SerializeField] private GameObject NextButton;
    [SerializeField] private GameObject PreviousButton;

    private float distance;
    private float[] pos;
    private float scrollPos = 0f;
    private float targetPos;
    public int levelPicker;
    public bool isMouseClick = true;
    private void Awake()
    {
        DOTween.SetTweensCapacity(5000, 50);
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
            scrollPos = scrollView.GetComponent<Scrollbar>().value;
            isMouseClick = true;
        }
        else if(isMouseClick)
        {
            for (int i = 0; i < pos.Length; i++)
            {
                if (scrollPos < pos[i] + (distance / 2) && scrollPos > pos[i] - (distance / 2))
                {

                    scrollView.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollView.GetComponent<Scrollbar>().value, pos[i], 0.1f);

                    levelPicker = i;
                }
            }

        }
        for(int i = 0; i < pos.Length; i++)
        {
            if (i == levelPicker)
            {
                transform.GetChild(i).GetComponent<Image>().color = new Color(1, 1, 1, Mathf.Lerp(transform.GetChild(i).GetComponent<Image>().color.a, 1f, 0.1f));
            }
            else
            {
                transform.GetChild(i).GetComponent<Image>().color = new Color(1, 1, 1, Mathf.Lerp(transform.GetChild(i).GetComponent<Image>().color.a, 0.5f, 0.1f));
            }
        }


        if(levelPicker == 0)
        {
            PreviousButton.SetActive(false);
        }
        else
        {
            PreviousButton.SetActive(true);
        }

        if(levelPicker == pos.Length - 1)
        {
            NextButton.SetActive(false);
        }
        else
        {
            NextButton.SetActive(true);
        }
        //Debug.Log(levelPicker);
    }
    public void NextLevel()
    {
        if (levelPicker < pos.Length - 1)
        {
            levelPicker++;
            isMouseClick = false;
            targetPos = pos[levelPicker];

            // Tạo hiệu ứng cuộn mượt mà với tốc độ nhanh hơn
            StartCoroutine(SmoothScrollToTarget(targetPos));
            transform.GetChild(levelPicker).GetComponent<Image>().color = new Color(1, 1, 1, 1);
        }
        
    }

    public void PreviousLevel()
    {
        if (levelPicker > 0)
        {
            levelPicker--;
            isMouseClick = false;
            targetPos = pos[levelPicker];

            // Tạo hiệu ứng cuộn mượt mà với tốc độ nhanh hơn
            StartCoroutine(SmoothScrollToTarget(targetPos));
            
        }
        
    }

    private IEnumerator SmoothScrollToTarget(float target)
    {
        float duration = 0.5f; // Thời gian cuộn mượt mà (có thể điều chỉnh)
        float startValue = scrollView.GetComponent<Scrollbar>().value;
        float elapsedTime = 0f;

        // Lặp lại cho đến khi đạt được vị trí mục tiêu
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newValue = Mathf.Lerp(startValue, target, elapsedTime / duration);
            scrollView.GetComponent<Scrollbar>().value = newValue;
            yield return null; // Chờ cho đến frame tiếp theo
        }

        // Đảm bảo giá trị cuối cùng là chính xác
        scrollView.GetComponent<Scrollbar>().value = target;
        
    }
}
