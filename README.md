# DENTAVERSE - VR Dental Training Simulator 🦷

A Virtual Reality dental training simulator built with **Unity 6** and **Meta Quest** hand tracking. Students learn dental procedures step-by-step in an immersive VR clinic environment.

## 🎮 Features

- **Immersive VR Clinic**: Fully textured room with walls, floor, ceiling, and medical lighting
- **Realistic Patient Model**: 3D patient with detailed mouth/teeth model
- **4 Dental Tools**: Mirror, Scaler, Drill, and Filling Tool — each with VR grab interactions
- **Step-by-Step Procedure Flow**:
  1. Doctor enters the clinic
  2. Greets the patient (mouth opens)
  3. Examines teeth with Mirror
  4. Removes plaque with Scaler
  5. Drills cavity
  6. Applies filling
- **Scoring System**: Points for correct actions, deductions for mistakes
- **Audio Feedback**: Drill sounds, mistake alerts, success fanfare, patient reactions
- **Haptic Feedback**: Controller vibrations for tool interactions
- **Premium UI**: Typewriter text animations, floating holographic instructions, step counter

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| Engine | Unity 6 (6000.3.14f1) |
| Render Pipeline | Universal Render Pipeline (URP) |
| VR SDK | OpenXR + XR Interaction Toolkit |
| Target Device | Meta Quest (Hand Tracking) |
| Language | C# |

## 📁 Project Structure

```
Assets/
├── Audio/              # Sound effects (drill, siren, success, pain)
├── Editor/             # Custom editor tools (SceneBuilder, FixPhysics)
├── Materials/          # URP materials for clinic, chair, tools
├── Models/
│   ├── Dental Tools/   # Mirror, Scaler, Drill, FillingTool models
│   ├── Environment/    # Dental Chair model
│   └── Patient/        # Patient body + Meshy_AI mouth model
├── PreFabs/            # Reusable prefabs
├── Scenes/             # Main scene
├── Scripts/            # All game logic (see below)
├── Settings/           # URP and XR settings
└── Textures/           # Floor tiles, wall textures
```

## 📜 Core Scripts

| Script | Purpose |
|--------|---------|
| `ProcedureManager.cs` | Controls the 7-step dental procedure flow |
| `UIManager.cs` | Typewriter text, score display, warnings, completion panel |
| `ScoreManager.cs` | Tracks points for correct/incorrect actions |
| `AudioManager.cs` | Manages drill, siren, success, and pain audio |
| `PatientController.cs` | Mouth reveal animation and pain reactions |
| `DentalTool.cs` | Tool type identification and grab state |
| `MouthZone.cs` | Trigger zones on teeth for tool detection |
| `XRToolGrabHandler.cs` | Bridges XR grab events to game logic |
| `ToolHighlighter.cs` | Glowing pulse effect on the next required tool |
| `DrillEffect.cs` | Drill rotation, audio loop, and particles |
| `GreetingTrigger.cs` | Starts procedure when player approaches patient |
| `IntroSequence.cs` | Fade-in cinematic intro |
| `FloatingUI.cs` | Gentle bobbing animation for UI panels |
| `HapticFeedback.cs` | VR controller vibration feedback |

## 🚀 Setup & Build

### Prerequisites
- Unity 6 (6000.3.14f1 LTS)
- Android Build Support module
- Meta Quest headset with Developer Mode enabled

### Build Steps
1. Open the project in Unity
2. Go to `File → Build Settings → Android → Switch Platform`
3. Go to `Edit → Project Settings → XR Plug-in Management → Android tab → Enable OpenXR`
4. Set Package Name to `com.dentaverse.vrtrainer`
5. Click `Build` and save as `.apk`
6. Install on Quest via SideQuest: `adb install DENTAVERSE.apk`

## 👥 Team

**PhantomTroupe** - ARVR3 TRIVERSE

## 📄 License

This project is for educational purposes as part of the TRIVERSE program.
