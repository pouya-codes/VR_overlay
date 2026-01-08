# Visual Guide & Architecture Diagrams

---

## 🏗️ Application Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    YOUR VR APP                          │
│                 (VRHeatmapDemo)                         │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  INPUT LAYER (What user does)                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │ Controller Buttons    │  Hand Gestures           │  │
│  │ • Y Button (toggle)   │  • Pinch (toggle)        │  │
│  │ • A Button (toggle)   │  • Grab (opacity)        │  │
│  │ • Right Stick (fade)  │                          │  │
│  └──────────────────────────────────────────────────┘  │
│                       ↓                                 │
│  INPUT PROCESSING (What app does)                      │
│  ┌──────────────────────────────────────────────────┐  │
│  │ HeatmapToggle         │  OpacityController       │  │
│  │ HandGestureInput      │  PassthroughManager      │  │
│  └──────────────────────────────────────────────────┘  │
│                       ↓                                 │
│  CORE LOGIC (Actual work)                              │
│  ┌──────────────────────────────────────────────────┐  │
│  │           ImageManager                          │  │
│  │  • Load H&E texture                             │  │
│  │  • Load heatmap texture                         │  │
│  │  • Manage visibility (on/off)                   │  │
│  │  • Manage opacity (0-100%)                      │  │
│  └──────────────────────────────────────────────────┘  │
│                       ↓                                 │
│  DISPLAY LAYER (What user sees)                        │
│  ┌──────────────────────────────────────────────────┐  │
│  │        ImagePanel Canvas (World Space)          │  │
│  │  ┌──────────────────────────────────────────┐   │  │
│  │  │         H&E Base Image (back)            │   │  │
│  │  │  ┌──────────────────────────────────┐   │   │  │
│  │  │  │  Heatmap Overlay (semi-trans)    │   │   │  │
│  │  │  │                                  │   │   │  │
│  │  │  │  (Red/Yellow heat areas)         │   │   │  │
│  │  │  │  Opacity: 0% ← → 100%            │   │   │  │
│  │  │  └──────────────────────────────────┘   │   │  │
│  │  └──────────────────────────────────────────┘   │  │
│  │        (1 meter in front of user)               │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## 🎮 User Interaction Flow

```
APP STARTS
    ↓
┌─────────────────────────────────────────┐
│  Load Textures                          │
│  • H&E image                            │
│  • Heatmap overlay                      │
└─────────────────────────────────────────┘
    ↓
┌─────────────────────────────────────────┐
│  Display to User                        │
│  • Panel at (0, 0, 1.5) meters         │
│  • H&E image visible                    │
│  • Heatmap overlay visible (70%)        │
│  • Passthrough enabled                  │
└─────────────────────────────────────────┘
    ↓
    ├─→ USER PRESSES Y BUTTON
    │       ↓
    │   ┌─────────────────────┐
    │   │ Toggle Heatmap      │
    │   │ ON ←→ OFF           │
    │   └─────────────────────┘
    │       ↓
    │   Update Display
    │
    ├─→ USER MOVES RIGHT STICK UP
    │       ↓
    │   ┌─────────────────────┐
    │   │ Increase Opacity    │
    │   │ (More heatmap)      │
    │   └─────────────────────┘
    │       ↓
    │   Fade animation
    │
    ├─→ USER MOVES RIGHT STICK DOWN
    │       ↓
    │   ┌─────────────────────┐
    │   │ Decrease Opacity    │
    │   │ (Less heatmap)      │
    │   └─────────────────────┘
    │       ↓
    │   Fade animation
    │
    └─→ USER CLOSES APP
            ↓
        PROGRAM EXITS
```

---

## 📁 Folder Structure

