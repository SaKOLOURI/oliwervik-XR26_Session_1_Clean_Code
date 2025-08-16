using UnityEngine;
using System;

public class Score : MonoBehaviour
{
    private int score = 0;

    public event Action<int> OnScoreChanged;

    public void AddPoints(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }

    public int GetScore() => score;
}
