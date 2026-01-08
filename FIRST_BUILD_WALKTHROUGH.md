# 🚀 Your First VR Build - Step by Step Walkthrough

**Estimated Time**: 3-4 hours for complete first setup
- Software setup: 1 hour
- Unity project: 30 minutes
- Scene assembly: 1 hour
- First build: 30-60 minutes (mostly waiting)

---

## ⏰ Timeline & Milestones

### Hour 1: Software Setup
```
0:00 - Start
0:15 - Unity Hub downloaded & installed
0:30 - Unity LTS version installing
0:45 - Android SDK installing
1:00 - Done ✅
```

### Hour 2: Development Environment
```
1:00 - Quest 3 Developer Mode enabled
1:15 - Quest connected via USB
1:30 - ADB verified working
1:45 - Meta XR SDK downloaded
2:00 - Done ✅
```

### Hour 3: Unity Project
```
2:00 - Unity project created
2:10 - Scene imported & configured
2:20 - Scripts copied
2:30 - Textures imported
2:40 - Scene assembled
3:00 - All components connected
3:00 - Done ✅
```

### Hour 4: First Build
```
3:00 - Build started
3:15 - (Still compiling...)
3:30 - (Still compiling...)
3:45 - Build finished 🎉
3:50 - App on headset testing
4:00 - Success! 🎊
```

---

## 🛠️ Detailed Step-by-Step

### PART 1: Software Installation (Follow in Order!)

#### Step 1.1: Install Unity Hub
1. Go to https://unity.com/download
2. Click **Download Unity Hub** (Windows/Mac/Linux)
3. Run installer
4. Open Unity Hub
5. Create a free Unity account and log in
⏱️ **Time: 10 minutes**

#### Step 1.2: Install Unity LTS
1. In Unity Hub, click **Installs** on left sidebar
2. Click **Install Editor** button
3. Select **2023 LTS** (or latest LTS)
4. Click **Next**
5. When asked "Add modules":
   - ✅ Check **Android Build Support**
   - ✅ Check **OpenXR Plugin**
6. Click **Install**
7. **Wait for installation** (30-45 minutes, make a coffee ☕)
⏱️ **Time: 45 minutes**

#### Step 1.3: Install Android SDK
1. Unity Hub → **Preferences** (top right)
2. **External Tools** on left
3. Scroll to **Android SDK & NDK**
4. Click **Install with Unity (Recommended)**
5. Agree to terms
6. **Wait for download** (15-20 minutes)
7. Click **Done**
⏱️ **Time: 20 minutes**

---

### PART 2: Prepare Quest 3

#### Step 2.1: Enable Developer Mode
1. **Put on your Meta Quest 3 headset**
2. Navigate to **Settings**
3. Go to **System**
4. Find **Developer**
5. Toggle **Developer Mode** ON
6. See warning message → Accept it
7. **Take off headset** for now
⏱️ **Time: 5 minutes**

#### Step 2.2: Connect & Verify
1. **Connect Quest 3 to PC via USB-C cable**
   - Use a good quality cable (not cheap one)
   - Connect to Quest headset's USB port
2. **On your PC**, open Command Prompt (Windows) or Terminal (Mac/Linux)
3. Type:
   ```bash
   adb devices
   ```
4. You should see:
   ```
   List of attached devices
   emulator-5554  device    ← This is your Quest
   ```
5. If you see it: **Success! ✅**
6. If you don't see it:
   - Check cable
   - On headset: Allow USB Debugging in popup
   - Try again
⏱️ **Time: 5 minutes**

---

### PART 3: Prepare Assets

#### Step 3.1: Get Images
Choose ONE of these options:

**Option A: Use Sample Images** (Easiest)
1. Search Google: "H&E stain pathology image"
2. Download any PNG or JPG
3. Save to Desktop as `he_image.png`
4. Create a heatmap: 
   - Go to Photopea.com (free Photoshop-like)
   - New image: 1024×1024
   - Create red/yellow rectangle
   - Export as PNG with transparency
   - Save as `heatmap.png`

**Option B: Use Your Own**
1. Have your H&E image ready
2. Have your AI heatmap ready (must have transparency!)
3. Rename them:
   - `he_image.png`
   - `heatmap.png`

⏱️ **Time: 10-30 minutes**

#### Step 3.2: Verify Image Files
1. Create folder on Desktop: `VRAssets`
2. Put both images inside:
   - `he_image.png` ✓
   - `heatmap.png` ✓
