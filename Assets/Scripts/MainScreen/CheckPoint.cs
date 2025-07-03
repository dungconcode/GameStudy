using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null && collision.gameObject.CompareTag("Player"))
        {
            AudioManager.instance.PlaySFX("nextlevel");
            Debug.Log("Va chạm với người chơi. Tiến hành mở khóa level mới...");
            UnlockNewLevel();

            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("Không có scene tiếp theo để load!");
            }
        }
    }

    private void UnlockNewLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        int reachedIndex = PlayerPrefs.GetInt("ReachedIndex", 0);
        if (currentIndex > reachedIndex)
        {
            PlayerPrefs.SetInt("ReachedIndex", currentIndex);

            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
            PlayerPrefs.SetInt("UnlockedLevel", unlockedLevel + 1);

            PlayerPrefs.Save();
            Debug.Log("Level mới đã được mở khóa: " + (unlockedLevel + 1));
        }
    }
}