```
VRHeatmapDemo/                    ← Your Unity Project
│
├── Assets/                       ← All your content here
│   │
│   ├── Scripts/                  ← 5 C# script files
│   │   ├── ImageManager.cs
│   │   ├── HeatmapToggle.cs
│   │   ├── OpacityController.cs
│   │   ├── PassthroughManager.cs
│   │   └── HandGestureInput.cs
│   │
│   ├── Textures/                 ← Your images
│   │   ├── he_image.png          ← The microscopy image
│   │   └── heatmap.png           ← The AI heatmap overlay
│   │
│   ├── Scenes/                   ← Your scenes
│   │   └── MainScene.unity       ← Main game scene
│   │
│   └── (other folders auto-generated)
│
├── ProjectSettings/              ← Unity config (auto-managed)
│
├── Library/                       ← Cache (auto-generated)
│
├── Temp/                         ← Build temp files
│
└── Packages/                     ← Dependencies
    └── manifest.json
```

---

## 🎯 Scene Hierarchy

```
MainScene.unity
│
├── XR Origin (VR Camera Rig)
│   ├── Camera Offset
│   │   └── Main Camera           ← User's eyes
│   ├── LeftHand Controller       ← Left hand/controller
│   ├── RightHand Controller      ← Right hand/controller
│   └── (other XR components)
│
├── ImagePanel (Canvas - World Space)  ← The floating panel
│   └── HeatmapOverlay            ← Overlay image child
│
├── InputManager (Empty GameObject)   ← All input scripts here
│   ├── ImageManager (component)
│   ├── HeatmapToggle (component)
│   ├── OpacityController (component)
│   ├── PassthroughManager (component)
│   └── HandGestureInput (component)
│
└── Directional Light            ← Scene lighting
```

---

## 🔄 Script Communication

```
┌──────────────────────┐
│  User Input Events   │
│  • Button pressed    │
│  • Thumbstick moved  │
│  • Hand gesture      │
└──────────┬───────────┘
           │
           ↓
┌──────────────────────────────────┐
│  Input Scripts Process            │
│  ├─ HeatmapToggle.cs            │
│  ├─ OpacityController.cs        │
│  └─ HandGestureInput.cs         │
│                                  │
│  Read: "What did user do?"       │
│  Decide: "What should happen?"   │
└──────────┬───────────────────────┘
           │
           ↓
┌──────────────────────────────────┐
│  ImageManager.cs                  │
│  ├─ SetHeatmapVisibility(true)   │
│  ├─ SetHeatmapOpacity(0.5)       │
│  └─ Update display               │
└──────────┬───────────────────────┘
           │
           ↓
┌──────────────────────────────────┐
│  UI Display                       │
│  ├─ ImagePanel                   │
│  └─ HeatmapOverlay              │
│                                  │
│  Result: User sees change        │
└──────────────────────────────────┘
```

---

## 📊 Image Blending

```
WITHOUT BLENDING:
┌──────────────┐
│ Heatmap 100% │
│ H&E 0%       │
└──────────────┘

WITH BLENDING (Opacity Control):

Opacity 0%:
┌──────────────┐
│ Heatmap 0%   │ ← User only sees H&E
│ H&E 100%     │
└──────────────┘

Opacity 50%:
┌──────────────┐
│ Heatmap 50%  │ ← Perfect blend!
│ H&E 50%      │
└──────────────┘

Opacity 100%:
┌──────────────┐
│ Heatmap 100% │ ← User only sees heatmap
│ H&E 0%       │
└──────────────┘

How It Works:
Canvas Group Component sets alpha channel
Alpha = transparency (0 = fully transparent, 1 = fully opaque)
```

---

## 🎮 Controller Layout

```
LEFT HAND                      RIGHT HAND
═════════════                  ═════════════

    Y   X                          B   A
     \ /                            \ /
      □                              □
      |                              |
  ┌───┴───┐                      ┌───┴───┐
  │Thumb  │  ← Analog Stick      │Thumb  │
  │Stick  │                      │Stick  │
  └───────┘                      └───────┘
      
      ↓ (Buttons Below)             ↓

Menu   Grab                    Trigger  Back
[=]    [/]                      [/]     [⌘]
 ↓      ↓                       ↓       ↓
Home   Grip                  Trigger  Back
Button Button              Button   Button
```

**Your App Uses:**
- Y Button: Toggle heatmap
- A Button: Toggle heatmap (alternative)
- Right Thumbstick: Adjust opacity
- Trigger: Hand tracking interaction

---

## 🎨 Texture File Requirements

