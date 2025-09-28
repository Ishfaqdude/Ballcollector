using UnityEngine;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Player Settings")]
    public float speed = 5f;

    [Header("Collectables")]
    public int collectedBalls = 0;
    public int ballsToCollect = 10;
    public TextMeshProUGUI ballsCountTxt;

    [Header("Timer")]
    public float timeRemaining = 60f; // 1 minute
    public TextMeshProUGUI timerTxt;
    public TextMeshProUGUI gameOverTxt,GameWinText;

    private Rigidbody rb;
    private bool isGameOver = false;
   

    private void Start()
    {
        GameWinText.gameObject.SetActive(false);

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        UpdateBallCountUI();

        if (gameOverTxt != null)
            gameOverTxt.gameObject.SetActive(false); // hide Game Over at start
    }

    private void Update()
    {
        if (isGameOver) return;

        // Countdown
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            timeRemaining = 0;
            GameOver();
        }
    }

    private void FixedUpdate()
    {
        if (isGameOver) return;

        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down

        Vector3 movement = new Vector3(moveX, 0, moveZ) * speed;
        rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Collectables"))
        {
            collectedBalls++;
            Destroy(other.gameObject);
            UpdateBallCountUI();
        }

        if (other.CompareTag("Goal"))
        {
            if(collectedBalls >= 40)
            {
                GameWinText.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    private void UpdateBallCountUI()
    {
        if (ballsCountTxt != null)
        {
            ballsCountTxt.text = collectedBalls.ToString() + " / " + ballsToCollect.ToString();
        }
    }

    private void UpdateTimerUI()
    {
        if (timerTxt != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerTxt.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        if (gameOverTxt != null)
            gameOverTxt.gameObject.SetActive(true); // show Game Over
    }
}
