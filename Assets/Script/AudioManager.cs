using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("BGM Clips")]
    public AudioClip menuBGM;
    public AudioClip gameBGM;
    public AudioClip gameOverBGM;

    [Header("Audio Source")]
    public AudioSource bgmSource;

    [Header("Settings")]
    public float bgmVolume = 0.6f;

    private void Awake()
    {
        // Singleton：避免切場景後出現兩個 AudioManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 如果沒有手動拖 AudioSource，就自動抓
        if (bgmSource == null)
        {
            bgmSource = GetComponent<AudioSource>();
        }

        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
    }

    public void PlayMenuBGM()
    {
        PlayBGM(menuBGM);
    }

    public void PlayGameBGM()
    {
        PlayBGM(gameBGM);
    }

    public void PlayGameOverBGM()
    {
        PlayBGM(gameOverBGM);
    }

    private void PlayBGM(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("BGM clip 尚未指定！");
            return;
        }

        // 如果已經在播同一首，就不要重播
        if (bgmSource.clip == clip && bgmSource.isPlaying)
        {
            return;
        }

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        bgmSource.volume = volume;
    }
}