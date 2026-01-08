# VR Heatmap App - Scene Assembly Instructions

This document explains how to assemble all scripts and UI elements in your Unity scene.

---

## Step 1: Create Folder Structure in Assets

```
Assets/
├── Scenes/
│   └── MainScene.unity (create this)
├── Scripts/
│   ├── ImageManager.cs
│   ├── HeatmapToggle.cs
│   ├── OpacityController.cs
│   ├── PassthroughManager.cs
│   └── HandGestureInput.cs
├── Textures/
│   ├── he_image.png
│   └── heatmap.png
└── Prefabs/
    └── ImagePanel.prefab (we'll create this)
```

---

## Step 2: Prepare Textures

1. **Create `Assets/Textures` folder**

2. **Import your images**
   - Drag `he_image.png` into `Assets/Textures`
   - Drag `heatmap.png` into `Assets/Textures`

3. **Configure Texture Settings**
   - Select `he_image.png` in Project
   - In Inspector:
     - **Texture Type**: Default
     - **sRGB (Color Texture)**: Checked
     - **Alpha Source**: None
     - **Compression**: Quality
   - Click **Apply**

   - Select `heatmap.png` in Project
   - In Inspector:
     - **Texture Type**: Default
     - **sRGB**: Checked
     - **Alpha Source**: Input Texture Alpha (important!)
     - **Compression**: Quality
   - Click **Apply**

---

## Step 3: Create Main Scene

1. **Create Scene File**
   - Right-click in `Assets/Scenes` folder
   - **Create** → **Scene**
   - Name: `MainScene`
   - Double-click to open

2. **Remove Default Camera**
   - Right-click **Main Camera** in Hierarchy
   - **Delete**

3. **Create XR Rig** (Replacement for Main Camera)
   - **GameObject** → **XR** → **XR Origin (VR Rig)**
   - (If this option doesn't appear, you haven't imported Meta XR SDK correctly)
   - Name it: `XRRig`

4. **Scene Background Setup**
   - In Hierarchy, click empty space
   - In Inspector, find **Scene** settings
   - **Environment Lighting** → **Skybox Material**: None (or keep default)
   - **Background Type**: Solid Color
   - **Background Color**: Black (0, 0, 0, 1)

---

## Step 4: Create Image Display Panel

