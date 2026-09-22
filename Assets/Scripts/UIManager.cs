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
    public TMP_Text timer;

    public bool optionOpen = false;

    float textTime = 0;
    bool startTextShown = false;
    void Awake()
    {
        instance = this;
    }

    public void ClosePrologue()
    {
        prologue.SetActive(false);
        timer.gameObject.SetActive(true);
        GameManager.instance.StartGame();
    }

    void Update()
    {
        if (startTextShown == false&&Time.time-textTime>3 )
        {
            startTextShown = true;
            CloseStartText();
        }
    }

    public void ShowStartText()
    {
        textTime = Time.time;
        startText.SetActive(true);
    }

    public void CloseStartText()
    {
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
}
