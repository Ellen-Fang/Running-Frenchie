using UnityEngine;

public class KillZone2D : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        // 翻滾中就不殺
        var pm = other.GetComponent<PlayerMovement>();
        if (pm != null && pm.IsRolling) return;

        // ✅ 交給 GameManager：存分數、更新最佳、切 GameOverScene
        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
        else
            Debug.LogError("GameManager.Instance is NULL！場景裡要放一個 GameManager 物件並掛 GameManager.cs");
    }
}