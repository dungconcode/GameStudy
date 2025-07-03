using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private Sprite[] unlockedSprite;
    [SerializeField] private Sprite[] lockedSprite;
    [SerializeField] private Image fadeImage;

    private void Awake()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isUnlocked = (i + 1) <= unlockedLevel;
            levelButtons[i].interactable = isUnlocked;

            // Đổi hình ảnh của Button tương ứng
            Image buttonImage = levelButtons[i].GetComponent<Image>();
            if (buttonImage != null)
            {
                if (isUnlocked)
                {
                    buttonImage.sprite = unlockedSprite[i];
                }
                else
                {
                    // Tránh lỗi truy cập mảng ngoài giới hạn
                    int lockedIndex = Mathf.Clamp(i - 1, 0, lockedSprite.Length - 1);
                    buttonImage.sprite = lockedSprite[lockedIndex];

                    // Thay đổi kích thước khi bị khóa
                    RectTransform rectTransform = levelButtons[i].GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        rectTransform.sizeDelta = new Vector2(350f, 390f);
                    }
                }

            }
        }
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(false);
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
        }
    }

    public void SelectedLv(int levelIndex)
    {
        StartCoroutine(LoadLevelWithFade(levelIndex));
    }

    private IEnumerator LoadLevelWithFade(int levelIndex)
    {
        float duration = 1f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, time / duration);
            fadeImage.gameObject.SetActive(true);
            fadeImage.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        string levelName = "Level" + levelIndex.ToString();
        SceneManager.LoadScene(levelName);
    }
}
