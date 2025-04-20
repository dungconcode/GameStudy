using UnityEngine;

public class MaintainAspectRatio : MonoBehaviour
{
    // Tỷ lệ 9:16
    private float targetAspect = 9.0f / 16.0f;

    void Start()
    {
        // Đặt độ phân giải khi khởi động
        Screen.SetResolution(1080, 1920, false);  // Chế độ cửa sổ với 1080x1920
    }

    void Update()
    {
        // Lấy tỷ lệ hiện tại của màn hình
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            // Điều chỉnh chiều cao của viewport
            Rect rect = Camera.main.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            Camera.main.rect = rect;
        }
        else
        {
            // Điều chỉnh chiều rộng của viewport
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = Camera.main.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            Camera.main.rect = rect;
        }
    }
}
