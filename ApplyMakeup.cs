using UnityEngine;

// Simple example: blend a makeup texture onto the face material using an _MakeupMap and _MakeupOpacity
// Attach to character; assign faceRenderer and makeupTexture in inspector.
public class ApplyMakeup : MonoBehaviour
{
    public SkinnedMeshRenderer faceRenderer;
    public Texture2D makeupTexture; // e.g., lipstick/eyeshadow mask painted in UV space
    [Range(0f,1f)] public float makeupOpacity = 1f;

    static readonly int MakeupMapID = Shader.PropertyToID("_MakeupMap");
    static readonly int MakeupOpacityID = Shader.PropertyToID("_MakeupOpacity");

    void Start()
    {
        if (faceRenderer == null) faceRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        Apply();
    }

    public void Apply()
    {
        if (faceRenderer == null || faceRenderer.material == null) return;
        faceRenderer.material.SetTexture(MakeupMapID, makeupTexture);
        faceRenderer.material.SetFloat(MakeupOpacityID, makeupOpacity);
    }

    // Example UI hooks
    public void SetOpacity(float v)
    {
        makeupOpacity = v;
        Apply();
    }

    public void SetTexture(Texture2D tex)
    {
        makeupTexture = tex;
        Apply();
    }
}