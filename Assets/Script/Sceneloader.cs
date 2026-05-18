using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("開始按鈕被按下了");
        SceneManager.LoadScene("SampleScene");
    }
}