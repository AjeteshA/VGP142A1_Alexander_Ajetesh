using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject winScreen;

    private void Awake()
    {
        Instance = this;
    }

   public void TriggerGameOver()
{
    gameOverUI.SetActive(true);
    Time.timeScale = 0f;
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

public void TriggerWin()
{
    Time.timeScale = 0f;
    winScreen.SetActive(true);

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}


    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Cursor.lockState = CursorLockMode.Locked;
Cursor.visible = false;

    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
