using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages H&E and heatmap texture display
/// Handles loading, displaying, and layering textures
/// </summary>
public class ImageManager : MonoBehaviour
{
    [Header("Texture References")]
    [SerializeField] private string heImagePath = "Textures/he_image";
    [SerializeField] private string heatmapImagePath = "Textures/heatmap";

    [Header("UI References")]
    [SerializeField] private Image baseImageDisplay;
    [SerializeField] private Image heatmapImageDisplay;

    [Header("Initial Settings")]
    [SerializeField] private bool heatmapEnabledByDefault = true;
    [SerializeField] private float defaultHeatmapOpacity = 0.7f;

    // Private references
    private Texture2D heTexture;
    private Texture2D heatmapTexture;
    private CanvasGroup heatmapCanvasGroup;

    private void Start()
    {
        // Load textures from Resources folder
        LoadTextures();
        
        // Setup canvas group for opacity control
        SetupCanvasGroup();
        
        // Initialize heatmap state
        SetHeatmapVisibility(heatmapEnabledByDefault);
        SetHeatmapOpacity(defaultHeatmapOpacity);
    }

    /// <summary>
    /// Load H&E and heatmap textures from Resources
    /// </summary>
    private void LoadTextures()
    {
        // Load H&E image
        heTexture = Resources.Load<Texture2D>(heImagePath);
        if (heTexture == null)
        {
            Debug.LogError($"Failed to load H&E image from: {heImagePath}");
            return;
        }
        
        // Load heatmap
        heatmapTexture = Resources.Load<Texture2D>(heatmapImagePath);
        if (heatmapTexture == null)
        {
            Debug.LogWarning($"Failed to load heatmap from: {heatmapImagePath}");
        }

        // Display textures
        if (baseImageDisplay != null)
        {
            baseImageDisplay.sprite = Sprite.Create(
                heTexture,
                new Rect(0, 0, heTexture.width, heTexture.height),
                new Vector2(0.5f, 0.5f)
            );
            Debug.Log($"H&E image loaded: {heTexture.width}x{heTexture.height}");
        }

        if (heatmapImageDisplay != null && heatmapTexture != null)
        {
            heatmapImageDisplay.sprite = Sprite.Create(
                heatmapTexture,
                new Rect(0, 0, heatmapTexture.width, heatmapTexture.height),
                new Vector2(0.5f, 0.5f)
            );
            Debug.Log($"Heatmap loaded: {heatmapTexture.width}x{heatmapTexture.height}");
        }
    }

    /// <summary>
    /// Setup canvas group for smooth opacity transitions
    /// </summary>
    private void SetupCanvasGroup()
    {
        if (heatmapImageDisplay == null) return;

        heatmapCanvasGroup = heatmapImageDisplay.GetComponent<CanvasGroup>();
        if (heatmapCanvasGroup == null)
        {
            heatmapCanvasGroup = heatmapImageDisplay.gameObject.AddComponent<CanvasGroup>();
        }
    }

    /// <summary>
    /// Toggle heatmap visibility
    /// </summary>
    public void SetHeatmapVisibility(bool isVisible)
    {
        if (heatmapImageDisplay != null)
        {
            heatmapImageDisplay.gameObject.SetActive(isVisible);
        }
    }

    /// <summary>
    /// Set heatmap opacity (0-1)
    /// </summary>
    public void SetHeatmapOpacity(float opacity)
    {
        opacity = Mathf.Clamp01(opacity);
        
        if (heatmapCanvasGroup != null)
        {
            heatmapCanvasGroup.alpha = opacity;
        }
        else if (heatmapImageDisplay != null)
        {
            Color color = heatmapImageDisplay.color;
            color.a = opacity;
            heatmapImageDisplay.color = color;
        }
        
        Debug.Log($"Heatmap opacity set to: {opacity:F2}");
    }

    /// <summary>
    /// Get current heatmap opacity
    /// </summary>
    public float GetHeatmapOpacity()
    {
        if (heatmapCanvasGroup != null)
            return heatmapCanvasGroup.alpha;
        
        if (heatmapImageDisplay != null)
            return heatmapImageDisplay.color.a;
        
        return 0f;
    }

    /// <summary>
    /// Check if heatmap is currently visible
    /// </summary>
    public bool IsHeatmapVisible()
    {
        return heatmapImageDisplay != null && heatmapImageDisplay.gameObject.activeSelf;
    }
}
