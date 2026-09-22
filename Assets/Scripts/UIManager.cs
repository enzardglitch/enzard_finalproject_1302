using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField]
    GameObject prologue;
    [SerializeField]
    GameObject startText;
    [SerializeField]
    GameObject gameOverText;
    [SerializeField]
    GameObject option;
    [SerializeField]
    GameObject endTimeObject;
    TMP_Text endTime;
    public TMP_Text timer;

    public bool optionOpen = false;

    public float survivalTime = 0;

    float textTime = 0;
    bool startTextClosed = true;
    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        endTime = endTimeObject.GetComponent<TMP_Text>();
    }

    public void ClosePrologue()
    {
        prologue.SetActive(false);
        timer.gameObject.SetActive(true);
        GameManager.instance.StartGame();
    }



    public void ShowStartText()
    {
        startTextClosed = false;
        textTime = Time.time;
        startText.SetActive(true);
    }

    public void CloseStartText()
    {
        print("buh");
        startText.SetActive(false);
    }

    public void UpdateTimer(float time)
    {
        timer.text = time.ToString();
    }

    public void ShowGameOver()
    {
        gameOverText.SetActive(true);
    }

    public void ToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void ShowOption()
    {
        if (optionOpen == false)
        {
            optionOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;

        }
        else
        {
            optionOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;

        }
        option.SetActive(optionOpen);
    }

    void Update()
    {
        if (startTextClosed == false && Time.time - textTime > 3)
        {
            startTextClosed = true;
            CloseStartText();
        }
    }
}
