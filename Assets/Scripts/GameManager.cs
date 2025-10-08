using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;   // חיבור ל-TextMeshPro של הניקוד
    public TextMeshProUGUI missesText;  // חיבור ל-TextMeshPro של החמצות (חייב להיות אובייקט נפרד!)
    [Header("Game Over UI")]
    public GameObject gameOverPanel; // panel to show on game over (set inactive in editor)
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI gameOverHighScoreText; // new: show the previous/new high score on Game Over
    public TextMeshProUGUI gameOverMessageText; // congratulations / new high score message
    public TextMeshProUGUI gameOverTitleText; // title text (e.g. "GAME OVER")
    public string mainMenuSceneName = "MainMenu"; // scene name to load after game over

    private int score = 0;
    private int misses = 0;
    private int exitedCoins = 0; // סך כל המטבעות שיצאו מתחת למסך
    private int totalSpawned = 0; // סך כל המטבעות שנשלחו מלמעלה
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

    // Static helper so other scripts can safely register an exited coin without depending on Instance
    public static void RegisterExited()
    {
        if (Instance != null)
        {
            Instance.RegisterExitedCoin();
            return;
        }

            GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.RegisterExitedCoin();
        else Debug.LogWarning("RegisterExited called but GameManager not found in scene");
    }

    // Static helper to add score
    public static void AddScoreStatic(int amount)
    {
        if (Instance != null)
        {
            Instance.AddScore(amount);
            return;
        }

                    GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.AddScore(amount);
        else Debug.LogWarning("AddScore called but GameManager not found in scene");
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
        // recalc misses because catching reduces the difference
        RecalculateMissesAndCheck();
    }

    public void MissCoin()
    {
        RegisterExitedCoin();
    }

    // register that the spawner created a coin (spawned from top)
    public void RegisterSpawnedCoin()
    {
        if (isGameOver) return;

        totalSpawned++;
        RecalculateMissesAndCheck();
    }

    public static void RegisterSpawned()
    {
        if (Instance != null)
        {
            Instance.RegisterSpawnedCoin();
            return;
        }

                    GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.RegisterSpawnedCoin();
        else Debug.LogWarning("RegisterSpawned called but GameManager not found in scene");
    }

    void RecalculateMissesAndCheck()
    {
        // missed = how many were spawned but not caught
        misses = totalSpawned - score;
        if (misses < 0) misses = 0;

        if (missesText != null) missesText.text = "Missed: " + misses + " / " + maxMisses;
        Debug.Log($"Spawned: {totalSpawned}, Score: {score}, Misses: {misses}");

        if (misses >= maxMisses)
        {
            GameOver();
        }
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
        // If a GameOver panel is assigned in the inspector, use it.
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // set title if available
            if (gameOverTitleText != null) gameOverTitleText.text = "GAME OVER";

            if (gameOverScoreText != null) gameOverScoreText.text = "Score: " + score;

            // show high score (previous or updated)
            int prevHigh = PlayerPrefs.GetInt("HighScore", 0);
            if (gameOverHighScoreText != null) gameOverHighScoreText.text = "High Score: " + prevHigh;

            // high score check: show congratulations only if it's a new high score.
            if (score > prevHigh)
            {
                PlayerPrefs.SetInt("HighScore", score);
                PlayerPrefs.Save();
                // update displayed high score to the new value
                if (gameOverHighScoreText != null) gameOverHighScoreText.text = "High Score: " + score;
                if (gameOverMessageText != null) gameOverMessageText.text = "congratulations"; // congratulations in Hebrew
            }
            else
            {
                // clear message to avoid duplicate "GAME OVER"
                if (gameOverMessageText != null) gameOverMessageText.text = "";
            }

            return;
        }

        // Fallback: create a simple UI at runtime so the player sees GAME OVER and score
        // Create Canvas
        GameObject canvasGO = new GameObject("GameOverCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Create full-screen background panel
        GameObject panelGO = new GameObject("Panel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        RectTransform panelRT = panelGO.AddComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 0);
        panelRT.anchorMax = new Vector2(1, 1);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;
        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.6f);

        // Create Title Text
        GameObject titleGO = new GameObject("GameOverTitle");
        titleGO.transform.SetParent(panelGO.transform, false);
        RectTransform titleRT = titleGO.AddComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.1f, 0.7f);
        titleRT.anchorMax = new Vector2(0.9f, 0.95f);
        titleRT.offsetMin = Vector2.zero;
        titleRT.offsetMax = Vector2.zero;
        Text titleTxt = titleGO.AddComponent<Text>();
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.fontSize = 64;
        titleTxt.color = Color.white;
        titleTxt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        titleTxt.text = "GAME OVER";

        // Create Score Text
        GameObject scoreGO = new GameObject("GameOverScore");
        scoreGO.transform.SetParent(panelGO.transform, false);
        RectTransform scoreRT = scoreGO.AddComponent<RectTransform>();
        scoreRT.anchorMin = new Vector2(0.1f, 0.45f);
        scoreRT.anchorMax = new Vector2(0.9f, 0.7f);
        scoreRT.offsetMin = Vector2.zero;
        scoreRT.offsetMax = Vector2.zero;
        Text scoreTxt = scoreGO.AddComponent<Text>();
        scoreTxt.alignment = TextAnchor.MiddleCenter;
        scoreTxt.fontSize = 40;
        scoreTxt.color = Color.white;
        scoreTxt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        scoreTxt.text = "Score: " + score.ToString();

        // Create Message Text (shows ברכות if new high)
        GameObject msgGO = new GameObject("GameOverMessage");
        msgGO.transform.SetParent(panelGO.transform, false);
        RectTransform msgRT = msgGO.AddComponent<RectTransform>();
        msgRT.anchorMin = new Vector2(0.1f, 0.2f);
        msgRT.anchorMax = new Vector2(0.9f, 0.45f);
        msgRT.offsetMin = Vector2.zero;
        msgRT.offsetMax = Vector2.zero;
        Text msgTxt = msgGO.AddComponent<Text>();
        msgTxt.alignment = TextAnchor.MiddleCenter;
        msgTxt.fontSize = 32;
        msgTxt.color = Color.white;
        msgTxt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        int previousHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (score > previousHigh)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            msgTxt.text = "Congratulations"; // ברכות
        }
        else
        {
            msgTxt.text = "";
        }

        // create and show high score text in fallback UI
        GameObject highGO = new GameObject("GameOverHighScore");
        highGO.transform.SetParent(panelGO.transform, false);
        RectTransform highRT = highGO.AddComponent<RectTransform>();
        highRT.anchorMin = new Vector2(0.1f, 0.35f);
        highRT.anchorMax = new Vector2(0.9f, 0.45f);
        highRT.offsetMin = Vector2.zero;
        highRT.offsetMax = Vector2.zero;
        Text highTxt = highGO.AddComponent<Text>();
        highTxt.alignment = TextAnchor.MiddleCenter;
        highTxt.fontSize = 28;
        highTxt.color = Color.yellow;
        highTxt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        highTxt.text = "High Score: " + previousHigh.ToString();
    }

    System.Collections.IEnumerator GameOverSequence()
    {
        // wait in real time (ignores Time.timeScale=0)
        yield return new WaitForSecondsRealtime(3f);

        // restore timescale before loading menu
        Time.timeScale = 1f;

        // Restart the current scene to restart the game
        string current = SceneManager.GetActiveScene().name;
        Debug.Log("Restarting current scene: " + current);
        SceneManager.LoadScene(current);
    }
}
