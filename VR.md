# VR AI Heatmap Overlay Demo (Meta Quest 3)

## Goal
Develop a **simple VR / mixed-reality demo** on **Meta Quest 3** that displays an **H&E pathology image with an AI-generated heatmap overlay** to demonstrate how AI highlights regions of interest (ROI).

This is a **visual engagement demo only** — no real-time AI inference, no precision tracking, and no tissue punching logic.

---

## Platform & Tools
- **Hardware:** Meta Quest 3
- **Engine:** Unity (LTS)
- **XR Framework:** OpenXR + Meta XR SDK
- **Programming Language:** C#
- **Input:** Hand tracking or basic controller input
- **Mode:** Mixed Reality (passthrough enabled)

---

## Core Features

### 1. Image Display Panel
- Render a flat rectangular panel (quad) floating in 3D space.
- Display a base **H&E pathology image** (PNG/JPG).
- Panel should be placed ~1 meter in front of the user at startup.
- Panel can be fixed or grab-movable (optional).

---

### 2. Heatmap Overlay
- Overlay a **transparent AI heatmap image** (PNG with alpha channel).
- Heatmap must be spatially aligned with the H&E image.
- Heatmap and H&E images have the **same resolution**.
- Use alpha blending (e.g., red/yellow transparent overlay).

---

### 3. Heatmap Toggle
- User can toggle heatmap visibility:
  - Hand gesture
  - Controller button
  - Or simple in-VR UI button
- Default state: **Heatmap ON**

---

### 4. Heatmap Opacity Control (Optional)
- Slider or button to adjust heatmap opacity (0–100%).

---

### 5. Mixed Reality Passthrough
- Enable Meta Quest 3 passthrough.
- Display the image panel floating in the real world.
- No spatial registration or calibration required.

---

## Assets
- Pre-generated **H&E image** (PNG/JPG)
- Pre-generated **AI heatmap overlay** (PNG with transparency)
- Optional: multiple image/heatmap pairs selectable via UI

---

## Scene Behavior
- On app launch:
  - Load H&E image texture
  - Load heatmap overlay texture
  - Display floating image panel in front of user
- User interactions:
  - Toggle heatmap on/off
  - Adjust heatmap opacity
  - (Optional) Move or scale the panel

---

## Non-Goals (Out of Scope)
- No real-time AI inference inside VR
- No tissue block alignment or registration
- No gyroscope accuracy testing
- No tool tracking or physical interaction
- No magnification optics
- No cloud or networking dependencies

---

## Suggested Code Structure
