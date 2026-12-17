using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void SwitchScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Load()
    {
        PlayerStatManager.Load();
        SceneManager.LoadScene("FishingScene");
    }

    public void StartSceneDelay(string sceneName)
    {
        StartCoroutine(SwitchSceneDelay(sceneName));
    }
    IEnumerator SwitchSceneDelay(string sceneName)
    {
        Time.timeScale = 1;
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneName);
    }
    
}