# VR Heatmap App - Quick Reference & Cheat Sheet

Perfect for your first VR development experience!

---

## 📱 Controller Layout (Meta Quest 3)

```
LEFT CONTROLLER              RIGHT CONTROLLER
┌──────────────┐             ┌──────────────┐
│   [Y]  [X]   │             │   [B]  [A]   │
│     Menu      │             │     Back     │
│   Analog      │             │   Analog     │
│   Stick       │             │   Stick      │
│              │             │              │
│  Trigger ─→  │             │  ← Trigger   │
│  Grip ──→     │             │  ← Grip      │
└──────────────┘             └──────────────┘
```

### Your App Controls:

| **Button** | **Action** |
|-----------|-----------|
| **Y or A** | Toggle Heatmap On/Off |
| **Right Thumbstick UP** | Increase Heatmap Opacity |
| **Right Thumbstick DOWN** | Decrease Heatmap Opacity |
| **Pinch Gesture** (thumb + index) | Toggle Heatmap (hand tracking) |
| **Full Grip** (closed fist) | Adjust Opacity (hand tracking) |

---

## 🎯 Quick Development Workflow

### First Time Setup (30 minutes):
```bash
1. Install Unity Hub + LTS version
2. Install Android SDK & NDK
3. Enable Quest Developer Mode
4. Connect Quest via USB
5. Create Unity project "VRHeatmapDemo"
```

### Create Your App (1-2 hours):
```bash
1. Create Assets/Scripts, Assets/Textures, Assets/Scenes folders
2. Import your he_image.png and heatmap.png
3. Create MainScene with XR Origin
4. Create ImagePanel (Canvas World Space)
5. Add all 5 C# scripts to InputManager GameObject
6. Assign script references in Inspector
```

### Test & Deploy (10-30 minutes):
```bash
1. File → Build Settings → Add Scene
2. Switch Platform to Android
3. Connect Quest 3
4. File → Build and Run
5. Wait 5-15 minutes for build
```

---

## 📁 Complete File Structure

```
VRHeatmapDemo/ (Unity Project Root)
├── Assets/
│   ├── Scripts/
│   │   ├── ImageManager.cs ← Main image/heatmap handler
│   │   ├── HeatmapToggle.cs ← On/off button
│   │   ├── OpacityController.cs ← Fade in/out
│   │   ├── PassthroughManager.cs ← Mixed reality
│   │   ├── HandGestureInput.cs ← Hand tracking
│   │   └── ImagePairManager.cs ← Multiple images
│   ├── Textures/
│   │   ├── he_image.png ← Your H&E image
│   │   └── heatmap.png ← Your AI heatmap (WITH transparency)
│   ├── Scenes/
│   │   └── MainScene.unity ← Your main scene
│   └── Resources/ (auto-created if needed)
│
├── ProjectSettings/
└── Packages/
```

---

## 🔧 Script Reference

### ImageManager.cs
**Purpose**: Display and manage H&E + heatmap textures

**Key Methods**:
```csharp
imageManager.SetHeatmapVisibility(true/false);  // Show/hide heatmap
imageManager.SetHeatmapOpacity(0.5f);            // 0-1, where 1 is fully visible
imageManager.GetHeatmapOpacity();                // Get current opacity
imageManager.IsHeatmapVisible();                 // Check if visible
```

### HeatmapToggle.cs
**Purpose**: Toggle heatmap with buttons or gestures

**Listens to**:
- Y button (left controller trigger)
- A button (right controller trigger)
- Hand pinch gesture

### OpacityController.cs
**Purpose**: Adjust heatmap transparency

**Listens to**:
- Right thumbstick UP/DOWN
- Grip buttons

### PassthroughManager.cs
**Purpose**: Enable mixed reality (see real world)

**Key Methods**:
```csharp
passthroughManager.EnablePassthrough();      // Show real world
passthroughManager.DisablePassthrough();     // Hide real world
passthroughManager.TogglePassthrough();      // Switch modes
```

### HandGestureInput.cs
**Purpose**: Hand tracking for natural interaction

**Gestures**:
- **Pinch**: Thumb + index finger touching
- **Grab**: All fingers closed (fist)

---

## 🎨 Asset Preparation Tips

### H&E Image
- **Format**: PNG or JPG
- **Recommended Size**: 1024×1024 or 2048×2048
- **Color Space**: sRGB
- **What it looks like**: Purple/pink stained tissue under microscope
- **Free Sample**: Search "H&E pathology sample image"

### Heatmap Overlay
- **Format**: PNG with transparency
- **Recommended Size**: Same as H&E (1024×1024)
- **Color**: Red/yellow/green hues
- **Transparency**: Use alpha channel (PNG-24 or PNG-32)
- **Importance**: Transparency = how transparent the heatmap overlay is
- **Easy way to create**: 
  - Use an online tool like Photopea.com
  - Create a colored layer
  - Adjust opacity
  - Export as PNG with transparency

