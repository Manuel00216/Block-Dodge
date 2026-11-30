# Architecture

## Technology

Unity 6000.3.23f1, C#, Universal Render Pipeline 2D, Unity Input System, legacy Unity 2D Physics, uGUI/TextMesh Pro and local `PlayerPrefs` persistence. Android is the current test target. iOS packaging and device validation require macOS and Xcode.

## Current runtime structure

- `Assets/Scenes/Prototype.unity` is the build scene. `PrototypeGame` is the central runtime controller, split across partial C# files for menu, mission map, mission art, endless mode and themed environment behavior.
- Level definitions, world names and objectives are data in `PrototypeGame`. Mission and Endless share a generated play arena and player controller, with mode-specific pace, scoring, UI and results.
- Touch, mouse and keyboard input are handled through the Unity Input System. The player uses a dynamic `Rigidbody2D`; falling obstacles use kinematic `Rigidbody2D` bodies and trigger colliders. `FallingBlock` updates motion and reports passage or impact to the game controller.
- The route checker predicts existing blocks, scheduled warnings, moving hazards and collectible timing across reachable horizontal player positions. It is intentionally conservative, but approximate; it needs further long-run and device validation.
- Menus, maps, HUD, previews, pause/results panels and collectible sprites are assembled at runtime using uGUI and generated or imported sprites. Background and theme animation is updated by the game scripts.
- Audio sources handle music and gameplay/UI effects. Music, effects, vibration, hints, steady warnings and keep-screen-awake options are local settings.

## Local persistence

`PlayerPrefs` stores level best stars, Endless personal bests by difficulty, cosmetic currency, character ownership/equipped character, settings and one-time hints. The current save is device-local; there is no account, server or cloud synchronization. Save keys are maintained directly in gameplay code and do not yet use a versioned save-data service, so future schema changes must preserve existing keys and test in-place updates.

## Build and verification

`Assets/BlockDodge/Editor/AndroidBuild.cs` builds the Android APK using the `BLOCK_DODGE_ANDROID_OUTPUT` environment variable. `Tools/Build-Android.ps1` supports the project's offline Gradle workflow. The November 30, 2026 test build is `Builds/Android/BlockDodge-GameplayFix-2026-11-30.apk`.

Unity Editor Play Mode and Android APK builds are available. The project currently has no automated gameplay test suite. Targeted Play Mode verification and user-reported device checks are recorded in [Testing](TESTING.md) and [Progress](PROGRESS.md). The latest APK still needs installation and playtesting on the realme phone. Release signing, iOS builds and broader device performance checks are outstanding.

## Future maintenance

As the game grows, consider separating the central controller into focused input, spawn/director, progression/save, objective and presentation components. Do this incrementally with save-key and gameplay regression coverage; the existing prototype currently keeps most coordination in `PrototypeGame` partial classes.
