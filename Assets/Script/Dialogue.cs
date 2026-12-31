using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    [System.Serializable]
    public class Line
    {
        public string speaker;
        [TextArea] public string text;
    }

    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text lineText;
    public InputActionReference nextButton;
    public Line[] lines;
    public UnityEvent onFinished;

    int index;
    bool finished;

    void Start()
    {
        panel.SetActive(true);
        ShowLine();
    }

    void Update()
    {
        if (finished || !nextButton.action.WasPressedThisFrame()) return;

        index++;
        if (index < lines.Length) ShowLine();
        else StartCoroutine(Finish());
    }

    void ShowLine()
    {
        nameText.text = lines[index].speaker;
        lineText.text = lines[index].text;
    }

    IEnumerator Finish()
    {
    finished = true;

    // Wait for the trigger to be released
        while (nextButton.action.IsPressed()) yield return null;
        yield return null;
        yield return null;

        Debug.Log("Conversation finished");
        onFinished.Invoke();
        panel.SetActive(false);   // hide the box last
    }
}