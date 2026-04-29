using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int CurrentScore { get; private set; } = 0;
    public UIManager uiManager;

    public void AddScore(int points)
    {
        CurrentScore += points;
        uiManager.UpdateScoreText(CurrentScore);
    }

    public void DeductScore(int points)
    {
        CurrentScore -= points;
        if (CurrentScore < 0) CurrentScore = 0;
        uiManager.UpdateScoreText(CurrentScore);
    }
}
