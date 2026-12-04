# Block Dodge

<img src="Assets/BlockDodge/Art/AppIcon/BlockDodgeAppIcon.png" alt="Block Dodge app icon" width="128" />

A portrait arcade game about dodging falling hazards, exploring themed worlds, and seeing how long you can survive.

[Download the Android v1.0.3 prerelease](https://github.com/Manuel00216/Block-Dodge/releases/download/v1.0.3/BlockDodge-Android-v1.0.3.apk) · [View release details](https://github.com/Manuel00216/Block-Dodge/releases/tag/v1.0.3)

## Game modes

- **Mission:** 40 levels across Jungle, Ice Land, Desert, and Volcano. Clear goals, earn stars, collect gems, and unlock the winding world map.
- **Endless Run:** Choose Easy, Normal, or Hard. Hazards gradually accelerate and themed sectors rotate as you survive.
- **Characters and power-ups:** Unlock and equip ten animal characters with gems. Pickups include a shield, slow time, and a gem magnet.

## Install on Android

1. Download the APK on your Android phone.
2. Open it from Downloads or your browser and follow Android's install prompts. If asked, allow your file app or browser to install this APK.
3. Launch **Block Dodge** from your app list.

**Updating a developer build:** Android may not accept the public APK as an update to a debug-signed test build. Uninstalling the old build can erase its locally saved progress. Progress is stored on the device and is not synced to an account.

This download is for Android. An iOS build is not currently available.

## Controls

- **Phone:** Hold the left or right side of the screen to move.
- **Unity Editor:** Use **A/D**, the **left/right arrow keys**, or hold the mouse on either side. Press **Escape** or the pause button to pause.

## Build from source

1. Install Unity Hub and **Unity 6000.3.23f1** with Android Build Support, SDK, NDK, and OpenJDK.
2. Clone this repository and open the project folder in that Unity version.
3. To build an Android test APK on Windows, close the Unity Editor and run this from PowerShell:

   ```powershell
   .\Tools\Build-Android.ps1
   ```

The APK is written to `Builds/Android/BlockDodge.apk`. The script uses the local Gradle dependency cache; required dependencies must be available before an offline build.

For iOS, you will need macOS, Xcode, and Unity's iOS Build Support. An iOS build has not yet been prepared.

## Project documentation

- [Game design](docs/GAME-DESIGN.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Level design](docs/LEVEL-DESIGN.md)
- [Roadmap](docs/ROADMAP.md)
- [Testing notes](docs/TESTING.md)
- [Development decisions](docs/DECISIONS.md)
- [Progress log](docs/PROGRESS.md)

## Project status

Block Dodge is an active Unity prototype. The Android v1.0.3 prerelease is available above; broader device compatibility, balance, and performance checks are ongoing. The game uses local saves for level progress, stars, gems, characters, settings, and personal bests.
