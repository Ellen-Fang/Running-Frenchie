using UnityEngine;

public class ParallaxRecycle : MonoBehaviour
{
    [Header("景深倍率")]
    public float parallaxFactor = 0.6f;

    [Header("跑到這個 X 之後，搬去右邊")]
    public float resetX = -20f;

    [Header("搬到右邊這個 X")]
    public float spawnX = 20f;

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver) return;

        float speed = GameManager.Instance.currentSpeed * parallaxFactor;
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x <= resetX)
        {
            transform.position = new Vector3(
                spawnX,
                transform.position.y,
                transform.position.z
            );
        }
    }
}