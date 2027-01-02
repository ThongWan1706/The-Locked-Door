using UnityEngine;

// Add to Main Camera. Darkens the player's view from the edges inwards.
public class DarknessVision : MonoBehaviour
{
    [Range(0, 1)]
    [Tooltip("0 = normal view, 1 = full effect. SensoryOverload moves this for you.")]
    public float amount = 0f;

    [Header("How it looks at full effect")]
    [Range(0, 1)] public float edgeDarkness = 0.9f;
    [Range(0, 1)] public float centerDarkness = 0.3f;

    [Header("Size of the clear area (degrees)")]
    [Range(0, 90)] public float clearSizeStart = 35f;
    [Range(0, 90)] public float clearSizeEnd = 0f;
    [Range(1, 90)] public float softness = 28f;
    [Range(1, 3)]
    [Tooltip("1 = round, 1.5 = wide oval")]
    public float width = 1.5f;

    [Tooltip("Must be lower than the dialogue (10) and the fade (100).")]
    public int orderInLayer = 9;

    [Tooltip("Custom/DarknessVision. Fills itself in.")]
    public Shader shader;

    Material material;
    MeshRenderer box;

#if UNITY_EDITOR
    // Right-click the component title to use this
    [ContextMenu("Use Figma Look")]
    void UseFigmaLook()
    {
        UnityEditor.Undo.RecordObject(this, "Use Figma Look");
        edgeDarkness = 0.9f;
        centerDarkness = 0.3f;
        clearSizeStart = 35f;
        clearSizeEnd = 0f;
        softness = 28f;
        width = 1.5f;
    }

    // Saves the shader in the scene, so it is included in the build
    void OnValidate()
    {
        if (shader == null) shader = Shader.Find("Custom/DarknessVision");
    }
#endif

    void Awake()
    {
        if (shader == null)
        {
            Debug.LogError("DarknessVision: the Shader slot is empty", this);
            enabled = false;
            return;
        }

        material = new Material(shader);

        // An invisible box around the player's head that the darkness is drawn on
        var go = new GameObject("DarknessBox");
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().mesh = MakeBox();
        box = go.AddComponent<MeshRenderer>();
        box.sharedMaterial = material;
        box.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        box.receiveShadows = false;
        box.sortingOrder = orderInLayer;
        box.enabled = false;
    }

    void LateUpdate()
    {
        box.enabled = amount > 0.001f;
        if (!box.enabled) return;

        material.SetFloat("_Edge", edgeDarkness * amount);
        material.SetFloat("_Center", centerDarkness * amount);
        material.SetFloat("_ClearAngle", Mathf.Lerp(clearSizeStart, clearSizeEnd, amount));
        material.SetFloat("_SoftAngle", softness);
        material.SetFloat("_Width", width);
    }

    static Mesh MakeBox()
    {
        const float s = 0.5f;
        var mesh = new Mesh { name = "DarknessBox" };
        mesh.vertices = new[]
        {
            new Vector3(-s, -s, -s), new Vector3(s, -s, -s), new Vector3(s, s, -s), new Vector3(-s, s, -s),
            new Vector3(-s, -s,  s), new Vector3(s, -s,  s), new Vector3(s, s,  s), new Vector3(-s, s,  s)
        };
        mesh.triangles = new[]
        {
            0, 2, 1,  0, 3, 2,   // back
            4, 5, 6,  4, 6, 7,   // front
            0, 1, 5,  0, 5, 4,   // bottom
            3, 7, 6,  3, 6, 2,   // top
            0, 4, 7,  0, 7, 3,   // left
            1, 2, 6,  1, 6, 5    // right
        };
        mesh.RecalculateBounds();
        return mesh;
    }
}