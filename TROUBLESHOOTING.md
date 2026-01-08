# Troubleshooting & Testing Guide

---

## 🧪 Pre-Build Checklist

Before you build to your headset, verify everything:

### Scripts
- [ ] All 5 scripts copied to `Assets/Scripts/`
- [ ] No red compilation errors in Console
- [ ] Scripts appear in Project view

### Textures
- [ ] `he_image.png` in `Assets/Textures/`
- [ ] `heatmap.png` in `Assets/Textures/`
- [ ] Both textures selected and "Apply" button clicked
- [ ] heatmap.png has Alpha Source set to "Input Texture Alpha"

### Scene Setup
- [ ] `MainScene.unity` created in `Assets/Scenes/`
- [ ] Default Main Camera is deleted (replaced with XR Origin)
- [ ] XR Origin present in Hierarchy
- [ ] ImagePanel (Canvas) configured
- [ ] HeatmapOverlay child object exists

### Scripts Assigned
- [ ] ImagePanel has ImageManager component
- [ ] ImagePanel references set in ImageManager Inspector
- [ ] InputManager has HeatmapToggle, OpacityController, PassthroughManager, HandGestureInput
- [ ] All scripts have ImageManager reference assigned

### Build Settings
- [ ] Platform switched to Android
- [ ] MainScene added to Build Scenes
- [ ] Android SDK & NDK installed
- [ ] XR Plugin Management → OpenXR enabled
- [ ] Meta Quest 3 selected as target

### Quest 3 Ready
- [ ] Developer Mode enabled on headset
- [ ] Quest connected via USB
- [ ] `adb devices` shows your Quest
- [ ] No USB Security prompts on headset

---

## 🔴 Critical Errors & Fixes

### Error: "ADB Not Found" / "Cannot connect to device"

**Why**: Android Debug Bridge not configured

**Fix**:
```
1. Open Android Device Monitor / SDK Manager
2. Edit → Preferences → External Tools
3. Set Android SDK path: /path/to/android-sdk
4. Restart Unity
5. Reconnect USB cable
6. On headset: Check USB Debugging permission dialog
```

---

### Error: "Build Failed - Compilation Errors"

**Why**: Script syntax error

**Fix**:
```
1. Check Console for red errors (Ctrl+Shift+C)
2. Double-click error to go to problem line
3. Fix typo or syntax
4. Save script (Ctrl+S)
5. Wait for recompile (watch bottom-right of Unity)
6. Try build again
```

**Common syntax errors**:
- Missing semicolon (;)
- Typo in method name
- Mismatched brackets { } [ ]

---

### Error: "Black Screen / Nothing Visible on Headset"

**Why**: XR not configured or camera issues

**Fix**:
```
1. Check Hierarchy: XR Origin should be there (NOT Main Camera)
2. Select XR Origin → Check Inspector for XR Origin component
3. ImagePanel position: Should be Z > 0 (in front of user)
   - Try Z = 1.5 (1.5 meters away)
4. ImagePanel scale: (0.001, 0.001, 0.001) for proper size
5. Check Play button → Scene tab → see if anything renders
```

---

### Error: "Image Panel Appears as Black Box"

**Why**: Texture loading failed

**Fix**:
```
1. Verify texture files exist:
   Assets/Textures/he_image.png ✓
   Assets/Textures/heatmap.png  ✓

2. Check ImageManager paths:
   HE Image Path: "Textures/he_image"  (NO .png extension!)
   Heatmap Path:  "Textures/heatmap"

3. Select texture in Project:
   Inspector → Compression: Quality
   Inspector → sRGB: Checked
   Click Apply

4. Try manual assignment:
   Select ImagePanel Canvas
   Find ImageManager in Inspector
   Drag he_image.png to "Base Image Display"
   Drag heatmap.png to "Heatmap Image Display"
```

---

### Error: "Controllers Don't Work / No Input Response"

**Why**: Input scripts not assigned or listening

