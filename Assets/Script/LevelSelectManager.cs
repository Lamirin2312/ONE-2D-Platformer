using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private Button[] levelButtons; // Kéo lần lượt nút Màn 1, Màn 2, Màn 3... vào đây

    private void Start()
    {
        // Mặc định mới vào game chỉ mở khóa đến Màn 1
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            // Màn có số thứ tự <= unlockedLevel thì cho bấm, ngược lại khóa lại
            int levelNumber = i + 1;
            levelButtons[i].interactable = (levelNumber <= unlockedLevel);
        }
    }

    // Gán vào OnClick của từng nút màn chơi (Màn 1 nhập 1, Màn 2 nhập 2...)
    public void LoadLevel(int levelIndex)
    {
        AudioManager.Instance?.PlayButtonSound();
        Time.timeScale = 1;
        SceneManager.LoadScene("Level" + levelIndex);
    }

    // Gán vào nút Back để quay về Menu
    public void BackToMenu()
    {
        AudioManager.Instance?.PlayButtonSound();
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}
