using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void RestartGame()
    {
        Debug.Log("重新開始");
        SceneManager.LoadScene("SampleScene");
    }
}