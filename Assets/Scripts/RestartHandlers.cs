using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RestartHandler : MonoBehaviour
{
    [SerializeField] private InputActionReference restartAction;

    private void OnEnable()
    {
        restartAction.action.Enable();
        restartAction.action.performed += OnRestartPressed;
    }

    private void OnDisable()
    {
        restartAction.action.performed -= OnRestartPressed;
    }

    private void OnRestartPressed(InputAction.CallbackContext ctx) => Restart();

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}