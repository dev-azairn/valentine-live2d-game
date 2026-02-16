Live2D Valentines Day Game
=================================

Short Unity project showcasing a small Live2D-powered interactive scene and gameplay demo.

Key Features
------------
- Live2D characters and animations integrated into a Unity scene
- Universal Render Pipeline (URP) setup for consistent visuals
- Input System support and TextMesh Pro for UI
- Modular project structure suited for rapid iteration and asset swaps

Requirements
------------
- Unity (2020.3 LTS or newer recommended)
- Live2D Cubism SDK for Unity (matching the `Live2D.Cubism` packages in the project)
- Universal Render Pipeline package
- TextMesh Pro package
- Unity Input System package

Quick Start
-----------
1. Open the project in Unity Hub by selecting the [live2d-valentines-day-game.sln](live2d-valentines-day-game.sln) or the project folder.
2. Let Unity import packages and compile assemblies.
3. Open a scene from the `Assets/Scenes/` folder and press Play to run the demo.

Build notes:
- Configure `Project Settings -> Graphics` to use URP if not already set.
- Ensure the Live2D Cubism SDK version installed in the Editor matches the versions referenced by the project packages.

Project structure
-----------------
- `Assets/` — Unity project assets (Scenes, Scripts, Prefabs, Sprites, Live2D models)
- `Packages/` — Unity package manifest and locked package versions
- `ProjectSettings/` — Unity project settings (Graphics, Input, etc.)

Development notes
-----------------
- Keep a single Cubism/Live2D SDK version across the team to avoid compatibility issues.
- Reuse the `InputSystem_Actions.inputactions` asset when adding new controls.
- Use the `Prefabs/` folder for character and UI prefabs to simplify scene setup.

Contributing
------------
- Open an issue or submit a pull request with a short description of your change.
- For changes affecting art/animation, include before/after screenshots or a short GIF.

License & Attribution
---------------------
This repository contains assets and code for demo purposes. Check individual asset licenses before reuse. Acknowledge Live2D and any third-party packages used.

---
If you want, I can:
- run a quick check for the project's Unity version and package list, or
- add setup scripts and a contributing guideline.
