using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    private void Start()
    {
        // Hiện bảng và tạm dừng game ngay khi vừa vào màn
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    // Gán hàm này vào sự kiện OnClick của nút "Bắt đầu"
    public void CloseTutorial()
    {
        AudioManager.Instance?.PlayButtonSound();
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}