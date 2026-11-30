# Block Dodge

A portrait mobile arcade game where players dodge falling obstacles across four themed worlds or test their survival in Endless Run. Android is the current test platform; iOS builds require macOS and Xcode.

## Status

The Unity prototype includes 40 Mission levels across Jungle, Ice Land, Desert and Volcano; Easy, Normal and Hard Endless Run; ten animal characters; and locally saved progression, gems, settings and personal bests. The latest Android test APK was built locally and passed targeted Unity checks and Android packaging, but still needs installation and playtesting on a phone. See [progress](docs/PROGRESS.md), [testing](docs/TESTING.md) and [roadmap](docs/ROADMAP.md).

## Getting started

1. Install Unity Hub and Unity 6000.3.23f1 with Android Build Support, SDK, NDK, and OpenJDK.
2. Clone this repository, including Git LFS assets if any are added.
3. Add the project folder to Unity Hub and open it with the specified Editor version.
4. For iOS builds, use a Mac with Xcode and the appropriate Unity iOS build support.

`Assets/` contains game assets, `Packages/` contains package configuration, `ProjectSettings/` contains shared Unity settings, and `docs/` contains the design and implementation plan.

[Game design](docs/GAME-DESIGN.md) · [Architecture](docs/ARCHITECTURE.md) · [Roadmap](docs/ROADMAP.md) · [Level design](docs/LEVEL-DESIGN.md) · [Testing](docs/TESTING.md) · [Decisions](docs/DECISIONS.md)

## Playing the prototype

Open `Assets/Scenes/Prototype.unity` in Unity and press Play. Select Play in the game, then hold the left or right side of the screen. In the Editor, use A/D, the arrow keys, or hold the mouse on either side. Escape or the pause button opens the pause screen.

## Android test build on Windows

With Unity CLI and the Unity Android tools installed, run `./Tools/Build-Android.ps1` in PowerShell. The script uses an isolated offline Gradle home and the existing local Gradle dependency cache. The first online dependency download must have been completed previously. The debug-signed APK is written to `Builds/Android/BlockDodge.apk`. Unity must be closed before a batch build.
