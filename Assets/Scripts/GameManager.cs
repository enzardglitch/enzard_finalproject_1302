using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    bool gameStart = false;
    bool gameActive = false;
    float gracePeriod = 10;
    float timerStart = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    }

    public void StartGame()
    {
        gameStart = true;
        timerStart = Time.time;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void GameOver()
    {
        UIManager.instance.ShowGameOver();
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Audio.instance.AdjustMasterVolume(0);

    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameStart == false) { return; }
        UIManager.instance.UpdateTimer(gracePeriod - Time.time);
        if (Time.time - timerStart > gracePeriod && gameActive == false) 
        {
            gameActive = true;
            UIManager.instance.ShowStartText();
        }
    }
}
