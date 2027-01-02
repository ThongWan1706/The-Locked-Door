using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Add to each dialogue canvas.
// Draws its images and text in front of everything, even closer objects.
public class AlwaysOnTop : MonoBehaviour
{
    [Tooltip("UI/AlwaysOnTop. Fills itself in.")]
    public Shader imageShader;

    [Tooltip("TextMeshPro/Mobile/Distance Field Overlay. Fills itself in.")]
    public Shader textShader;

#if UNITY_EDITOR
    // Saves the shaders in the scene, so they are included in the build
    void OnValidate()
    {
        if (imageShader == null) imageShader = Shader.Find("UI/AlwaysOnTop");
        if (textShader == null) textShader = Shader.Find("TextMeshPro/Mobile/Distance Field Overlay");
    }
#endif

    void Awake()
    {
        if (imageShader == null || textShader == null)
        {
            Debug.LogError("AlwaysOnTop: a shader slot is empty on " + name, this);
            return;
        }

        Material imageMaterial = new Material(imageShader);

        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
        {
            if (g is TMP_Text text)
            {
                // fontMaterial is a copy, so other text is not affected
                text.fontMaterial.shader = textShader;
                text.UpdateMeshPadding();
            }
            else if (g is Image)
            {
                g.material = imageMaterial;
            }
        }

        Debug.Log("AlwaysOnTop is running on " + name, this);
    }
}