3. Note the folder location for later
⏱️ **Time: 2 minutes**

---

### PART 4: Create Unity Project

#### Step 4.1: Create New Project
1. Open **Unity Hub**
2. Click **New Project** (top right)
3. Select template: **3D (URP)** or **3D (Built-in)**
4. **Project name**: `VRHeatmapDemo`
5. **Location**: `/home/pouya/Develop/VR/VRHeatmapDemo`
6. Click **Create Project**
7. **Wait for initialization** (2-5 minutes)
8. Unity editor opens automatically

⏱️ **Time: 10 minutes**

#### Step 4.2: Import Meta XR SDK
1. In Unity, you'll see welcome screen
2. Click **Window** → **TextMesh Pro** → **Import TMP Essentials**
3. Click **Import** if dialog appears

Now import Meta XR SDK:
1. Download from: https://developers.meta.com/documentation/unity/
   - Look for "Meta XR SDK" or download link
   - Save the `.unitypackage` file

2. In Unity: **Assets** → **Import Package** → **Custom Package**
3. Find the Meta XR SDK `.unitypackage` file
4. Click **Import**
5. Unity asks "Do you want automated fixes?" → Click **Yes**
6. **Wait for import** (30 seconds - 2 minutes)

✅ If you see no errors, you're good!

⏱️ **Time: 15 minutes**

---

### PART 5: Create Folder Structure

#### Step 5.1: Create Folders
In Project panel (bottom left):
1. Right-click **Assets** folder
2. **Create** → **Folder** → name it `Scripts`
3. Right-click **Assets** folder again
4. **Create** → **Folder** → name it `Textures`
5. Right-click **Assets** folder again
6. **Create** → **Folder** → name it `Scenes`

You should now have:
```
Assets/
├── Scripts/
├── Textures/
├── Scenes/
└── (other default folders)
```

⏱️ **Time: 2 minutes**

#### Step 5.2: Import Images
1. In File Explorer, go to your `VRAssets` folder
2. Drag `he_image.png` into Unity **Textures** folder
3. Drag `heatmap.png` into Unity **Textures** folder
4. Wait for import (3-5 seconds)
5. In Unity, select `he_image.png`
   - In Inspector on right:
   - **Texture Type**: Default
   - **sRGB (Color Texture)**: Checked ✅
   - Click **Apply**
6. Select `heatmap.png`
   - **Texture Type**: Default
   - **sRGB**: Checked ✅
   - **Alpha Source**: **Input Texture Alpha** (IMPORTANT!)
   - Click **Apply**

⏱️ **Time: 5 minutes**

---

### PART 6: Copy C# Scripts

#### Step 6.1: Create Script Files
1. In project, right-click **Assets/Scripts**
2. **Create** → **C# Script** → name it `ImageManager.cs`
3. Double-click to open in editor
4. **Delete all existing code** (select all, delete)
5. **Paste code from `ImageManager.cs`** file (from this guide)
6. **Save** (Ctrl+S)
7. Return to Unity

Repeat for each script:
- `HeatmapToggle.cs`
- `OpacityController.cs`
- `PassthroughManager.cs`
- `HandGestureInput.cs`

**Total: 5 scripts**

⏱️ **Time: 10 minutes**

---

### PART 7: Create Scene

#### Step 7.1: Create Main Scene
1. In Project, right-click **Assets/Scenes**
2. **Create** → **Scene** → name it `MainScene`
3. Double-click `MainScene` to open it

You see default scene with:
- Main Camera (delete this!)
- Directional Light (keep this)

#### Step 7.2: Delete Main Camera
1. In Hierarchy (left panel), click **Main Camera**
2. Press **Delete** key
3. It disappears ✓

#### Step 7.3: Add XR Rig
1. In Hierarchy, right-click empty space
2. **GameObject** → **XR** → **XR Origin (VR Rig)**
3. A new object appears called "XR Origin"
4. This is your VR camera replacement ✓

Your Hierarchy now shows:
```
MainScene
├── Directional Light
└── XR Origin
    ├── Camera Offset
    │   └── Main Camera (new, auto-created)
    └── (controller objects)
```

⏱️ **Time: 3 minutes**

---

### PART 8: Create Image Panel

