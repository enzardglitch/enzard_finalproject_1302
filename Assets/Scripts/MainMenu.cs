using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject menus;
    [SerializeField]
    private GameObject currentMenu;
    public void Start()
    {
        Time.timeScale = 1;
        Audio.instance.PlayBGM(0);
    }
    public void ChangeMenu(string menuname)
    {
        Transform newMenu = menus.transform.Find(menuname);
        if (newMenu == null) 
        {
            return;
        }
        currentMenu.SetActive(false);
        currentMenu = newMenu.gameObject;
        currentMenu.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Loading");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
