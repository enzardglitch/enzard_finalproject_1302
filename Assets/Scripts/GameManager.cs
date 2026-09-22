using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    bool gameStart = false;
    bool gameActive = false;

    float timerStart = 0;
    float timerActive = 0;

    [SerializeField]
    float gracePeriod;
    [SerializeField]
    GameObject angelPrefab;
    [SerializeField]
    GameObject player;
    [SerializeField]
    float startSpawnGap;
    float spawnGap;
    float spawnGapBuffer;
    float timeLastSpawn = 0;
    bool spawnReady = false;

    void Awake()
    {
        instance = this;
    }

    public void StartGame()
    {
        gameStart = true;
        timerStart = Time.time;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;

    }

    public void GameOver()
    {
        UIManager.instance.ShowGameOver();
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SpawnAngel()
    {
        if ((Time.time-timeLastSpawn)>spawnGap) { spawnReady = true; }
        if (spawnReady == false) { return; }
        spawnReady = false;
        timeLastSpawn = Time.time;

        float progress = (Time.time - timerStart) / 200;

        float gap = startSpawnGap * (1-progress); //pure gap
        print(gap);
        if (gap < 5)
        {
            gap = 5;
        }
        spawnGap = Random.Range(5, spawnGapBuffer);

        spawnGapBuffer += gap - spawnGap;

        int distance = 3000;
        Vector3 spawnPosition = new Vector3(Random.Range(-100, 100), Random.Range(0, 100), Random.Range(-100, 100)).normalized;
        GameObject angelObject = Instantiate(angelPrefab, spawnPosition * distance, Quaternion.identity);
        Angel angel = angelObject.GetComponent<Angel>();
        angel.target = player;
        angel.erraticMultiplier = progress;




    }
    void Start()
    {
        Audio.instance.PlayBGM(1);
    }

    void Update()
    {
        if (gameStart == false) { return; }
        if (gameActive == false)
        {
            UIManager.instance.UpdateTimer(gracePeriod - Time.time + timerStart);
        }
        else
        {
            UIManager.instance.UpdateTimer(Time.time - timerActive);
        }
        if (Time.time - timerStart > gracePeriod && gameActive == false) 
        {
            gameActive = true;
            timerActive = Time.time;
            UIManager.instance.ShowStartText();
        }

        if (gameActive == false) { return; }
        SpawnAngel();
    }
}