#### Step 8.1: Create Canvas
1. In Hierarchy, right-click empty space
2. **GameObject** → **UI** → **Canvas - World Space**
3. A "Canvas" appears
4. Rename it to `ImagePanel` (right-click → Rename)

#### Step 8.2: Configure Canvas
1. Select `ImagePanel` in Hierarchy
2. In Inspector (right), find **Canvas** component
3. Set **Render Mode** to **World Space**
4. Below, find **Canvas Scaler** component
5. Set **UI Scale Mode** to **Scale with Screen Size**

#### Step 8.3: Position the Panel
Still with `ImagePanel` selected:
1. Find **RectTransform** component in Inspector
2. Set values:
   - **Position X**: 0
   - **Position Y**: 0
   - **Position Z**: 1.5 ← (1.5 meters in front!)
   - **Rotation**: (0, 0, 0)
   - **Scale**: (0.001, 0.001, 0.001) ← Small scale for VR
3. Scroll down in RectTransform:
   - **Preferred Width**: 1024
   - **Preferred Height**: 1024

#### Step 8.4: Add Base Image (H&E)
1. Select `ImagePanel` in Hierarchy
2. In Inspector, click **Add Component**
3. Search "Image" and click **Image**
4. The **Image** component appears
5. Click the circle next to **Source Image**
6. Search "he_image" and select `he_image` texture
7. Check **Preserve Aspect** checkbox ✅
8. Click **Set Native Size** button

#### Step 8.5: Create Heatmap Overlay
1. Right-click `ImagePanel` in Hierarchy
2. **Create Empty**
3. Name it `HeatmapOverlay`
4. Select `HeatmapOverlay`
5. In Inspector, **RectTransform**:
   - **Position X**: 0
   - **Position Y**: 0
   - **Position Z**: 0 ← (Same as parent, just on top)
   - **Anchored Position X**: 0
   - **Anchored Position Y**: 0
   - **Size Delta X**: 1024
   - **Size Delta Y**: 1024

#### Step 8.6: Add Heatmap Image
1. Select `HeatmapOverlay`
2. **Add Component** → **Image**
3. **Source Image**: Select `heatmap` texture
4. **Preserve Aspect**: Checked ✅
5. **Set Native Size**: Click this button

#### Step 8.7: Add Canvas Group (for opacity)
1. Select `HeatmapOverlay`
2. **Add Component** → **Canvas Group**
3. Set **Alpha**: 0.7 (70% opacity)

Your Hierarchy now shows:
```
XR Origin
├── Camera Offset
│   └── Main Camera
├── (Controllers)
├── ImagePanel
│   └── HeatmapOverlay
└── Directional Light
```

⏱️ **Time: 15 minutes**

---

### PART 9: Add Scripts to Scene

#### Step 9.1: Create Input Manager
1. In Hierarchy, right-click empty space
2. **Create Empty**
3. Name it `InputManager`
4. This will hold all input-related scripts

#### Step 9.2: Add ImageManager to Panel
1. Select `ImagePanel` in Hierarchy
2. **Add Component** → search "ImageManager" → click it
3. In Inspector, drag `ImagePanel` to **Base Image Display**
4. In Inspector, drag `HeatmapOverlay` to **Heatmap Image Display**
5. Verify paths:
   - **HE Image Path**: `Textures/he_image`
   - **Heatmap Image Path**: `Textures/heatmap`

#### Step 9.3: Add Input Scripts
1. Select `InputManager` in Hierarchy
2. **Add Component** → search "HeatmapToggle" → click it
3. **Add Component** → search "OpacityController" → click it
4. **Add Component** → search "PassthroughManager" → click it
5. **Add Component** → search "HandGestureInput" → click it

#### Step 9.4: Assign References
For each script component on `InputManager`:
1. Find **Image Manager** field
2. Drag `ImagePanel` to this field

For **Heatmap Toggle**:
- Drag `ImagePanel` to **Image Manager**

For **Opacity Controller**:
- Drag `ImagePanel` to **Image Manager**

For **Hand Gesture Input**:
- Drag `InputManager` to **Heatmap Toggle**
- Drag `InputManager` to **Opacity Controller**

**All green checkmarks should appear next to references** ✓

⏱️ **Time: 10 minutes**

---

### PART 10: Configure Build Settings

#### Step 10.1: Switch to Android
1. **File** → **Build Settings**
2. In left panel, click **Android**
3. Click **Switch Platform** button
4. **Wait for recompilation** (3-5 minutes)
5. When done, "Android" will be highlighted in bold

