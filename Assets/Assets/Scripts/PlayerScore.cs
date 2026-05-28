using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    public TextMeshPro scoreText;
    public TextMeshPro timerText;
    public TextMeshPro leaderboardText;

    public int score = 0;
    public float gameTime = 60f;

    private float timer;
    private bool gameRunning = false;

    void Start()
    {
        timer = gameTime;
        score = 0;

        UpdateScoreText();
        UpdateTimerText();
        ShowLeaderboard();
    }

    void Update()
    {
        if (!gameRunning)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;
            EndGame();
        }

        UpdateTimerText();
    }

    public void StartOrRestartGame()
    {
        score = 0;
        timer = gameTime;
        gameRunning = true;

        UpdateScoreText();
        UpdateTimerText();

        if (leaderboardText != null)
        {
            leaderboardText.text = "Game Started!";
        }
    }

    public void AddScore(int amount)
    {
        if (!gameRunning)
            return;

        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateTimerText()
    {
        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(timer);
    }

    void EndGame()
    {
        gameRunning = false;

        SaveScore(score);
        ShowLeaderboard();
    }

    void SaveScore(int newScore)
    {
        int[] scores = new int[6];

        for (int i = 0; i < 5; i++)
        {
            scores[i] = PlayerPrefs.GetInt("HighScore" + i, 0);
        }

        scores[5] = newScore;

        System.Array.Sort(scores);
        System.Array.Reverse(scores);

        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetInt("HighScore" + i, scores[i]);
        }

        PlayerPrefs.Save();
    }

    void ShowLeaderboard()
    {
        if (leaderboardText == null)
            return;

        leaderboardText.text = "TOP 5 SCORES\n";

        for (int i = 0; i < 5; i++)
        {
            int s = PlayerPrefs.GetInt("HighScore" + i, 0);
            leaderboardText.text += (i + 1) + ". " + s + "\n";
        }

    }
}