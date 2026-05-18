using UnityEngine;

public class GroundMove : MonoBehaviour
{
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        float speed = GameManager.Instance != null ? GameManager.Instance.currentSpeed : 5f;
        transform.Translate(-speed * Time.deltaTime, 0f, 0f);

        if (transform.position.x < -25f)
        {
            Destroy(gameObject);
        }
    }
}
