using TMPro;
using UnityEngine;

public class TimeLabel : MonoBehaviour
{
    public GameTimer timer;
    public TMP_Text label;

    private void OnEnable() => timer.onTimeChanged.AddListener(Show);
    private void OnDisable() => timer.onTimeChanged.RemoveListener(Show);

    private void Show(float time) => label.text = $"Time: {Mathf.CeilToInt(time)}";
}