**Fix**:
```
1. Select InputManager in Hierarchy
2. Verify 4 components present:
   ✓ Heatmap Toggle
   ✓ Opacity Controller  
   ✓ Passthrough Manager
   ✓ Hand Gesture Input

3. Each component should have ImageManager assigned
4. Check checkboxes are enabled:
   ✓ Use Controller Input: Checked
   ✓ Use Hand Gestures: Checked
5. Test in Editor Play mode first
6. Check Logcat for errors (see "Debugging" section below)
```

---

### Error: "Build Takes Forever / Stuck at 90%"

**Why**: First build compiles IL2CPP

**Fix**:
```
Normal behavior for FIRST build:
- First build: 10-20 minutes (IL2CPP compilation)
- Second build: 3-5 minutes
- Changes only: 1-2 minutes

Just wait. Don't cancel!

If truly stuck (10+ mins of no progress):
1. Close Visual Studio (if it's compiling there too)
2. Delete folder: /Temp/StagingArea
3. Try build again
```

---

## 🟡 Warnings (Usually OK, But Check)

### Warning: "Unsupported texture format"
- **Cause**: Uncommon image format
- **Fix**: Re-save image as PNG-24 or PNG-32

### Warning: "Hand Tracking not supported"
- **Cause**: Missing hand tracking profile in XR Plugin Management
- **Fix**: 
  ```
  Edit → Project Settings → XR Plugin Management → OpenXR
  Interaction Profiles: Add "Hand Interaction Profile"
  ```

### Warning: "Physics Simulation not running"
- **Cause**: Unrelated to your app
- **Fix**: No action needed

---

## 🧪 Testing Stages

### Stage 1: In Editor (Quick)
```
1. Open MainScene
2. Press Play button
3. Verify no red errors in Console
4. Check Scene view shows ImagePanel and XRRig
5. Stop Play
```

### Stage 2: Android Build (Medium)
```
1. File → Build Settings
2. Switch Platform to Android (2-3 min)
3. Player Settings configured
4. Build APK (no install): 5-10 min
5. This catches build-level errors
```

### Stage 3: Deploy to Device (Full)
```
1. Connect Quest via USB
2. File → Build and Run
3. Confirm USB Debugging on headset
4. Wait for install (5 min)
5. App launches automatically
```

### Stage 4: On Headset Testing
```
Device Tests:
- [ ] App launches without crashing
- [ ] See H&E image on floating panel
- [ ] See heatmap overlay on top
- [ ] Press Y: heatmap toggles on/off
- [ ] Move Right Thumbstick: opacity changes
- [ ] See real world when passthrough on
- [ ] Hand pinch: toggles heatmap
- [ ] Hand grab: adjusts opacity

Control Tests:
- [ ] Y button works
- [ ] A button works
- [ ] Right stick works
- [ ] Grip buttons responsive

Visual Tests:
- [ ] Colors look correct
- [ ] No pixelation/blur
- [ ] Smooth opacity transitions
- [ ] No flickering
```

---

## 🔍 Debugging on Headset

### View Console Output

**On Your PC**:
```bash
# Open Command Prompt and run:
adb logcat -s Unity

# Output looks like:
I Unity: H&E image loaded: 1024x1024
I Unity: Heatmap loaded: 1024x1024
I Unity: Passthrough enabled
```

### Debug Output Meanings

| Message | Meaning |
|---------|---------|
| "H&E image loaded: 1024x1024" | ✅ Textures loaded successfully |
| "Failed to load H&E image" | ❌ Path wrong in ImageManager |
| "Heatmap toggled: ON/OFF" | ✅ Buttons working |
| "Opacity: 50%" | ✅ Opacity control working |
| "Passthrough enabled" | ✅ Mixed reality activated |
| NullReferenceException | ❌ Script reference not assigned |

### Add Custom Debug Output

In your scripts, add before script references:
```csharp
void Start() {
    Debug.Log("ImageManager started");
    if (imageManager == null) {
        Debug.LogError("ImageManager reference is NULL!");
    }
}
```

---

## 📊 Performance Testing

