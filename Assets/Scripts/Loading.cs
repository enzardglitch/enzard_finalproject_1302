using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField]
    private Slider slider;

    private float waitSecond = 0.1f;

    // Update is called once per frame
    void Update()
    {
        print("hi");
        if (waitSecond > 0f)
        {
            waitSecond -= Time.deltaTime;
            print(waitSecond);
        }
        else
        {
            StartCoroutine(LoadNewScene());
            print("too");
        }
    }

    private IEnumerator LoadNewScene()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync("game");

        print(operation.progress);
        while (!operation.isDone)
        {
            slider.value = operation.progress / 0.9f;
            yield return null;
        }
    }
}
