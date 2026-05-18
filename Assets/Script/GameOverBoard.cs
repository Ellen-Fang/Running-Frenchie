using UnityEngine;
using TMPro;

public class GameOverBoard : MonoBehaviour
{
    public TMP_Text lastScoreText;
    public TMP_Text bestScoreText;

    private const string LAST_SCORE_KEY = "LAST_SCORE";
    private const string BEST_SCORE_KEY = "BEST_SCORE";

    void Start()
    {
        float lastScore = PlayerPrefs.GetFloat(LAST_SCORE_KEY, 0f);
        float bestScore = PlayerPrefs.GetFloat(BEST_SCORE_KEY, 0f);

        if (lastScoreText != null)
            lastScoreText.text = lastScore.ToString("F2") + " M";

        if (bestScoreText != null)
            bestScoreText.text = bestScore.ToString("F2") + " M";
    }
}