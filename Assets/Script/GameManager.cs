using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Speed")]
    public float baseSpeed = 5f;
    public float speedIncreasePerSec = 0.2f;
    public float maxSpeed = 12f;   // 新增：最大速度
    public float currentSpeed { get; private set; }

    [Header("Score Text")]
    public TMP_Text scoreText;

    [Header("Game State")]
    public bool isGameOver = false;

    [Header("Score Rule")]
    public float metersPerSecond = 0.05f;   // 1 秒 = 0.05 M

    private float meters = 0f;

    private const string LAST_SCORE_KEY = "LAST_SCORE";
    private const string BEST_SCORE_KEY = "BEST_SCORE";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentSpeed = baseSpeed;
        isGameOver = false;
        meters = 0f;

        if (scoreText != null)
        {
            scoreText.text = "0.00 M";
            scoreText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("GameManager: scoreText 沒有指定！");
        }
    }

    void Update()
    {
        if (isGameOver) return;

        currentSpeed += speedIncreasePerSec * Time.deltaTime;
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);   // 限制最大速度

        meters += metersPerSecond * Time.deltaTime;

        if (scoreText != null)
        {
            scoreText.text = meters.ToString("F2") + " M";
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        PlayerPrefs.SetFloat(LAST_SCORE_KEY, meters);

        float best = PlayerPrefs.GetFloat(BEST_SCORE_KEY, 0f);
        if (meters > best)
        {
            PlayerPrefs.SetFloat(BEST_SCORE_KEY, meters);
        }

        PlayerPrefs.Save();
        SceneManager.LoadScene("Gameovervideoscene");
    }
}