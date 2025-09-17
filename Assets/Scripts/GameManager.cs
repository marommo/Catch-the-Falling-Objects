using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;   // חיבור ל-TextMeshPro של הניקוד
    public TextMeshProUGUI missesText;  // חיבור ל-TextMeshPro של החמצות (חייב להיות אובייקט נפרד!)

    private int score = 0;
    private int misses = 0;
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
        if (isGameOver) return;

        misses++;
        if (missesText != null) missesText.text = "Missed: " + misses + " / " + maxMisses;
        Debug.Log("Missed coin: " + misses);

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
    }
}