#### Step 10.2: Add Scene
1. Still in Build Settings
2. Click **Add Open Scenes** button
3. `MainScene` should appear in the list

#### Step 10.3: Configure Player Settings
1. Still in Build Settings
2. Click **Player Settings** button
3. In Inspector, scroll to **Player** section
4. Set:
   - **Product Name**: `VRHeatmapDemo`
   - **Company Name**: Your name
5. Scroll down to **Android** section:
   - **Scripting Backend**: IL2CPP ← Click dropdown, select this
   - **Target API Level**: API 31 or higher
   - **Minimum API Level**: API 24 or higher
6. Scroll to **Architecture**:
   - Check ✅ **ARM64**

#### Step 10.4: Configure XR Settings
1. **Edit** → **Project Settings** (keep this open)
2. Left panel: **XR Plug-in Management**
3. Check the **OpenXR** checkbox ✅
4. If dropdown appears below, select **Meta Quest 3**
5. You might see "Interaction Profiles", click it
6. Add **Hand Interaction Profile** if not present

✅ All settings configured!

⏱️ **Time: 10 minutes**

---

### PART 11: Test in Editor

#### Step 11.1: Play Mode Test
1. Close Build Settings
2. In main editor, click **Play** button (top center)
3. Scene starts playing
4. Check Console (bottom) for red errors
5. If errors, fix them (usually reference issues)
6. Click **Play** again to stop

⏱️ **Time: 5 minutes**

---

### PART 12: First Build!

#### Step 12.1: Connect Quest
1. **Connect Quest 3 to PC via USB cable**
2. In Command Prompt, type:
   ```bash
   adb devices
   ```
3. Verify Quest appears ✓

#### Step 12.2: Build and Run
1. **File** → **Build Settings**
2. Make sure Android is selected
3. Click **Build and Run**
4. Choose location to save APK: `/home/pouya/Develop/VR/VRHeatmapDemo.apk`
5. Click **Save**
6. **NOW THE WAIT BEGINS** ☕
   - First build: **10-20 minutes** (compiling IL2CPP)
   - Unity will show progress at bottom
   - Don't close Unity or unplug Quest!

#### Step 12.3: On Your Headset
1. **Don't put on headset yet!**
2. When Unity finishes build (it says "Build complete")
3. You see: "Installing app to Quest..."
4. **Now put on headset**
5. You see prompt: "Allow installation?"
6. Grab controller, press trigger to confirm
7. App installs (30 seconds)
8. App launches automatically 🎉

#### Step 12.4: First Test
1. You should see:
   - ✅ A floating panel in front of you
   - ✅ H&E image on the panel
   - ✅ Red/yellow heatmap overlay
   - ✅ Both semi-transparent

2. Test interactions:
   - Press **Y button** → Heatmap disappears (or reappears) ✓
   - Move **Right Stick UP** → Heatmap gets more transparent ✓
   - Move **Right Stick DOWN** → Heatmap gets more opaque ✓

3. **Success! Your first VR app works!** 🎊

⏱️ **Time: 20-30 minutes total (mostly waiting)**

---

## ✅ Checklist for Success

- [ ] Unity Hub installed
- [ ] Unity LTS version installed
- [ ] Android SDK installed
- [ ] Quest 3 in Developer Mode
- [ ] Quest connects via ADB
- [ ] Project created and Meta XR SDK imported
- [ ] Scripts copied to Assets/Scripts/
- [ ] Images in Assets/Textures/
- [ ] MainScene created with XR Origin
- [ ] ImagePanel canvas configured
- [ ] All scripts added to InputManager
- [ ] All references assigned (no missing red icons)
- [ ] Build Settings: Android platform selected
- [ ] Build Settings: MainScene added
- [ ] Player Settings configured
- [ ] XR Plug-in Management: OpenXR enabled
- [ ] First build successful
- [ ] App runs on headset without crashing
- [ ] See H&E image and heatmap
- [ ] Controls work

---

## 🎉 Congratulations!

You just built your first VR app for Meta Quest 3!

**Next Steps**:
1. Show it to friends! 📹
2. Try different images
3. Explore features in QUICK_REFERENCE.md
4. Add more features (see QUICK_REFERENCE.md "Next Features")

**You made it! Celebrate! 🎊**

