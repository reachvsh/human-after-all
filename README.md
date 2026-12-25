# Human After All

Unity starter project for MIT Hackathon.

## Requirements

- Unity 6.3 LTS (the project is set to 6000.3.31f1) with **Android Build Support**, including OpenJDK and the SDK and NDK tools
- Meta Quest 2 in developer mode, connected by USB

## First-time setup

1. In Unity Hub, choose **Add** and select this folder. If Unity asks to enable the new Input System backend, choose **Yes**.
2. Run **Human After All > 1. Import XR Rig** and wait for Unity to finish compiling.
3. Run **Human After All > 2. Build Test Scene**. This creates `Assets/Scenes/GrabAndGaze.unity`.
4. In **File > Build Profiles**, switch to **Meta Quest** (or **Android**).
5. In **Edit > Project Settings > XR Plug-in Management**, open the Android or Meta Quest tab and enable **OpenXR**.
6. Under **OpenXR**, add **Oculus Touch Controller Profile** and enable **Meta Quest Support**, with Quest 2 as a target device.
7. Open **Project Validation** and fix any errors it lists.
8. Choose **Build and Run**.

Commit the `.meta` files, scene and settings Unity generates.

## What to test

- Look at an object on the table: it warms from blue to orange over one second, then cools when you look away.
- Hold an object with the grip button: it stays warm while you hold it.

Quest 2 has no eye tracking, so gaze follows the direction of your head.

## Scripts

- `HeadGaze.cs`: finds what the user is facing
- `GazeResponder.cs`: changes the object, and runs an event when it is fully warm
- `Editor/StarterSceneBuilder.cs`: the **Human After All** menu
