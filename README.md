# AR Solar System 🪐

An augmented reality mobile application built with Unity and Vuforia Engine that brings the solar system to life. Point your camera at planet markers to see interactive 3D models appear in the real world.

## Features

- **3 simultaneous AR markers** — Earth, Mars, and Jupiter are all detected and tracked at the same time
- **Interactive planets** — tap any planet to reveal facts and information about it
- **Animated 3D models** — each planet rotates continuously on its axis
- **Orbiting moon** — Mars has a small moon (Phobos) orbiting around it
- **Jupiter ring system** — a procedurally generated ring surrounds Jupiter
- **Jupiter pulse effect** — Jupiter gently pulses in scale to reflect its massive size
- **Live detection status** — on-screen indicator shows how many markers are currently detected

## Built With

- [Unity 6](https://unity.com) — game engine
- [Vuforia Engine 11.4.4](https://developer.vuforia.com) — AR image tracking SDK
- [TextMeshPro](https://docs.unity3d.com/Manual/com.unity.textmeshpro.html) — UI text rendering
- C# — scripting language

## Requirements

- Android 10.0 (API 29) or higher
- Device with a rear camera
- The 3 printed planet marker images (included in `Assets/Markers/`)

## Getting Started

### Prerequisites

- Unity 6000.x with Android Build Support module installed
- Vuforia Engine package (already included in `Packages/`)
- Android SDK & NDK Tools
- A Vuforia developer account and license key

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/AR-Solar-System.git
   ```

2. Open the project in Unity Hub

3. Add your Vuforia license key:
   - Click `ARCamera` in the Hierarchy
   - Click `Open Vuforia Engine Configuration`
   - Paste your license key into the `App License Key` field

4. Build for Android:
   - `File → Build Profiles → Android → Build`
   - Install the APK on your device:
     ```bash
     adb install ARSolarSystem.apk
     ```

### Marker Images

Print or display the 3 marker images found in `Assets/Markers/`:
- `Earth.jpg` — Marker 1
- `Mars.jpg` — Marker 2  
- `Jupiter.jpg` — Marker 3

For best tracking results:
- Ensure markers are well lit with no glare
- Hold the camera 15–30cm away from the marker
- Keep the camera parallel to the marker surface

## Project Structure

```
Assets/
├── Markers/          # AR target images for Earth, Mars and Jupiter
├── Materials/        # Planet materials and colors
├── Scripts/
│   ├── PlanetRotator.cs       # Continuous planet rotation + pulse effect
│   ├── PlanetInteraction.cs   # Tap detection and info panel toggle
│   ├── MoonOrbit.cs           # Phobos orbiting Mars
│   ├── PlanetRing.cs          # Procedural ring mesh for Jupiter
│   └── ARMarkerTracker.cs     # Simultaneous marker detection counter
└── Scenes/
    └── SampleScene.unity      # Main AR scene
```

## How It Works

Each planet is set up as a child of a Vuforia `ImageTarget` object. When Vuforia detects the corresponding marker image through the camera, it activates the ImageTarget and the planet model appears anchored to the physical marker in real space.

Up to 3 markers can be tracked simultaneously by setting `Max Simultaneous Tracked Images` to 3 in the Vuforia Engine Configuration.

Tapping a planet converts the touch position to a world-space check against each planet's screen position, toggling a World Space Canvas info panel that displays facts about that planet.

## Scripts Overview

| Script | Attached To | Purpose |
|---|---|---|
| `PlanetRotator.cs` | Each planet sphere | Rotates planet, optional scale pulse |
| `PlanetInteraction.cs` | Each planet sphere | Tap to show/hide info panel |
| `MoonOrbit.cs` | Phobos (child of Mars) | Circular orbit around parent |
| `PlanetRing.cs` | Ring (child of Jupiter) | Generates ring mesh procedurally |
| `ARMarkerTracker.cs` | StatusManager | Counts and displays detected markers |

## License

This project was developed as a university assignment. Feel free to use it as a reference for learning AR development with Unity and Vuforia.
