using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// For testing in the Unity editor only. It does not affect the real build.
public class MouseClickTest : MonoBehaviour
{
#if UNITY_EDITOR
    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
        if (!button.interactable) return;   // conversation not finished yet

        Vector2 mouse = Mouse.current.position.ReadValue();
        RectTransform circle = (RectTransform)transform;

        // Was the click on the circle?
        if (RectTransformUtility.RectangleContainsScreenPoint(circle, mouse, Camera.main))
            button.onClick.Invoke();
    }
#endif
}