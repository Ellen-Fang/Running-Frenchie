using UnityEngine;

public class GroundSizeViewer : MonoBehaviour
{
    [Header("要不要在開始時自動輸出")]
    public bool logOnStart = true;

    private void Start()
    {
        if (logOnStart)
        {
            PrintSize();
        }
    }

    [ContextMenu("Print Ground Size")]
    public void PrintSize()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        Collider2D col = GetComponentInChildren<Collider2D>();

        Debug.Log($"===== {gameObject.name} =====");

        if (sr != null)
        {
            Debug.Log(
                $"SpriteRenderer 世界大小 -> 寬: {sr.bounds.size.x:F3}, 高: {sr.bounds.size.y:F3}"
            );
        }
        else
        {
            Debug.Log("找不到 SpriteRenderer");
        }

        if (col != null)
        {
            Debug.Log(
                $"Collider2D 世界大小 -> 寬: {col.bounds.size.x:F3}, 高: {col.bounds.size.y:F3}"
            );
        }
        else
        {
            Debug.Log("找不到 Collider2D");
        }

        Debug.Log(
            $"Transform 位置: {transform.position}, Scale: {transform.lossyScale}"
        );
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D col = GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(sr.bounds.center, sr.bounds.size);
        }
    }
}