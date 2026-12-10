using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void PlayGame()
    {
        AudioManager.Instance?.PlayButtonSound();
        SceneManager.LoadScene("LevelSelect");
    }
    public void OpenShop()
    {
        AudioManager.Instance?.PlayButtonSound();
        SceneManager.LoadScene("Shop");
    }
    public void QuitGame()
    {
        AudioManager.Instance?.PlayButtonSound();
        Application.Quit();
    }
}
  
