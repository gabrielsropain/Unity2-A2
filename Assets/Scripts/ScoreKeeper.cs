using UnityEngine;
using UnityEngine.Events;

public class ScoreKeeper : MonoBehaviour
{
    public UnityEvent<int> onScoreChanged;
    public UnityEvent onGoalReached;

    [SerializeField] private int goal = 10;
    private int score;

    public void AddPoint()
    {
        score++;
        onScoreChanged.Invoke(score);
        if (score >= goal) onGoalReached.Invoke();
    }
}