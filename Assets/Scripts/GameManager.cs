using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;   // חיבור ל-TextMeshPro של הניקוד
    public TextMeshProUGUI missesText;  // חיבור ל-TextMeshPro של החמצות (חייב להיות אובייקט נפרד!)
    [Header("Game Over UI")]
    public GameObject gameOverPanel; // panel to show on game over (set inactive in editor)
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI gameOverMessageText; // congratulations / new high score message
    public string mainMenuSceneName = "MainMenu"; // scene name to load after game over

    private int score = 0;
    private int misses = 0;
    private int exitedCoins = 0; // סך כל המטבעות שיצאו מתחת למסך
    private int maxMisses = 10;
    private bool isGameOver = false;

    public int Score => score;
    public bool IsGameOver => isGameOver;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 1f; // לוודא שהמשחק לא קפוא מתחילת ריצה
    }

    void Start()
    {
        if (scoreText != null) scoreText.text = "Score: 0";
        if (missesText != null) missesText.text = "Missed: 0 / " + maxMisses;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    public void MissCoin()
    {
        RegisterExitedCoin();
    }

    // רשום שמטבע יצא מתחת למסך (או לא נלכד). המשחק ייגמר כש
    // ההפרש בין exitedCoins ל-score גדול שווה ל-maxMisses
    public void RegisterExitedCoin()
    {
        if (isGameOver) return;

        exitedCoins++;
        misses = exitedCoins - score; // החמצות הן ההפרש בין מה שיצא למה שנתפס
        if (misses < 0) misses = 0;

        if (missesText != null) missesText.text = "Missed: " + misses + " / " + maxMisses;
        Debug.Log($"Exited coins: {exitedCoins}, Score: {score}, Misses: {misses}");

        if (misses >= maxMisses)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over!");
        Time.timeScale = 0f; // עוצר את המשחק לחלוטין (תנועות/קורוטינות שמשתמשות ב-Time.deltaTime/WaitForSeconds נעצרים)

        ShowGameOverUI();
        // start coroutine that waits in real time then returns to main menu
        StartCoroutine(GameOverSequence());
    }

    void ShowGameOverUI()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (gameOverScoreText != null) gameOverScoreText.text = "Score: " + score;

        // high score check
        int prevHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (score > prevHigh)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            if (gameOverMessageText != null) gameOverMessageText.text = "New High Score! 🎉";
        }
        else
        {
            if (gameOverMessageText != null) gameOverMessageText.text = "Game Over";
        }
    }

    System.Collections.IEnumerator GameOverSequence()
    {
        // wait in real time (ignores Time.timeScale=0)
        yield return new WaitForSecondsRealtime(3f);

        // restore timescale before loading menu
        Time.timeScale = 1f;

        // load main menu scene if it exists
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.Log("Returning to main menu: " + mainMenuSceneName);
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