### Check Frame Rate

**On Headset**:
- Hold both controllers up
- A menu appears
- Select "Performance Panel"
- Look for:
  - Target: 90 FPS (Quest 3)
  - App: Should be near 90 FPS
  - GPU: Should be < 100%
  - CPU: Should be < 100%

### If Performance is Bad

| Issue | Solution |
|-------|----------|
| Low FPS (<70) | Reduce texture resolution 2048→1024 |
| High GPU | Lower UI resolution, disable shadows |
| High CPU | Reduce hand tracking sample rate |
| Overheating | Close other apps, take break |

---

## 🎬 Recording Your App

### Record from Headset
```
Hold right grip button + tap right controller screen
A menu appears → "Sharing" → "Record"
Records 30 seconds of what you see
```

### Share Recording
```
On headset:
- While recording is active
- Tap screen
- Select "Share"

Records saved to:
/storage/emulated/0/DCIM/
```

---

## ♻️ Clean Build (If Problems Persist)

If build is acting strange:

```bash
# Delete build folders:
rm -rf /home/pouya/Develop/VR/VRHeatmapDemo/Temp
rm -rf /home/pouya/Develop/VR/VRHeatmapDemo/obj

# In Unity:
1. File → New Scene (temporary)
2. Save your MainScene
3. File → Build Settings
4. Clear Build & Run
5. File → Build Settings → Clean Build
```

---

## 📱 First Successful Build Checklist

After building successfully, you should see:

- [ ] Unity says "Build completed successfully"
- [ ] "Installing app to Quest..."
- [ ] On headset: "Allow installation?" → Confirm
- [ ] App icon appears in app drawer
- [ ] App launches and shows H&E image
- [ ] No crashes or immediate errors
- [ ] Console shows your Debug.Log messages

**Congratulations! Your app is running! 🎉**

---

## 🔄 Iteration Strategy

### For Small Changes (scripts only):
```
1. Edit script
2. Save (Ctrl+S)
3. File → Build and Run
4. Wait 2-3 min
5. Test on headset
```

### For Big Changes (new scenes, assets):
```
1. Save project
2. Make changes
3. Test in Editor Play
4. File → Build and Run
5. Full rebuild (5-10 min)
```

### For Asset-Only Updates:
```
1. Place new textures in Assets/Textures
2. Select → Apply settings
3. No rebuild needed if just swapping
4. But safer to do clean build
```

---

## 🆘 Still Stuck?

### If nothing works, try in this order:

1. **Restart everything**
   ```
   Close Unity
   Close all terminals
   Unplug Quest
   Restart PC
   ```

2. **Clean build**
   ```
   Delete Temp/ and Library/ folders
   Delete APK file
   Rebuild from scratch
   ```

3. **Update everything**
   ```
   Update Unity to latest LTS
   Update Android SDK
   Update Meta XR SDK
   ```

4. **Check logs carefully**
   ```
   adb logcat -s Unity > logfile.txt
   Read entire log for first error
   Google that exact error message
   ```

5. **Isolate problem**
   ```
   Create brand new scene
   Add only 1 script
   Test
   Add next script
   Test
   Find which script breaks things
   ```

---

## 📞 Getting Help

**Check These First**:
- [ ] Console for error messages
- [ ] Logcat output from headset
- [ ] Script references assigned in Inspector
- [ ] File paths correct (Textures/filename)
- [ ] Platform switched to Android
- [ ] XR Plugin Management configured

**Then Search**:
- Google: "[error message] Unity Quest"
- Meta Forum: https://forums.oculusvr.com
- Stack Overflow: tag `oculus` + `unity`

**Last Resort**:
- Post on Meta forums with:
  - Full error message (copy from Console)
  - Steps to reproduce
  - Your system info (Unity version, Android SDK version, Quest OS version)
  - Screenshot of Inspector settings

---

**Remember: Most issues are:**
1. Missing file path
2. Unassigned reference
3. Wrong platform
4. First build is slow (normal)

You've got this! 💪

