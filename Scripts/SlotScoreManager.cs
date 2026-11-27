using UnityEngine;
using UnityEngine.UI;

public class SlotScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int playerScore = 0;
    public int jackpotReward = 100;

    [Header("UI Reference")]
    public Text scoreText;

    private void Start()
    {
        UpdateScoreUI();
    }

    // Call this when the player hits a 3-of-a-kind jackpot
    public void AddJackpotScore()
    {
        playerScore += jackpotReward;
        UpdateScoreUI();
    }

    // Optional: call this if you want to award a custom amount of points later
    public void AddCustomScore(int points)
    {
        playerScore += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = playerScore.ToString();
        }
    }
}