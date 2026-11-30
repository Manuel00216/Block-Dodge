# Testing

Record date, device, OS, build, result and relevant issue for each test. User-reported checks are labeled separately from checks run in Unity or against a built APK.

## Verified

- **Unity Editor — 2026-11-30 gameplay-fix build:** Targeted Play Mode checks passed for camera-relative off-screen spawning on a tall layout, hazards during an active warning, a warned block spawning while a same-lane test gem exists, pickup-lane selection with passed obstacles nearby, and tumbleweed path alignment with the actual fall speed. Unity reported zero console errors and warnings before the Android build.
- **Android build — 2026-11-30:** `Builds/Android/BlockDodge-GameplayFix-2026-11-30.apk` built successfully with Unity 6000.3.23f1. Android package and signature verification passed. This APK has not yet been installed on a phone.
- **User-reported realme RMX3263, Android 11 — 2026-11-27:** Left/right touch, pause/resume, game over/restart with the counter reset, and pausing after returning from the Home screen worked.
- **User-reported Unity desktop checks:** Jungle levels 1–10 passed; the user earned three stars using the approved gems/checkpoints criteria; the continuous four-world map, UI and Endless Run updates passed their stated checks.

## Still to check

- [ ] Install the 2026-11-30 APK on the realme RMX3263 and confirm saved stars, gems, unlocked levels and characters survive an in-place update.
- [ ] Play all four Mission themes on a phone and review hazard visibility, route fairness, music, map scrolling, safe areas and long-session performance.
- [ ] Play Easy, Normal and Hard Endless runs on a phone, including sector transitions, all power-ups, revive prices and saved personal bests.
- [ ] Check touch input, UI layout, frame pacing, memory, heat and battery use across representative Android sizes and iOS devices.
- [ ] Verify iOS builds on macOS with Xcode.

No automated gameplay test suite is currently present. The Play Mode checks above were targeted runtime checks, not a substitute for longer hands-on device playtesting.
