using UnityEngine;

/// <summary>
/// Handles hand gesture input for VR interactions
/// Detects pinch, grab, and point gestures
/// </summary>
public class HandGestureInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HeatmapToggle heatmapToggle;
    [SerializeField] private OpacityController opacityController;

    [Header("Gesture Settings")]
    [SerializeField] private float pinchThreshold = 0.7f;
    [SerializeField] private bool enablePinchToggle = true;
    [SerializeField] private bool enableGrabAdjust = true;

    private OVRHand leftHand;
    private OVRHand rightHand;

    private float lastPinchToggleTime = 0f;
    private float pinchToggleCooldown = 0.5f;

    private void Start()
    {
        // Auto-find components if not assigned
        if (heatmapToggle == null)
        {
            heatmapToggle = FindObjectOfType<HeatmapToggle>();
        }

        if (opacityController == null)
        {
            opacityController = FindObjectOfType<OpacityController>();
        }

        // Find hand components
        FindHandComponents();
    }

    private void Update()
    {
        if (enablePinchToggle)
        {
            CheckPinchGesture();
        }

        if (enableGrabAdjust)
        {
            CheckGrabGesture();
        }
    }

    /// <summary>
    /// Find OVRHand components in the scene
    /// </summary>
    private void FindHandComponents()
    {
        OVRHand[] hands = FindObjectsOfType<OVRHand>();
        
        foreach (OVRHand hand in hands)
        {
            if (hand.HandType == OVRHand.HandType.HandLeft)
            {
                leftHand = hand;
            }
            else if (hand.HandType == OVRHand.HandType.HandRight)
            {
                rightHand = hand;
            }
        }
    }

    /// <summary>
    /// Detect pinch gesture to toggle heatmap
    /// Pinch = thumb and index finger touching
    /// </summary>
    private void CheckPinchGesture()
    {
        // Check left hand pinch
        if (leftHand != null && IsPinching(leftHand))
        {
            if (Time.time - lastPinchToggleTime > pinchToggleCooldown)
            {
                if (heatmapToggle != null)
                {
                    heatmapToggle.ToggleHeatmap();
                }
                lastPinchToggleTime = Time.time;
                Debug.Log("Left hand pinch detected - toggling heatmap");
            }
        }

        // Check right hand pinch
        if (rightHand != null && IsPinching(rightHand))
        {
            if (Time.time - lastPinchToggleTime > pinchToggleCooldown)
            {
                if (heatmapToggle != null)
                {
                    heatmapToggle.ToggleHeatmap();
                }
                lastPinchToggleTime = Time.time;
                Debug.Log("Right hand pinch detected - toggling heatmap");
            }
        }
    }

    /// <summary>
    /// Detect grab gesture to adjust opacity
    /// Grab = fist/full hand close
    /// </summary>
    private void CheckGrabGesture()
    {
        if (leftHand != null)
        {
            float grabStrength = GetGrabStrength(leftHand);
            if (grabStrength > 0.7f)
            {
                // Use grab for opacity adjustment
                if (opacityController != null)
                {
                    float opacity = grabStrength;
                    opacityController.SetOpacity(opacity);
                }
            }
        }
    }

    /// <summary>
    /// Check if hand is performing a pinch gesture
    /// </summary>
    private bool IsPinching(OVRHand hand)
    {
        if (hand == null || !hand.IsTracked)
            return false;

        // Get pinch strength (0-1)
        // High value means fingers are pinched together
        float pinchStrength = OVRInput.GetHandPinchStrength(
            hand.HandType == OVRHand.HandType.HandLeft ? 
            OVRHand.HandType.HandLeft : 
            OVRHand.HandType.HandRight
        );

        return pinchStrength > pinchThreshold;
    }

    /// <summary>
    /// Get grab strength of a hand (how closed the fist is)
    /// Returns 0-1
    /// </summary>
    private float GetGrabStrength(OVRHand hand)
    {
        if (hand == null || !hand.IsTracked)
            return 0f;

        // Get grab strength
        float grabStrength = OVRInput.GetHandGrabStrength(
            hand.HandType == OVRHand.HandType.HandLeft ? 
            OVRHand.HandType.HandLeft : 
            OVRHand.HandType.HandRight
        );

        return grabStrength;
    }

    /// <summary>
    /// Check if hand is pointing (index finger extended)
    /// </summary>
    private bool IsPointing(OVRHand hand)
    {
        if (hand == null || !hand.IsTracked)
            return false;

        // This is a simplified check
        // You can extend this with bone position tracking
        return true; // Placeholder
    }

    /// <summary>
    /// Enable/disable hand gesture detection
    /// </summary>
    public void SetHandGestureEnabled(bool enabled)
    {
        enablePinchToggle = enabled;
        enableGrabAdjust = enabled;
    }
}
