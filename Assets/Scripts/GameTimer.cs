using UnityEngine;
using UnityEngine.Events;

public class GameTimer : MonoBehaviour
{
    public UnityEvent<float> onTimeChanged;
    public UnityEvent onTimeUp;

    [SerializeField] private float duration = 45f;
    private float timeLeft;
    private bool running = true;

    private void Start()
    {
        timeLeft = duration;
        onTimeChanged.Invoke(timeLeft);
    }

    private void Update()
    {
        if (!running) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
            onTimeChanged.Invoke(0f);
            onTimeUp.Invoke();
            return;
        }
        onTimeChanged.Invoke(timeLeft);
    }
}