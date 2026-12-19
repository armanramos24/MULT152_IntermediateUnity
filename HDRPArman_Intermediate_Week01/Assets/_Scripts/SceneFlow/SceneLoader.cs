using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneLoader : MonoBehaviour
{
    bool restartPressed;
    bool nextPressed;

    public void OnNextScene(InputAction.CallbackContext context)
    {
        if (context.performed) nextPressed = true;
    }

    public void OnRestartScene(InputAction.CallbackContext context)
    {
        if (context.performed) restartPressed = true;
    }

    void Update()
    {
        if (nextPressed)
        {
            LoadNextScene();
            nextPressed = false;
        }
        if (restartPressed)
        {
            ReloadCurrentScene();
            restartPressed = false;
        }
    }
    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.Log("No more scenes to load.");
        }
    }
}
