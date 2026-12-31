using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public CanvasGroup menuPanel;
    public CanvasGroup disclaimerPanel;
    public float fadeSeconds = 1f;
    public float disclaimerSeconds = 6f;
    public string gameScene = "UpdatedTheLockedDoor";
    public SceneFader fader;

    void Start()
    {
        menuPanel.alpha = 1;
        disclaimerPanel.alpha = 0;
        disclaimerPanel.blocksRaycasts = false;   // so it can't block START
    }

    public void StartGame()
    {
        menuPanel.blocksRaycasts = false;         // stops double clicks
        StartCoroutine(ShowDisclaimer());
    }

    IEnumerator ShowDisclaimer()
    {
        yield return Fade(menuPanel, 0);          // menu fades out
        yield return Fade(disclaimerPanel, 1);

        // Load the house scene
        AsyncOperation loading = SceneManager.LoadSceneAsync(gameScene);
        loading.allowSceneActivation = false;

        yield return new WaitForSeconds(disclaimerSeconds);
        yield return Fade(disclaimerPanel, 0);   
        yield return fader.Fade(1);  
        

        loading.allowSceneActivation = true;
    }

    IEnumerator Fade(CanvasGroup panel, float target)
    {
        while (panel.alpha != target)
        {
            panel.alpha = Mathf.MoveTowards(panel.alpha, target, Time.deltaTime / fadeSeconds);
            yield return null;
        }
    }
}