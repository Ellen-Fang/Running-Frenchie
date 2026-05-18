using UnityEngine;
using UnityEngine.SceneManagement;

public class ClothesPileKillIfNotRolling : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string gameOverSceneName = "GameOverScene";

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("有東西進入 KillZone: " + other.name);

        if (!other.CompareTag(playerTag))
        {
            Debug.Log("不是玩家");
            return;
        }

        PlayerMovement pm = other.GetComponentInParent<PlayerMovement>();
        if (pm == null)
        {
            Debug.Log("找不到 PlayerMovement");
            return;
        }

        Debug.Log("玩家進入 KillZone，IsRolling = " + pm.IsRolling);

        if (!pm.IsRolling)
        {
            Debug.Log("玩家沒翻滾，切到 GameOverScene");
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}