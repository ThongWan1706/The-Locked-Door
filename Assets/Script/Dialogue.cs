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

    public GameObject panel;                 // drag Panel here, NOT DialogueCanvas
    public TMP_Text nameText;
    public TMP_Text lineText;
    public InputActionReference nextButton;
    public bool playOnStart = true;          // untick for the mother's conversation
    public Line[] lines;
    public UnityEvent onFinished;

    int index;
    bool finished;

    void Start()
    {
        panel.SetActive(false);
        finished = true;
        if (playOnStart) Begin();
    }

    // Starts the conversation
    public void Begin()
    {
        index = 0;
        finished = false;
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

        // Wait for the trigger to be released, so the last
        // press doesn't click a circle by accident
        while (nextButton.action.IsPressed()) yield return null;
        yield return null;
        yield return null;

        onFinished.Invoke();
        panel.SetActive(false);
    }
}