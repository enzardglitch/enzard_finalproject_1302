using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField]
    GameObject prologue;
    [SerializeField]
    GameObject startText;
    [SerializeField]
    GameObject gameOverText;
    public TMP_Text timer;

    float textTime = 0;
    bool startTextShown = false;
    void Awake()
    {
        instance = this;
    }

    public void ClosePrologue()
    {
        prologue.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.instance.StartGame();
    }
    // Update is called once per frame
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
}
