using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundAudioSource;
    [SerializeField] private AudioSource effectAudioSource;

    [Header("Nhạc nền (BGM)")]
    [SerializeField] private AudioClip menuBackGroundClip; // Nhạc cho Menu, Shop, LevelSelect
    [SerializeField] private AudioClip backGroundClip;     // Nhạc cho Level1, Level2, Level3...

    [Header("Hiệu ứng âm thanh (SFX)")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip buttonClickClip;    // Âm thanh bấm nút

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Start()
    {
        if (Instance == this)
        {
            PlayMusicForScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        if (backgroundAudioSource == null) return;

        AudioClip targetClip;
        if (sceneName == "Menu" || sceneName == "Shop" || sceneName == "LevelSelect")
        {
            targetClip = menuBackGroundClip;
        }
        else
        {
            targetClip = backGroundClip;
        }

        // Nếu đang phát đúng bài nhạc này rồi thì giữ nguyên, không phát lại từ đầu
        if (targetClip == null || (backgroundAudioSource.clip == targetClip && backgroundAudioSource.isPlaying))
            return;

        backgroundAudioSource.clip = targetClip;
        backgroundAudioSource.loop = true;
        backgroundAudioSource.Play();
    }

    public void PlayBackGroundMusic()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    public void PlayCoinSound()
    {
        if (effectAudioSource != null && coinClip != null)
            effectAudioSource.PlayOneShot(coinClip);
    }

    public void PlayJumpSound()
    {
        if (effectAudioSource != null && jumpClip != null)
            effectAudioSource.PlayOneShot(jumpClip);
    }

    public void PlayButtonSound()
    {
        if (effectAudioSource != null && buttonClickClip != null)
            effectAudioSource.PlayOneShot(buttonClickClip);
    }
}