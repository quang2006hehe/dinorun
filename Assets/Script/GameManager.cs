using UnityEngine;
using UnityEngine.UI;

public enum GameState
{
    Idle,    // Trạng thái nghỉ, chờ người chơi bấm
    Running, // Đang chơi
    Dead     // Khủng long chết, hiện bảng Replay
}

public class GameManager : MonoBehaviour
{
    // Singleton để các script khác dễ dàng gọi GameManager
    public static GameManager Instance { get; private set; }

    [Header("Game Speed Settings")]
    [SerializeField] private float initialSpeed = 8f;
    [SerializeField] private float maxSpeed = 22f;
    [SerializeField] private float speedIncreaseRate = 0.1f; // Tốc độ tăng thêm mỗi giây
    
    public float GameSpeed { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private float scoreMultiplier = 10f; // Hệ số tính điểm dựa trên thời gian chạy
    private float scoreAmount;
    public int CurrentScore => Mathf.FloorToInt(scoreAmount);
    public int HighScore { get; private set; }

    [Header("UI Panels")]
    public GameObject idlePanel;   // Bảng chữ "CHẠM ĐỂ CHƠI"
    public GameObject deadPanel;   // Bảng điểm và nút "CHƠI LẠI"

    [Header("UI Texts (UnityEngine.UI)")]
    public Text currentScoreText;  // Text hiển thị điểm hiện tại khi đang chạy
    public Text finalScoreText;    // Text hiển thị điểm cuối cùng ở màn hình Dead
    public Text highScoreText;     // Text hiển thị điểm cao nhất ở màn hình Dead

    public GameState currentGameState;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Tải điểm số cao nhất từ trước đó
        HighScore = PlayerPrefs.GetInt("DinoSakura_HighScore", 0);
        
        // Trạng thái ban đầu là Idle
        ChangeState(GameState.Idle);
    }

    private void Update()
    {
        // Nhấn chuột / chạm màn hình / phím Space để bắt đầu chơi khi ở màn hình chờ
        if (currentGameState == GameState.Idle)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                ChangeState(GameState.Running);
            }
            return;
        }

        if (currentGameState == GameState.Running)
        {
            // Tăng tốc độ game dần dần theo thời gian chạy
            GameSpeed = Mathf.Min(GameSpeed + speedIncreaseRate * Time.deltaTime, maxSpeed);

            // Tăng điểm dựa trên quãng đường/thời gian chạy
            scoreAmount += scoreMultiplier * Time.deltaTime;
            UpdateScoreUI();
        }
    }

    public void ChangeState(GameState newState)
    {
        currentGameState = newState;

        switch (currentGameState)
        {
            case GameState.Idle:
                Time.timeScale = 0f; // Đóng băng mọi chuyển động
                GameSpeed = 0f;
                scoreAmount = 0f;
                
                if (idlePanel != null) idlePanel.SetActive(true);
                if (deadPanel != null) deadPanel.SetActive(false);
                if (currentScoreText != null) currentScoreText.gameObject.SetActive(false);
                break;

            case GameState.Running:
                Time.timeScale = 1f; // Cho phép game chạy bình thường
                GameSpeed = initialSpeed;
                scoreAmount = 0f;
                
                if (idlePanel != null) idlePanel.SetActive(false);
                if (deadPanel != null) deadPanel.SetActive(false);
                if (currentScoreText != null) currentScoreText.gameObject.SetActive(true);
                
                // Reset khủng long về vị trí chạy
                if (DinoController.Instance != null)
                {
                    DinoController.Instance.TransitionToState(DinoState.Running);
                }
                break;

            case GameState.Dead:
                Time.timeScale = 0f; // Dừng mọi chuyển động
                GameSpeed = 0f;

                // Kiểm tra và cập nhật điểm cao nhất
                int finalScore = CurrentScore;
                if (finalScore > HighScore)
                {
                    HighScore = finalScore;
                    PlayerPrefs.SetInt("DinoSakura_HighScore", HighScore);
                    PlayerPrefs.Save();
                }

                if (idlePanel != null) idlePanel.SetActive(false);
                if (deadPanel != null) deadPanel.SetActive(true);
                if (currentScoreText != null) currentScoreText.gameObject.SetActive(false);

                // Đồng bộ điểm lên màn hình kết thúc
                if (finalScoreText != null) finalScoreText.text = "ĐIỂM: " + finalScore.ToString("D5");
                if (highScoreText != null) highScoreText.text = "ĐIỂM CAO: " + HighScore.ToString("D5");

                if (DinoController.Instance != null)
                {
                    DinoController.Instance.TransitionToState(DinoState.Dead);
                }
                break;
        }
    }

    private void UpdateScoreUI()
    {
        if (currentScoreText != null)
        {
            // Định dạng điểm dạng 5 chữ số (Ví dụ: 00128)
            currentScoreText.text = CurrentScore.ToString("D5");
        }
    }

    // Hàm này gắn vào nút "CHƠI LẠI" (Replay Button) trên UI
    public void RestartGame()
    {
        // Có hai phương án: Load lại scene hiện tại hoặc Reset lại trạng thái trực tiếp.
        // Load lại Scene giúp reset toàn bộ vật lý và script sạch sẽ nhất:
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}