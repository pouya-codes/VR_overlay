using UnityEngine;

/// <summary>
/// Enables and manages Meta Quest 3 passthrough (mixed reality mode)
/// </summary>
public class PassthroughManager : MonoBehaviour
{
    [Header("Passthrough Settings")]
    [SerializeField] private bool enablePassthroughOnStart = true;
    [SerializeField] private float passthroughOpacity = 1.0f;

    private OVRPassthroughLayer passthroughLayer;

    private void Start()
    {
        if (enablePassthroughOnStart)
        {
            EnablePassthrough();
        }
    }

    /// <summary>
    /// Enable passthrough (mixed reality mode)
    /// </summary>
    public void EnablePassthrough()
    {
        // Get or create passthrough layer
        passthroughLayer = FindObjectOfType<OVRPassthroughLayer>();
        
        if (passthroughLayer == null)
        {
            // Create a new GameObject with passthrough layer
            GameObject passthroughGO = new GameObject("PassthroughLayer");
            passthroughLayer = passthroughGO.AddComponent<OVRPassthroughLayer>();
        }

        // Enable passthrough
        passthroughLayer.enabled = true;
        
        Debug.Log("Passthrough enabled");
    }

    /// <summary>
    /// Disable passthrough (return to full VR)
    /// </summary>
    public void DisablePassthrough()
    {
        if (passthroughLayer != null)
        {
            passthroughLayer.enabled = false;
            Debug.Log("Passthrough disabled");
        }
    }

    /// <summary>
    /// Set passthrough opacity (0-1)
    /// </summary>
    public void SetPassthroughOpacity(float opacity)
    {
        passthroughOpacity = Mathf.Clamp01(opacity);
        
        if (passthroughLayer != null)
        {
            // Apply opacity through the camera background color alpha
            Color bgColor = Camera.main.backgroundColor;
            bgColor.a = passthroughOpacity;
            Camera.main.backgroundColor = bgColor;
            
            Debug.Log($"Passthrough opacity set to: {passthroughOpacity:F2}");
        }
    }

    /// <summary>
    /// Toggle passthrough on/off
    /// </summary>
    public void TogglePassthrough()
    {
        if (passthroughLayer != null && passthroughLayer.enabled)
        {
            DisablePassthrough();
        }
        else
        {
            EnablePassthrough();
        }
    }

    /// <summary>
    /// Check if passthrough is currently enabled
    /// </summary>
    public bool IsPassthroughEnabled()
    {
        return passthroughLayer != null && passthroughLayer.enabled;
    }
}
