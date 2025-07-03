using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadScreen : MonoBehaviour
{
    public static LoadScreen instance;
    [SerializeField] private Image loadCricle;
    [SerializeField] private GameObject loadScreen;
    [SerializeField] private TextMeshProUGUI loadText;
    private GameObject playerMove;
    private float speed = 100f;
    private float currentValue = 0f;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        playerMove = GameObject.Find("Player");
        loadScreen.SetActive(false);
        currentValue = 0f;
    }
    public async void LoadNewScreen(string scene)
    {
        loadScreen.SetActive(true);
        currentValue = 0f;

        var asyncOperation = SceneManager.LoadSceneAsync(scene);
        asyncOperation.allowSceneActivation = false;

        // Tạo vòng lặp update thanh loading
        while (asyncOperation.progress < 0.9f)
        {
            // Chỉ cập nhật chậm tiến trình hiển thị
            float targetProgress = asyncOperation.progress * 100f;
            while (currentValue < targetProgress)
            {
                currentValue += Time.deltaTime * speed;
                await Task.Yield();
            }

            await Task.Delay(100);
        }
        while (currentValue < 100f)
        {
            currentValue += Time.deltaTime * speed;
            await Task.Yield();
        }
        asyncOperation.allowSceneActivation = true;
    }
    private void Update()
    {
        if (currentValue < 100)
        {
            Rigidbody2D rb = playerMove.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.isKinematic = true;
            playerMove.GetComponent<Player_Movement>().enabled = false;
            loadScreen.SetActive(true);
            currentValue += Time.deltaTime * speed;

            loadText.text = ((int)currentValue).ToString() + "%";
        }
        else
        {
            Rigidbody2D rb = playerMove.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.isKinematic = false;
            playerMove.GetComponent<Player_Movement>().enabled = true;
            loadScreen.SetActive(false);
        }
        loadCricle.fillAmount = currentValue / 100;
    }
}