---

## 🐛 Common Problems & Solutions

### "Scripts not assigned"
❌ Problem: Red error messages about missing references
✅ Solution:
1. Select InputManager in Hierarchy
2. Drag ImagePanel to all script "Image Manager" fields
3. Ensure each script field has a reference

### "Textures not loading"
❌ Problem: Image panel appears black
✅ Solution:
1. Verify image files in `Assets/Textures/`
2. Check path in ImageManager: `Textures/he_image` (no extension!)
3. Select texture → Inspector → verify sRGB is Checked
4. Try "Set Native Size" button

### "Build fails with 'ADB not found'"
❌ Problem: Cannot find Android Debug Bridge
✅ Solution:
1. Edit → Preferences → External Tools
2. Set Android SDK path manually
3. Or download Android Studio and let it install SDK

### "Nothing appears in headset"
❌ Problem: Blank screen or black screen
✅ Solution:
1. Verify XR Origin is in scene (not Main Camera!)
2. Check ImagePanel position is (0, 0, 1.5) or higher
3. Ensure OpenXR is enabled in XR Plugin Management
4. Check headset is in Developer Mode

### "Hand tracking not working"
❌ Problem: Hand gestures don't trigger actions
✅ Solution:
1. Edit → Project Settings → XR Plugin Management
2. Add "Hand Tracking" to Interaction Profiles
3. Ensure good lighting (hand tracking needs visibility)
4. Check hand confidence by looking at Logcat

---

## 📊 Performance Tips

| Action | Performance Impact |
|--------|-------------------|
| Texture Size | Large = more memory. Keep ≤ 2048×2048 |
| Passthrough | Minimal impact on Quest 3 |
| Hand Tracking | ~5-10% CPU, needs good lighting |
| Multiple Images | Each texture uses memory. 3-5 pairs = safe |
| Alpha Blending | Minimal impact (quest 3 can handle it) |

---

## 🚀 Next Features (After Basic App Works)

### Easy Additions:
1. **UI Menu** - Select images from list
2. **Reset Button** - Reset opacity/visibility
3. **Screenshot Button** - Capture what user sees
4. **Settings Panel** - Toggle passthrough, hand tracking

### Medium Additions:
5. **Image Grabbing** - Pick up and move the panel
6. **Scaling** - Make image bigger/smaller
7. **Rotation** - Rotate the panel
8. **Sound Effects** - Audio feedback on interactions

### Advanced Additions:
9. **Ray Casting** - Point at objects to interact
10. **Multi-user Sync** - Share view with others (networking)
11. **Recording** - Record what user sees

---

## 🎮 Testing in Editor vs Headset

| Feature | Editor | Headset |
|---------|--------|---------|
| See VR view | ❌ No | ✅ Yes |
| Test scripts | ✅ Yes | ✅ Yes |
| Test UI layout | ✅ Partial | ✅ Full |
| Test hand tracking | ❌ No | ✅ Yes |
| Test controllers | ❌ No | ✅ Yes |
| Quick iteration | ✅ Fast | ❌ Slower (build time) |

**Best Practice**: Develop in Editor for speed, test on headset frequently.

---

## 📞 Debugging on Headset

### View Error Logs:
```bash
# On PC while app is running on Quest
adb logcat -s Unity

# Shows all errors and Debug.Log messages
```

### Common Debug Messages:
```
"H&E image loaded: 1024x1024"        ✅ Good - images loading
"Failed to load H&E image"           ❌ Bad - path wrong
"Heatmap toggled: ON"                ✅ Good - buttons working
"Passthrough enabled"                ✅ Good - mixed reality active
```

---

## 🔄 Build & Iteration Cycle

```
Edit Script
   ↓
Save (Ctrl+S)
   ↓
File → Build and Run
   ↓
Build starts (5-15 min first time, 2-5 min after)
   ↓
Installs to Quest
   ↓
App launches automatically
   ↓
Test on headset
   ↓
Back to step 1
```

**Total iteration time**: 5-15 minutes (plan accordingly!)

---

## 💡 Pro Tips

1. **Save frequently** - Script changes auto-compile, but save scene changes
2. **Use Prefabs** - Save complex objects as prefabs for reuse
3. **Name everything** - Easy to find in Hierarchy later
4. **Comment your code** - Help future you understand it
5. **Test on device early** - Don't wait until end to test on headset
6. **Use ADB for quick debugging** - Faster than rebuilding

---

## 🎓 Learning Resources

- **Meta Developer Docs**: https://developers.meta.com/documentation/
- **Unity XR Documentation**: https://docs.unity3d.com/Packages/com.unity.xr.openxr/
- **Meta XR SDK GitHub**: https://github.com/oculus-samples
- **OpenXR Spec**: https://www.khronos.org/openxr/

---

**Good luck with your first VR app! 🎉**

Remember: Your first build might take 15 minutes. That's normal. After that, iterations are faster!