```
H&E Image File:
┌─────────────────────┐
│ Format: PNG/JPG     │
│ Size: 1024×1024     │
│ Color: sRGB         │
│ Has Alpha: NO       │
│ File: he_image.png  │
└─────────────────────┘

Heatmap Overlay File:
┌─────────────────────────────┐
│ Format: PNG (with alpha)    │
│ Size: 1024×1024 (same!)     │
│ Color: sRGB                 │
│ Has Alpha: YES ← Important! │
│ File: heatmap.png           │
└─────────────────────────────┘

In Scene:
  He_image (Back layer)
      ↓
  heatmap (Front layer, semi-transparent)
      ↓
  Result: Blended image visible to user
```

---

## 🚀 Build Pipeline

```
Source Code (Your scripts + scene)
    ↓
┌─────────────────────────────────┐
│ COMPILATION                     │
│ C# → IL (Intermediate Language) │
└────────────┬────────────────────┘
             ↓
┌─────────────────────────────────┐
│ IL2CPP COMPILATION (First time) │
│ IL → ARM64 Native Code          │
│ (Takes 10-20 min on first build)│
└────────────┬────────────────────┘
             ↓
┌─────────────────────────────────┐
│ LINKING                         │
│ Link all dependencies           │
└────────────┬────────────────────┘
             ↓
┌─────────────────────────────────┐
│ APK CREATION                    │
│ Package as .apk file            │
└────────────┬────────────────────┘
             ↓
┌─────────────────────────────────┐
│ INSTALLATION (ADB)              │
│ Push to Quest 3                 │
│ Install on headset              │
└────────────┬────────────────────┘
             ↓
┌─────────────────────────────────┐
│ APP LAUNCH                      │
│ Quest OS runs your app          │
└─────────────────────────────────┘
```

---

## 🔄 Iteration Cycle (After First Build)

```
Edit Script
(Ctrl+S to save)
    ↓
    └─→ Auto-compile
        (Watch bottom right: "Compiling...")
    ↓
File → Build and Run
(2-5 minutes, much faster than first build)
    ↓
On Headset:
• Old app uninstalls
• New app installs
• App launches
    ↓
Test → Fix → Repeat
```

---

## 📈 Performance Targets

```
Quest 3 Recommended:
┌─────────────────────────────────┐
│ Target FPS:        90 FPS       │
│ Resolution:        1280×1280    │
│ Texture Max Size:  2048×2048    │
│ Hand Tracking:     ~5-10% CPU   │
│ Passthrough:       ~10-15% GPU  │
│ Overall:          < 90% GPU    │
│                   < 90% CPU    │
└─────────────────────────────────┘

What To Check:
1. FPS counter (Performance Panel in headset)
2. GPU usage
3. CPU usage
4. Thermal status (not overheating)
5. Battery drain rate

If Performance Bad:
• Reduce texture size: 2048 → 1024
• Reduce UI complexity
• Profile with Android Profiler
```

---

## 🎓 Development Learning Path

```
PHASE 1: Setup & Installation
├─ Install software
├─ Connect hardware
└─ Verify everything works

PHASE 2: Basic Project
├─ Create scenes
├─ Add textures
├─ Basic display

PHASE 3: Interactivity
├─ Add buttons
├─ Toggle visibility
├─ Adjust opacity

PHASE 4: Polish
├─ Optimize performance
├─ Add extra features
├─ Test thoroughly

PHASE 5: Publish (Optional)
├─ App Lab submission
├─ Gather feedback
├─ Iterate based on feedback
```

---

## 🎯 Success Milestones

```
Milestone 1: Software Ready ✓
└─ Unity installed
└─ Android SDK ready
└─ Quest connected

Milestone 2: Project Created ✓
└─ Scene exists
└─ Scripts compiled
└─ No errors

Milestone 3: First Build ✓
└─ APK built successfully
└─ Installed on headset
└─ App launches without crashing

Milestone 4: Basic Functionality ✓
└─ See images
└─ Toggle works
└─ Opacity control works

Milestone 5: Polished Product ✓
└─ All features working
└─ Good performance
└─ Ready to share!
```

---

**Use this visual guide while reading the detailed documentation!**

Print this page as a reference poster for your desk! 📌

