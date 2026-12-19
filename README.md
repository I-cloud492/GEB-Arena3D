# GEB-Arena3D

A Unity 6000.3.25f1 third-person arena project for Game Engine Basics. In FinalArena the player fights enemy groups and a Red Dragon using two swords. Unity 6000.3.25f1 loaded FinalArena at index 0 in an isolated copy. The editor reported no missing scripts and found 316 NavMesh triangles. The tester reported 29/29 Editor checks and 30/30 Windows x64 checks passed, including sound and Quit Game.

## Run the Windows x64 build

1. Download [GEB-Arena3D-Win64.zip](Build/GEB-Arena3D-Win64.zip) using **Download raw file**. Keep the [font and sprite notices](Build/README.md) with the distribution. If you downloaded the repository as a ZIP, extract it first and find the game archive under Build.
2. Compare the file's SHA-256 with the [checksum](Build/GEB-Arena3D-Win64.sha256) using PowerShell in the download folder.

       Get-FileHash .\GEB-Arena3D-Win64.zip -Algorithm SHA256

3. Extract the entire game archive into an empty folder. Keep GEB-Arena3D_Data, UnityPlayer.dll and the runtime files beside GEB-Arena3D.exe.
4. Run GEB-Arena3D.exe and select Start Game. To exit, select Quit Game on the title screen.

## Source and dependencies

[Gameplay code](Assets/_Project/Scripts/) contains 28 C# scripts and the matching Unity metadata. The executable runs independently of the editor. The code snapshot omits the Unity scenes, prefabs, project settings and imported assets, so opening this folder in Unity Hub cannot reproduce the build. See the [asset review](ASSET_REVIEW.md).

The complete development project uses Unity 6000.3.25f1, Input System 1.20.0, AI Navigation 2.0.14 and URP 17.3.0. Its only enabled scene is Assets/_Project/Scenes/FinalArena.unity at build index 0.

## Controls

|Action|Input|
|---|---|
|Move and orbit|WASD and mouse movement|
|Sprint and jump|Hold Left Shift and press Space to jump when grounded|
|Attack|Left mouse button|
|Straight Sword / Greatsword|1 / 2|
|Restart after defeat|R|

## Implementation

The following ten topics describe the gameplay systems shown in the recorded demonstration.

- 11. Player movement with acceleration, rotation and multiple movement modes
- 18. Combat system with attacks, hit detection, damage and cooldowns
- 19. Multiple weapons or abilities with differentiated behaviors
- 21. Follow/orbit camera with smoothing and obstruction handling
- 27. Navigation using NavMesh, patrol and pursuit
- 28. Finite-state machine or behavior tree with meaningful transitions
- 31. Animator state machine with gameplay-driven transitions
- 33. Animation events integrated with attacks, footsteps or interactions
- 38. Particle System or VFX Graph effects integrated with gameplay
- 44. Audio system with spatial sound, mixing or event-driven feedback

Use Zone01_Enemies/Enemy_Cactus_01 to demonstrate routing and state changes. The dragon uses particle collision messages to limit damage to one hit per breath. Music follows game events, with separate UI and character effects. The HUD displays health and the equipped weapon. The menus handle game start, restart and return to title.

## Credits and access

See ASSET_REVIEW.md for the dependency review. Imported models, animations and sounds are third-party material. No redistribution rights are implied.
