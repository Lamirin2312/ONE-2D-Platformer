using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    [System.Serializable]
    public class SkinItem
    {
        public int price;
        public Button actionButton;
        public TextMeshProUGUI buttonText;
    }

    [SerializeField] private TextMeshProUGUI totalCoinText;
    [SerializeField] private SkinItem[] skins; // Danh sách các skin (0 là mặc định)

    private int totalCoins;

    private void Start()
    {
        // Skin số 0 là skin mặc định, luôn được mở khóa
        PlayerPrefs.SetInt("SkinOwned_0", 1);

        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        UpdateUI();
    }

    // Gán hàm này vào sự kiện OnClick của từng nút Skin, truyền đúng số thứ tự (0, 1, 2...)
    public void OnSkinButtonClick(int skinIndex)
    {
        AudioManager.Instance?.PlayButtonSound();
        if (skinIndex < 0 || skinIndex >= skins.Length) return;

        bool isOwned = PlayerPrefs.GetInt("SkinOwned_" + skinIndex, 0) == 1;

        if (isOwned)
        {
            // Đã mua rồi -> Chọn mặc skin này
            PlayerPrefs.SetInt("SelectedSkin", skinIndex);
            PlayerPrefs.Save();
            UpdateUI();
        }
        else
        {
            // Chưa mua -> Kiểm tra coin để mua
            int price = skins[skinIndex].price;
            if (totalCoins >= price)
            {
                totalCoins -= price;
                PlayerPrefs.SetInt("TotalCoins", totalCoins);
                PlayerPrefs.SetInt("SkinOwned_" + skinIndex, 1); // Lưu đã mua
                PlayerPrefs.SetInt("SelectedSkin", skinIndex);   // Tự động mặc luôn
                PlayerPrefs.Save();

                UpdateUI();
                Debug.Log("Đã mua và trang bị skin số " + skinIndex);
            }
            else
            {
                Debug.Log("Không đủ Xu!");
            }
        }
    }

    private void UpdateUI()
    {
        if (totalCoinText != null)
            totalCoinText.text = totalCoins.ToString();

        int selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);

        for (int i = 0; i < skins.Length; i++)
        {
            bool isOwned = PlayerPrefs.GetInt("SkinOwned_" + i, 0) == 1;

            if (i == selectedSkin)
            {
                skins[i].buttonText.text = "Đang dùng";
                skins[i].actionButton.interactable = false;
            }
            else if (isOwned)
            {
                skins[i].buttonText.text = "Chọn";
                skins[i].actionButton.interactable = true;
            }
            else
            {
                skins[i].buttonText.text = skins[i].price + " Xu";
                skins[i].actionButton.interactable = true;
            }
        }
    }

    public void BackToMenu()
    {
        AudioManager.Instance?.PlayButtonSound();
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}