using UnityEngine;

public class ParallaxScroller : MonoBehaviour
{
    [Header("Parallax Settings")]
    [Tooltip("Hệ số tốc độ (0 = đứng yên, 0.1 = rất xa như bầu trời, 0.5 = núi đồi, 0.9 = sát mặt đất)")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.5f;

    private float spriteWidth;
    private float startPosX;
    
    // Lưu trữ sprite liền kề để làm mảnh ghép nối tiếp cho việc cuộn vô hạn
    private ParallaxScroller twinScroller;
    private bool isMaster = false;

    private void Start()
    {
        // Lấy độ rộng thực tế của Sprite để biết ranh giới cuộn
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteWidth = spriteRenderer.bounds.size.x;
        }
        else
        {
            // Dự phòng nếu không có SpriteRenderer
            spriteWidth = 20f; 
        }

        startPosX = transform.position.x;

        // Tự động tìm mảnh ghép đôi (nếu có vật thể cùng tên nằm cạnh) để quản lý ghép nối
        // Một cặp gồm 2 mảnh Sprite đặt sát nhau sẽ tạo ra chu trình cuộn vô hạn hoàn hảo.
        FindTwin();
    }

    private void FindTwin()
    {
        // Sử dụng FindObjectsByType hoặc FindObjectsOfType để tìm tất cả ParallaxScroller cùng tên trong scene
        #if UNITY_2023_1_OR_NEWER
        ParallaxScroller[] scrollers = FindObjectsByType<ParallaxScroller>(FindObjectsSortMode.None);
        #else
        ParallaxScroller[] scrollers = FindObjectsOfType<ParallaxScroller>();
        #endif

        foreach (ParallaxScroller other in scrollers)
        {
            if (other != this && other.name == gameObject.name)
            {
                twinScroller = other;
                // Thiết lập mảnh có X lớn hơn là Master để kiểm soát khớp nối ban đầu
                if (transform.position.x > other.transform.position.x)
                {
                    isMaster = true;
                }
                break;
            }
        }
    }

    private void Update()
    {
        // Chỉ cuộn nền khi game đang ở trạng thái Running
        if (GameManager.Instance == null || GameManager.Instance.currentGameState != GameState.Running)
        {
            return;
        }

        // Tính toán tốc độ di chuyển thực tế dựa trên tốc độ game và hệ số parallax
        float currentSpeed = GameManager.Instance.GameSpeed * parallaxFactor;
        
        // Di chuyển sang trái
        transform.Translate(Vector3.left * currentSpeed * Time.deltaTime, Space.World);

        // Kiểm tra xem mảnh nền đã ra khỏi biên trái hoàn toàn chưa
        // Biên trái được tính khi mảnh nền đi quá vị trí bắt đầu trừ đi độ rộng của chính nó
        if (transform.position.x <= startPosX - spriteWidth)
        {
            Reposition();
        }
    }

    private void Reposition()
    {
        // Dịch chuyển mảnh nền về phía bên phải để nối tiếp mảnh nền đang chạy
        if (twinScroller != null)
        {
            // Nối trực tiếp vào sau mảnh ghép đôi của nó để tránh khe hở ánh sáng
            Vector3 targetPos = twinScroller.transform.position;
            targetPos.x += spriteWidth - 0.02f; // Trừ đi một khoảng rất nhỏ để khít khịt
            transform.position = new Vector3(targetPos.x, transform.position.y, transform.position.z);
        }
        else
        {
            // Phương án dự phòng nếu không tìm thấy mảnh ghép đôi:
            // Tự dịch chuyển theo chu kỳ chiều rộng
            Vector3 targetPos = transform.position;
            targetPos.x += spriteWidth * 2f;
            transform.position = targetPos;
        }
    }
}
