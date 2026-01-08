using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages multiple image/heatmap pairs
/// Allows switching between different images in VR
/// </summary>
public class ImagePairManager : MonoBehaviour
{
    [System.Serializable]
    public class ImagePair
    {
        public string name = "Image 1";
        public string heImagePath = "Textures/he_image";
        public string heatmapImagePath = "Textures/heatmap";
    }

    [SerializeField] private ImageManager imageManager;
    [SerializeField] private List<ImagePair> imagePairs = new List<ImagePair>();
    [SerializeField] private int currentPairIndex = 0;

    private void Start()
    {
        if (imageManager == null)
        {
            imageManager = FindObjectOfType<ImageManager>();
        }

        // Initialize with first pair
        if (imagePairs.Count > 0)
        {
            LoadImagePair(0);
        }
    }

    private void Update()
    {
        // Switch to next image with controller button (Menu or Home)
        if (OVRInput.GetDown(OVRInput.Button.Start))
        {
            SwitchToNextPair();
        }

        // Switch to previous image with back button
        if (OVRInput.GetDown(OVRInput.Button.Back))
        {
            SwitchToPreviousPair();
        }
    }

    /// <summary>
    /// Load a specific image pair by index
    /// </summary>
    public void LoadImagePair(int index)
    {
        if (index < 0 || index >= imagePairs.Count)
        {
            Debug.LogWarning($"Image pair index {index} out of range");
            return;
        }

        currentPairIndex = index;
        ImagePair pair = imagePairs[index];

        Debug.Log($"Loading image pair: {pair.name}");
    }

    /// <summary>
    /// Switch to next image pair (cycles)
    /// </summary>
    public void SwitchToNextPair()
    {
        currentPairIndex = (currentPairIndex + 1) % imagePairs.Count;
        LoadImagePair(currentPairIndex);
        Debug.Log($"Switched to pair: {imagePairs[currentPairIndex].name}");
    }

    /// <summary>
    /// Switch to previous image pair (cycles)
    /// </summary>
    public void SwitchToPreviousPair()
    {
        currentPairIndex--;
        if (currentPairIndex < 0)
        {
            currentPairIndex = imagePairs.Count - 1;
        }
        LoadImagePair(currentPairIndex);
        Debug.Log($"Switched to pair: {imagePairs[currentPairIndex].name}");
    }

    /// <summary>
    /// Get current image pair name
    /// </summary>
    public string GetCurrentPairName()
    {
        if (currentPairIndex >= 0 && currentPairIndex < imagePairs.Count)
        {
            return imagePairs[currentPairIndex].name;
        }
        return "None";
    }

    /// <summary>
    /// Add image pair programmatically
    /// </summary>
    public void AddImagePair(string name, string hePath, string heatmapPath)
    {
        ImagePair newPair = new ImagePair
        {
            name = name,
            heImagePath = hePath,
            heatmapImagePath = heatmapPath
        };
        imagePairs.Add(newPair);
    }
}
