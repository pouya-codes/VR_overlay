using UnityEngine;

/// <summary>
/// Controls heatmap opacity using controller analog input or UI slider
/// </summary>
public class OpacityController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ImageManager imageManager;

    [Header("Input Settings")]
    [SerializeField] private bool useAnalogStick = true;
    [SerializeField] private bool useGripButton = false;

    [Header("Opacity Settings")]
    [SerializeField] private float minOpacity = 0.0f;
    [SerializeField] private float maxOpacity = 1.0f;
    [SerializeField] private float opacityChangeRate = 0.5f; // Units per second

    private float currentOpacity = 0.7f;
    private float analogInputDeadzone = 0.1f;

    private void Start()
    {
        // Auto-find ImageManager if not assigned
        if (imageManager == null)
        {
            imageManager = FindObjectOfType<ImageManager>();
        }

        currentOpacity = imageManager != null ? imageManager.GetHeatmapOpacity() : 0.7f;
    }

    private void Update()
    {
        if (useAnalogStick)
        {
            HandleAnalogStickInput();
        }

        if (useGripButton)
        {
            HandleGripButtonInput();
        }
    }

    /// <summary>
    /// Handle analog stick input (thumbstick)
    /// Up = increase opacity, Down = decrease opacity
    /// </summary>
    private void HandleAnalogStickInput()
    {
        // Get right thumbstick Y-axis (or left, configurable)
        float stickInput = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).y;

        // Apply deadzone
        if (Mathf.Abs(stickInput) < analogInputDeadzone)
        {
            stickInput = 0f;
        }

        // Adjust opacity based on input
        if (Mathf.Abs(stickInput) > 0.01f)
        {
            float opacityDelta = stickInput * opacityChangeRate * Time.deltaTime;
            ModifyOpacity(opacityDelta);
        }
    }

    /// <summary>
    /// Handle grip button input (binary: full opacity or off)
    /// Left Grip = decrease, Right Grip = increase
    /// </summary>
    private void HandleGripButtonInput()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            ModifyOpacity(-0.1f);
        }

        if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            ModifyOpacity(0.1f);
        }
    }

    /// <summary>
    /// Modify opacity by a delta value
    /// </summary>
    private void ModifyOpacity(float delta)
    {
        currentOpacity = Mathf.Clamp(currentOpacity + delta, minOpacity, maxOpacity);
        
        if (imageManager != null)
        {
            imageManager.SetHeatmapOpacity(currentOpacity);
        }

        Debug.Log($"Opacity: {currentOpacity:P0}");
    }

    /// <summary>
    /// Set opacity to specific value (for UI slider)
    /// Value should be 0-1
    /// </summary>
    public void SetOpacity(float value)
    {
        currentOpacity = Mathf.Clamp01(value);
        
        if (imageManager != null)
        {
            imageManager.SetHeatmapOpacity(currentOpacity);
        }
    }

    /// <summary>
    /// Get current opacity value
    /// </summary>
    public float GetOpacity()
    {
        return currentOpacity;
    }

    /// <summary>
    /// Set opacity to maximum
    /// </summary>
    public void MaximizeOpacity()
    {
        SetOpacity(1.0f);
    }

    /// <summary>
    /// Set opacity to minimum
    /// </summary>
    public void MinimizeOpacity()
    {
        SetOpacity(0.0f);
    }

    /// <summary>
    /// Set opacity to 50%
    /// </summary>
    public void SetHalfOpacity()
    {
        SetOpacity(0.5f);
    }
}