1. **Create Canvas (World Space)**
   - **GameObject** → **UI** → **Canvas - World Space**
   - Name: `ImagePanel`
   - Delete the **EventSystem** that auto-created (we don't need it)

2. **Configure Canvas**
   - Select `ImagePanel` in Hierarchy
   - In Inspector, find **Canvas** component
   - **Render Mode**: World Space
   - **Canvas Scaler**:
     - **UI Scale Mode**: Scale with Screen Size
     - **Reference Resolution**: 1024 × 1024

3. **Configure RectTransform**
   - Select `ImagePanel`
   - In Inspector, **RectTransform**:
     - **Position**: (0, 0, 1.5)
     - **Rotation**: (0, 0, 0)
     - **Scale**: (0.001, 0.001, 0.001)  ← This scales UI for VR display
     - **Width**: 1024
     - **Height**: 1024

4. **Add Image Component (Base H&E)**
   - Select `ImagePanel`
   - **Add Component** → **Image**
   - **Source Image**: Drag `he_image.png` from Project
   - **Preserve Aspect**: Checked
   - **Set Native Size**: Click this button
   - **Color**: White (for no tint)

5. **Create Heatmap Child Object**
   - Right-click `ImagePanel` in Hierarchy
   - **Create Empty** → name it `HeatmapOverlay`
   - Select `HeatmapOverlay`
   - **RectTransform**:
     - **Position**: (0, 0, 0) — same position as parent
     - **Anchored Position**: (0, 0)
     - **Size Delta**: (1024, 1024) — must match parent

6. **Add Image Component (Heatmap)**
   - Select `HeatmapOverlay`
   - **Add Component** → **Image**
   - **Source Image**: Drag `heatmap.png` from Project
   - **Preserve Aspect**: Checked
   - **Set Native Size**: Click this button
   - **Color**: White with alpha (or configure as needed)

7. **Add Canvas Group to Heatmap** (for opacity control)
   - Select `HeatmapOverlay`
   - **Add Component** → **Canvas Group**
   - **Alpha**: 0.7 (default)
   - This allows smooth opacity transitions

---

## Step 5: Add Scripts to Scene

### 5.1: Image Manager
- Select `ImagePanel` (the Canvas)
- **Add Component** → **Image Manager** (or drag the script)
- In Inspector, configure:
  - **HE Image Path**: `Textures/he_image`
  - **Heatmap Image Path**: `Textures/heatmap`
  - **Base Image Display**: Drag `ImagePanel` to this field
  - **Heatmap Image Display**: Drag `HeatmapOverlay` to this field
  - **Heatmap Enabled By Default**: Checked
  - **Default Heatmap Opacity**: 0.7

### 5.2: Heatmap Toggle
- **GameObject** → **Create Empty** → name `InputManager`
- Select `InputManager`
- **Add Component** → **Heatmap Toggle**
- In Inspector:
  - **Image Manager**: Drag the `ImagePanel` (which has ImageManager script)
  - **Use Controller Input**: Checked
  - **Use Hand Gestures**: Checked

### 5.3: Opacity Controller
- Select `InputManager`
- **Add Component** → **Opacity Controller**
- In Inspector:
  - **Image Manager**: Drag the `ImagePanel`
  - **Use Analog Stick**: Checked
  - **Use Grip Button**: Checked
  - **Opacity Change Rate**: 0.5

### 5.4: Passthrough Manager
- Select `InputManager`
- **Add Component** → **Passthrough Manager**
- In Inspector:
  - **Enable Passthrough On Start**: Checked
  - **Passthrough Opacity**: 1.0

### 5.5: Hand Gesture Input
- Select `InputManager`
- **Add Component** → **Hand Gesture Input**
- In Inspector:
  - **Heatmap Toggle**: Drag `InputManager` (it has the script)
  - **Opacity Controller**: Drag `InputManager`
  - **Enable Pinch Toggle**: Checked
  - **Enable Grab Adjust**: Checked

---

## Step 6: Configure XR Settings

1. **Select the XRRig** in Hierarchy
2. **In Inspector, find XR Origin component**
3. Verify settings:
   - **Camera Y Offset**: 0
   - **Camera Floor Offset Object**: None (or set as needed)

4. **Add OpenXR to the scene** (if not already present)
   - **GameObject** → **XR** → **OpenXR Interaction Manager**
   - Name: `XRInteractionManager`

---

## Step 7: Configure Build Settings

1. **File** → **Build Settings**

2. **Add Scene to Build**
   - Click **Add Open Scenes**
   - `MainScene` should appear in "Scenes in Build"

3. **Switch Platform to Android**
   - Click **Android** in Platform list
   - Click **Switch Platform**
   - Wait for compilation (2-3 minutes)

4. **Player Settings**
   - **Edit** → **Project Settings** → **Player**
   - **Product Name**: `VRHeatmapDemo`
   - **Company Name**: Your name
   - **Android Tab**:
     - **Scripting Backend**: IL2CPP
     - **Target API Level**: API 31
     - **Minimum API Level**: API 24
     - **Architecture**: ARM64

5. **XR Plug-in Management**
   - **Edit** → **Project Settings** → **XR Plug-in Management**
   - **OpenXR**: Enabled
   - **Meta Quest 3** as target device
   - Add features: **Hand Tracking**, **Passthrough**

---

## Step 8: Hierarchy Overview (Final)

Your Hierarchy should look like this:

```
Hierarchy
├── XRRig
│   ├── Camera Offset
│   │   └── Main Camera
│   ├── LeftHand Controller (auto-created)
│   └── RightHand Controller (auto-created)
├── ImagePanel (Canvas - World Space)
│   └── HeatmapOverlay
├── InputManager
│   ├── Heatmap Toggle (script)
│   ├── Opacity Controller (script)
│   ├── Passthrough Manager (script)
│   └── Hand Gesture Input (script)
└── XRInteractionManager
```

---

## Step 9: Test in Editor

1. **Play Mode**
   - Click **Play** button
   - In Game view, you should see the scene
   - You won't see VR visuals in editor, but scripts will work

2. **Check Console for Errors**
   - **Window** → **General** → **Console**
   - Look for red error messages
   - Fix any script assignment issues

---

## Step 10: Build for Quest 3

1. **Connect Quest 3 via USB**

2. **Build and Run**
   - **File** → **Build and Run**
   - Choose location to save APK: `/home/pouya/Develop/VR/VRHeatmapDemo.apk`
   - Wait for build (5-15 minutes on first build)

3. **On Your Headset**
   - A dialog appears asking to allow installation
   - Confirm with controller
   - App launches automatically

---

## Step 11: Controls on Quest 3

| Action | Input |
|--------|-------|
| Toggle Heatmap | Y button (left controller) or A button (right) |
| Increase Opacity | Right thumbstick UP |
| Decrease Opacity | Right thumbstick DOWN |
| Hand Pinch | Pinch gesture (thumb + index) to toggle |
| Hand Grab | Full grip gesture to adjust opacity |

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Black screen on headset | Check XR Origin is in scene, enable development mode |
| Can't see image panel | Adjust RectTransform scale, verify position is in front (Z > 0) |
| Textures not appearing | Ensure "Textures/" folder path is correct in ImageManager |
| Scripts not working | Verify all component references are assigned in Inspector |
| Build fails | Check Android SDK is installed, API level 31+ |
| Hand tracking not working | Enable in Project Settings → XR Plugin Management |
| No interaction | Verify InputManager has all 4 scripts assigned |

---

## Next Steps

Once basic app works:

1. **Add UI Menu**
   - Create a panel with buttons
   - Buttons to select different image/heatmap pairs

2. **Add Image Switcher**
   - Create array of image pairs
   - Cycling UI to switch between them

3. **Add Grab/Move Functionality**
   - Make ImagePanel grabbable
   - Drag it around in 3D space

4. **Performance Optimization**
   - Profile in headset (Quest Link)
   - Optimize texture sizes if needed

5. **Polish**
   - Add sound feedback
   - Adjust colors/opacity defaults
   - Create splash screen

