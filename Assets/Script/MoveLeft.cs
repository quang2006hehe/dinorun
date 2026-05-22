using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    [Header("Recycle Boundary")]
    [SerializeField] private float leftBoundary = -15f; // Ranh giới bên trái màn hình để thu hồi vật thể

    [Header("Speed Modifier")]
    [Tooltip("Hệ số nhân tốc độ di chuyển (ví dụ: ground là 1.0, parallax background có thể nhỏ hơn)")]
    [SerializeField] private float speedMultiplier = 1.0f;

    private void Update()
    {
        // Chỉ di chuyển khi game đang ở trạng thái Running
        if (GameManager.Instance == null || GameManager.Instance.currentGameState != GameState.Running)
        {
            return;
        }

        // Lấy tốc độ hiện tại từ GameManager nhân với hệ số điều chỉnh
        float currentSpeed = GameManager.Instance.GameSpeed * speedMultiplier;

        // Di chuyển sang trái
        transform.Translate(Vector3.left * currentSpeed * Time.deltaTime, Space.World);

        // Thu hồi về Object Pool nếu vượt quá biên trái màn hình
        if (transform.position.x < leftBoundary)
        {
            gameObject.SetActive(false); // Khi SetActive(false), ObjectPooler có thể tái sử dụng vật thể này
        }
    }
}