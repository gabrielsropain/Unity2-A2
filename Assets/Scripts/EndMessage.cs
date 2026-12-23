using TMPro;
using UnityEngine;

public class EndMessage : MonoBehaviour
{
    public GameManager manager;
    public GameObject panel;
    public TMP_Text label;

    private void Start() => panel.SetActive(false);

    private void OnEnable()
    {
        manager.onWin.AddListener(ShowWin);
        manager.onLose.AddListener(ShowLose);
    }

    private void OnDisable()
    {
        manager.onWin.RemoveListener(ShowWin);
        manager.onLose.RemoveListener(ShowLose);
    }

    private void ShowWin() { 
        panel.SetActive(true); 
        label.text = "You win! Press R to play again"; 
    }
    private void ShowLose() { 
        panel.SetActive(true); 
        label.text = "You lose! Press R to play again";
    }
}