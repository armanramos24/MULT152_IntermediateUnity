using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Health playerHealth;
    public GameObject loseText;
    public GameObject winText;
    bool restartPressed;
    bool isPaused;
    public GameObject pauseText;

    public void Start()
    {
        loseText.SetActive(false);
        winText.SetActive(false);
    }

    public void OnRestart(InputAction.CallbackContext context)
    {
        if (context.performed) restartPressed = true;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed) TogglePause();
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    

    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            winText.SetActive(true);
            Time.timeScale = 0f;
        }

        if (playerHealth.currentHealth <= 0)
        {
            loseText.SetActive(true);
            Time.timeScale = 0f;
            if (restartPressed)
            {
                RestartLevel();
            }
        }

        pauseText.SetActive(isPaused);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
