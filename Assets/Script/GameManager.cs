using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int savedScore = 0; // Điểm đã được chốt lưu
    private int tempScore = 0;  // Điểm nhặt được trên đường nhưng chưa lưu
    private List<GameObject> uncommittedCoins = new List<GameObject>();
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject gameWinUi;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private int currentLevel = 1;
    private bool isGameOver = false;
    private bool isGameWin = false;

    // --- CÁC BIẾN QUẢN LÝ CHECKPOINT ---
    private bool hasCheckpoint = false; // Biến kiểm tra xem đã chạm điểm lưu nào chưa
    private Vector2 currentCheckpointPos;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DỮ KIỆN BỔ SUNG QUAN TRỌNG: 
            // Tôi ĐÃ BỎ dòng DontDestroyOnLoad(gameObject); của bạn. Sẽ giải thích lý do ở phần dưới.
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScore();
        if (gameOverUi != null) gameOverUi.SetActive(false);
        if (gameWinUi != null) gameWinUi.SetActive(false);
    }
    // GỌI KHI ĂN COIN
    public void CollectCoin(GameObject coin)
    {
        if (isGameOver || isGameWin) return;

        tempScore += 1; // Tăng điểm tạm
        uncommittedCoins.Add(coin); // Đưa vào danh sách chờ
        coin.SetActive(false); // Ẩn coin đi thay vì Destroy

        UpdateScore();
    }
    // Hàm gọi khi chạm cờ/lửa
    public void UpdateCheckpoint(Vector2 newPos)
    {
        hasCheckpoint = true;
        currentCheckpointPos = newPos;

        // CHỐT SỔ (COMMIT): Lưu điểm tạm thành điểm thật
        savedScore += tempScore;
        tempScore = 0;

        // Xóa danh sách chờ (Các coin đã nhặt trước checkpoint này sẽ không bao giờ hiện lại nữa)
        uncommittedCoins.Clear();

        Debug.Log("Đã lưu Checkpoint mới và chốt sổ dữ liệu!");
    }

    // --- LOGIC XỬ LÝ SỐNG / CHẾT Ở ĐÂY ---
    public void ProcessPlayerDeath(GameObject player)
    {
        // Tránh lỗi gọi nhiều lần nếu player đụng 2 quái cùng lúc
        if (hasCheckpoint)
        {
            // ROLLBACK: Hoàn trả trạng thái
            tempScore = 0; // Xóa điểm tạm

            // Bật lại các coin chưa được chốt lưu
            foreach (GameObject coin in uncommittedCoins)
            {
                if (coin != null) coin.SetActive(true);
            }
            uncommittedCoins.Clear(); // Làm rỗng danh sách sau khi đã hoàn trả

            UpdateScore();
            RespawnPlayer(player);
        }
        else
        {
            // Kết thúc game nếu chưa chạm điểm lưu nào
            GameOver();
        }
    }

    public void RespawnPlayer(GameObject player)
    {
        player.transform.position = currentCheckpointPos;

        // Reset vận tốc nếu dùng Rigidbody2D để tránh nhân vật bị văng đi
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Hoặc rb.velocity = Vector2.zero nếu dùng Unity cũ
        }
        Debug.Log("Đã hồi sinh người chơi!");
    }

    public void AddScore(int points)
    {
        if (!isGameOver && !isGameWin)
        {
            score += points;
            UpdateScore();
        }
    }

    private void UpdateScore()
    {
        if (scoreText != null) scoreText.text = (savedScore + tempScore).ToString();
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0; // Dừng game
        if (gameOverUi != null) gameOverUi.SetActive(true);
    }

    public void GameWin()
    {
        isGameWin = true;
        Time.timeScale = 0;
        if (gameWinUi != null) gameWinUi.SetActive(true);
        if (nextLevelButton != null)
        {
            string nextScene = "Level" + (currentLevel + 1);
            // Chỉ hiện nút nếu màn tiếp theo đã có trong Build Profiles
            nextLevelButton.SetActive(Application.CanStreamedLevelBeLoaded(nextScene));
        }
        // Cộng dồn và lưu Coin
        int currentTotalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        int finalScoreForThisLevel = savedScore + tempScore;
        PlayerPrefs.SetInt("TotalCoins", currentTotalCoins + finalScoreForThisLevel);

        // Mở khóa màn tiếp theo nếu đang ở màn cao nhất từng mở
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (currentLevel >= unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);
        }

        PlayerPrefs.Save();
    }

    public void RestarGame()
    {
        isGameOver = false;
        score = 0;
        Time.timeScale = 1; // Nhớ mở lại timeScale trước khi load Scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void NextLevel()
    {
        Time.timeScale = 1;
        string nextScene = "Level" + (currentLevel + 1);

        if (Application.CanStreamedLevelBeLoaded(nextScene))
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            SceneManager.LoadScene("LevelSelect");
        }
    }
    public void GoToLevelSelect()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("LevelSelect");
    }

    public void GotoMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }

    public bool IsGameOver() { return isGameOver; }
    public bool IsGameWin() { return isGameWin; }
}