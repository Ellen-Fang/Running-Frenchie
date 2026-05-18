using UnityEngine;

public class ClothesPileVisualZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private int normalOrder = 10;
    [SerializeField] private int hiddenOrder = 2;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayerMovement pm = other.GetComponentInParent<PlayerMovement>();
        if (pm == null) return;

        Transform visual = pm.transform.Find("Visual");
        if (visual == null)
        {
            Debug.LogWarning("找不到 Visual 子物件");
            return;
        }

        SpriteRenderer[] renderers = visual.GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0)
        {
            Debug.LogWarning("Visual 底下找不到任何 SpriteRenderer");
            return;
        }

        int targetOrder = pm.IsRolling ? hiddenOrder : normalOrder;

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingOrder = targetOrder;
        }

        Debug.Log("玩家目前排序改成: " + targetOrder);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayerMovement pm = other.GetComponentInParent<PlayerMovement>();
        if (pm == null) return;

        Transform visual = pm.transform.Find("Visual");
        if (visual == null) return;

        SpriteRenderer[] renderers = visual.GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingOrder = normalOrder;
        }

        Debug.Log("玩家離開區域，排序恢復: " + normalOrder);
    }
}