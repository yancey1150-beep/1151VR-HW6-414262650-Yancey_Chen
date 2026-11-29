using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
 [Header("UI Elements")]
public TMP_Text timerText;
public TMP_Text scoreText;

    [Header("Game Settings")]
    public float gameDuration = 60.0f; // 60-second countdown
    private int score = 0;
    private bool isGameOver = false;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        gameDuration -= Time.deltaTime;
        if (gameDuration <= 0)
        {
            gameDuration = 0;
            isGameOver = true;
            Time.timeScale = 0f; // Stop the game when time runs out
        }

        UpdateUI();
    }

    // Called by BasketController when catching an Apple
    public void GetApple()
    {
        if (isGameOver) return;
        score += 100;
        UpdateUI();
    }

    // Called by BasketController when catching a Bomb
    public void GetBomb()
    {
        if (isGameOver) return;
        score /= 2; // Halves the score (or use score -= 50)
        UpdateUI();
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = gameDuration.ToString("F1") + " s";
        if (scoreText != null)
            scoreText.text = score.ToString() + " point";
    }
}