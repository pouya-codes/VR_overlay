using UnityEngine;

/// <summary>
/// Handles heatmap visibility toggle via controller input or hand gestures
/// </summary>
public class HeatmapToggle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ImageManager imageManager;

    [Header("Input Settings")]
    [SerializeField] private bool useControllerInput = true;
    [SerializeField] private bool useHandGestures = false;

    private bool heatmapVisible = true;
    private float lastToggleTime = 0f;
    private float toggleCooldown = 0.3f; // Prevent accidental double-toggle

    private void Start()
    {
        // Auto-find ImageManager if not assigned
        if (imageManager == null)
        {
            imageManager = FindObjectOfType<ImageManager>();
        }

        heatmapVisible = true;
    }

    private void Update()
    {
        if (useControllerInput)
        {
            HandleControllerInput();
        }

        if (useHandGestures)
        {
            HandleHandGestureInput();
        }
    }

    /// <summary>
    /// Handle controller button input
    /// </summary>
    private void HandleControllerInput()
    {
        // Check for controller trigger (X button on left controller, A on right)
        // Using OVRInput for Meta Quest compatibility
        bool togglePressed = OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger) ||
                            OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger) ||
                            OVRInput.GetDown(OVRInput.Button.Two); // Y button

        if (togglePressed && Time.time - lastToggleTime > toggleCooldown)
        {
            ToggleHeatmap();
            lastToggleTime = Time.time;
        }
    }

    /// <summary>
    /// Handle hand gesture input
    /// (Requires advanced gesture recognition - simplified version)
    /// </summary>
    private void HandleHandGestureInput()
    {
        // This is a placeholder for hand gesture detection
        // You can expand this to detect specific gestures using OVRHand
        
        // Example: Detect pinch gesture
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            if (Time.time - lastToggleTime > toggleCooldown)
            {
                ToggleHeatmap();
                lastToggleTime = Time.time;
            }
        }
    }

    /// <summary>
    /// Toggle heatmap on/off
    /// </summary>
    public void ToggleHeatmap()
    {
        if (imageManager == null)
        {
            Debug.LogError("ImageManager reference not set!");
            return;
        }

        heatmapVisible = !heatmapVisible;
        imageManager.SetHeatmapVisibility(heatmapVisible);
        
        Debug.Log($"Heatmap toggled: {(heatmapVisible ? "ON" : "OFF")}");
    }

    /// <summary>
    /// Set heatmap visibility explicitly
    /// </summary>
    public void SetHeatmapVisible(bool visible)
    {
        if (imageManager == null) return;

        heatmapVisible = visible;
        imageManager.SetHeatmapVisibility(heatmapVisible);
    }
}
