using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup black;
    public float fadeSeconds = 1f;
    public bool fadeInAtStart = true;

    void Start()
{
    if (fadeInAtStart)
    {
        black.alpha = 1;
        StartCoroutine(Fade(0));
    }
    else
    {
        black.alpha = 0;   // show the scene straight away
    }
}

    // Call this to change scene
    public void GoToScene(string sceneName)
    {
        StopAllCoroutines();
        StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(1);
        yield return SceneManager.LoadSceneAsync(sceneName);
    }

    public IEnumerator Fade(float target)
    {
        while (black.alpha != target)
        {
            // The limit stops the fade skipping if loading causes lag
            float step = Mathf.Min(Time.deltaTime, 0.05f) / fadeSeconds;
            black.alpha = Mathf.MoveTowards(black.alpha, target, step);
            yield return null;
        }
    }
}
