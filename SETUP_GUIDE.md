# VR AI Heatmap Overlay Demo - Complete Setup Guide
## For Meta Quest 3 (First Time Users)

---

## Part 1: Prerequisites & Setup

### Step 1.1: Install Required Software

1. **Download & Install Unity Hub**
   - Go to [unity.com/download](https://unity.com/download)
   - Download Unity Hub
   - Create a free Unity account

2. **Install Unity LTS Version**
   - Open Unity Hub
   - Click **Installs** → **Install Editor**
   - Select the latest **LTS version** (e.g., 2022 LTS or 2023 LTS)
   - When installing, add **Android Build Support** and **OpenXR Plugin**

3. **Install Android SDK & NDK**
   - In Unity Hub → **Preferences** → **External Tools**
   - Click **Android SDK & NDK Tools** → **Install with Unity (recommended)**
   - Or manually: [Android Studio](https://developer.android.com/studio)

4. **Install Meta XR SDK**
   - Download from [Meta Developers](https://developers.meta.com/quest/downloads/)
   - Look for "Meta XR SDK" or "Oculus Integration"

---

### Step 1.2: Setup Meta Quest 3 Developer Mode

1. **Enable Developer Mode on Your Headset**
   - Put on the Meta Quest 3 headset
   - Go to **Settings** → **System** → **Developer**
   - Toggle **Developer Mode** ON
   - Accept the warning

2. **Connect Quest 3 to Computer**
   - Connect via USB-C cable
   - On your headset: confirm "Allow USB Debugging"
   - On PC: Download [Android Debug Bridge (ADB)](https://developer.android.com/tools/releases/platform-tools)
   - Or use it from Android SDK folder

3. **Verify Connection**
   ```bash
   adb devices
   ```
   - You should see your Quest 3 listed

---

### Step 1.3: Prepare Assets

1. **Create H&E Pathology Image**
   - If you don't have one: download a sample H&E image from online pathology resources
   - Save as **he_image.png** (or .jpg)
   - Recommended size: 1024×1024 or 2048×2048 pixels

2. **Create AI Heatmap Overlay**
   - Create a transparent heatmap image (same resolution as H&E)
   - Use red/yellow colors with alpha transparency
   - Save as **heatmap.png** with transparency channel
   - Or download a sample heatmap

3. **Organize Assets Folder**
   ```
   Assets/
   ├── Textures/
   │   ├── he_image.png
   │   └── heatmap.png
   └── Scenes/
       └── MainScene.unity
   ```

---

## Part 2: Create Unity Project

### Step 2.1: Create New Project

1. Open **Unity Hub**
2. Click **New Project**
3. Select **3D (URP)** template
4. Name: `VRHeatmapDemo`
5. Location: `/home/pouya/Develop/VR/VRHeatmapDemo`
6. Click **Create Project**
7. Wait for initialization (2-5 minutes)

---

### Step 2.2: Import Meta XR SDK

1. In Unity, go to **Window** → **TextMesh Pro** → **Import TMP Essentials** (if prompted)

2. Download Meta XR SDK (com.meta.xr package):
   - Go to **Assets** → **Import Package** → **Custom Package**
   - Select the Meta XR SDK .unitypackage file
   - Click **Import**

3. When prompted, accept the automated fixes

---

### Step 2.3: Configure Android Build Settings

1. **Switch Platform to Android**
   - **File** → **Build Settings**
   - Click **Android**
   - Click **Switch Platform**
   - Wait for compilation

2. **Configure Player Settings**
   - **Edit** → **Project Settings** → **Player**
   - Set **Product Name**: `VRHeatmapDemo`
   - Set **Company Name**: `YourName`
   - Scroll to **Android** tab:
     - **Scripting Backend**: IL2CPP
     - **Target API Level**: API 31 or higher
     - **Minimum API Level**: API 24 or higher
     - Check **ARM64** checkbox

3. **Configure XR Settings**
   - **Edit** → **Project Settings** → **XR Plug-in Management**
   - Enable **OpenXR**
   - Select **Meta Quest 3** as target device
   - Add **Hand Tracking** and **Passthrough** features

---

## Part 3: Scene Setup in Unity

### Step 3.1: Prepare the Scene

1. **Create Main Scene**
   - Right-click in **Assets/Scenes** folder
   - **Create** → **Scene** → name it `MainScene`
   - Double-click to open it

2. **Setup Camera**
   - Delete the default **Main Camera**
   - **GameObject** → **XR** → **XR Origin (VR rig)**
   - This automatically creates the proper XR setup

3. **Enable Mixed Reality (Passthrough)**
   - In **Hierarchy**, select **XR Origin**
   - In **Inspector**, find **XR Origin** component
   - Make sure it's configured for OpenXR

---

### Step 3.2: Import Textures

1. **Create Textures Folder**
   - In **Assets**, create folder `Textures`

2. **Import Images**
   - Drag your `he_image.png` into **Assets/Textures**
   - Drag your `heatmap.png` into **Assets/Textures**
   - Select each and configure:
     - **Texture Type**: Default
     - **sRGB**: Checked
     - Click **Apply**

---

### Step 3.3: Create Image Panel

1. **Create Canvas for 3D World Space**
   - **GameObject** → **UI** → **Canvas - World Space**
   - Name it `ImagePanel`
   - In **Inspector**, set **Canvas** → **Render Mode** to **World Space**

2. **Configure Canvas Transform**
   - **Position**: (0, 0, 1.5) — 1.5 meters in front of user
   - **Scale**: (0.001, 0.001, 0.001) — scale down for UI display
   - **Rotation**: (0, 0, 0)

3. **Add Image Component**
   - Select **ImagePanel** → **Add Component** → **Image**
   - Drag your `he_image.png` into the **Source Image** field
   - Set **Aspect Ratio Fitter** → **Preferred Width**: 1024, **Preferred Height**: 1024

---

## Part 4: C# Scripts

See the code files created in this directory:
- `ImageManager.cs` - Manages H&E and heatmap textures
- `HeatmapToggle.cs` - Toggle heatmap visibility
- `OpacityController.cs` - Control heatmap opacity
- `PassthroughManager.cs` - Enable passthrough mode
- `HandGestureInput.cs` - Hand gesture detection

---

## Part 5: Build & Deploy

### Step 5.1: First Build

1. **Connect Quest 3** via USB

2. **Build Settings**
   - **File** → **Build Settings**
   - Switch to **Android**
   - Add open scenes: **Assets/Scenes/MainScene.unity**

3. **Build & Run**
   - Click **Build and Run**
   - Save APK as `VRHeatmapDemo.apk`
   - Unity will compile and deploy to your Quest 3
   - **First build takes 5-15 minutes**

4. **On Your Headset**
   - You'll see a prompt to allow installation
   - Confirm with controller
   - App will launch automatically

---

### Step 5.2: Troubleshooting First Build

| Issue | Solution |
|-------|----------|
| "ADB not found" | Add Android SDK path to Unity preferences |
| "Device not recognized" | Restart USB connection, update ADB |
| "Build fails" | Ensure Android SDK API 31+ is installed |
| "App crashes on launch" | Check Logcat: `adb logcat -s Unity` |

---

## Part 6: Iterate & Test

1. **Put on headset and test:**
   - See floating image panel with H&E image
   - Press controller trigger to toggle heatmap
   - Use grip button to adjust opacity

2. **Quick Iteration Loop:**
   - Edit scripts in Unity
   - **File** → **Build and Run**
   - ~2-3 minutes per iteration

3. **Enable Passthrough**
   - On headset: Press **Home** button
   - Settings → **Mixed Reality** → **Passthrough** ON
   - Restart app

---

## Common Tips

- **Performance**: Keep textures 2048×2048 or smaller
- **Hand Tracking**: Works better in well-lit environments
- **Testing**: Use **Play Mode** in Unity Editor (won't show VR, but faster iteration)
- **Debugging**: Check Logcat for errors with ADB

---

## Next Steps

Once basic app works:
1. Add multiple image pairs
2. Add UI menu for selection
3. Implement grab/move functionality
4. Add scaling controls
5. Fine-tune opacity slider

