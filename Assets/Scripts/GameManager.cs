using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public ScoreKeeper keeper;
    public GameTimer timer;
    public UnityEvent onWin;
    public UnityEvent onLose;

    private bool gameOver;

    private void OnEnable()
    {
        keeper.onGoalReached.AddListener(Win);
        timer.onTimeUp.AddListener(Lose);
    }

    private void OnDisable()
    {
        keeper.onGoalReached.RemoveListener(Win);
        timer.onTimeUp.RemoveListener(Lose);
    }

    private void Win()
    {
        if (gameOver) return;
        gameOver = true;
        Time.timeScale = 0f;
        onWin.Invoke();
    }

    private void Lose()
    {
        if (gameOver) return;
        gameOver = true;
        Time.timeScale = 0f;
        onLose.Invoke();
    }
}