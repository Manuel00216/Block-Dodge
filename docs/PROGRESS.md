# Development progress

## Current phase

The approved Mission and Endless Run prototypes are implemented and build successfully with Unity 6000.3.23f1. The current work is gameplay fairness fixes and Android device validation.

## Resume here

1. Reconnect the realme RMX3263 and install `Builds/Android/BlockDodge-GameplayFix-2026-11-30.apk` in place. Check that the eight-second startup and existing stars, gems, characters and unlocked levels are retained.
2. Review Mission controls, warnings, collectible fairness, map navigation, world music, pause/resume and results on the phone.
3. Play Endless on the phone and check sector transitions, power-ups, revive pricing and saved best scores. Then continue wider Android and iOS checks.

The latest APK was built and signature-verified on November 30, but ADB currently reports no connected devices, so this APK has not been installed. The last recorded phone install was `Builds/Android/BlockDodge-2026-11-29.apk`.

## Completed

- Created the portrait Unity Universal 2D project and public GitHub repository.
- Added a prototype scene with left/right touch movement, keyboard and mouse Editor controls, falling blocks, collisions, a dodge counter, pause, interruption pause and retry.
- Configured the prototype as the build scene and imported TextMesh Pro essentials for the interface.

## Next steps

- Verify screen layouts, safe areas and performance on more Android devices and on an iPhone.
- Playtest Desert and Volcano levels on Android, then tune hazard timing and star thresholds from feedback.
- Playtest the new main menu and Endless Run on Android, including Easy/Normal/Hard balance, sector changes, gem rewards and saved personal bests.
- Confirm Mission level unlocks and saved stars remain intact after installing the latest Mission gameplay update.
- Playtest buying and equipping animal characters with gems on Android.
- Compare the first waves on each Endless difficulty, check the pace in a long run, and try the power-ups and revive prices.
- Tune arena motion and music levels based on phone playtesting.
- Verify saved progress after an app restart and preserve the existing phone progress.

## Known gaps

- The game is still a prototype and needs broader device validation. Its continuous four-world map, illustrated Mission arenas, animated environments, soundtrack, Endless sectors and animal characters are implemented. Check visual readability, memory and frame pacing on physical devices before release.
- The user reports Jungle levels 1–10 passed their check. Detailed level-by-level balance notes were not provided, so keep tuning open while adding more playtest feedback.
- Ice Land levels 11–20 are implemented. Desktop checks confirmed the map locks Ice Land until Jungle is complete, Level 11 shows Snowfield and its 48-dodge goal, and a sliding obstacle moved during Play Mode. Broader obstacle fairness and mobile playtests remain.
- The continuous map previews all four worlds and their locked level nodes. Desert levels 21–30 use warned diagonal tumbleweeds, while Volcano levels 31–40 use warned floor-vent eruptions. New-world stars use dodge thresholds and finish/continue choices; Jungle and Ice star rules remain unchanged. Desktop checks passed; Android device balance checks remain.
- The route search is conservative and approximate. Initial tests passed, but longer playtests and broader device validation are needed.
- Android offline builds succeed using the existing Gradle cache. Unity can log a licensing handshake diagnostic while still reporting a successful build. iOS builds need macOS and Xcode and remain untested.
- No automated gameplay test suite is present yet. Targeted Unity Play Mode checks and user-reported device checks are recorded below; broad balance and performance playtesting remains open.
- During initial project setup, one console error and four warnings appeared; their details were not captured. Later sessions reported none.

## Last verified

2026-11-27 — In Unity 6000.3.23f1, the prototype entered Play Mode. Checked keyboard movement and arena boundary, obstacle scoring, collision/game over, restart, pause/resume and simulated app pause. The Editor console reported zero errors.

2026-11-27 — On a realme RMX3263 running Android 11, the user confirmed left/right touch movement, pause/resume, game over/restart with score reset, and automatic pause after returning from the Home screen. The app launched and Android logcat showed no Unity or AndroidRuntime errors at the time checked. Other devices, safe areas and long-run performance remain untested.

2026-11-27 — Added five sequential prototype levels, required dodge targets, optional stars, paired obstacles from level 3, a safe-area HUD and larger text. Accelerated Editor checks verified the five target transitions. The Android offline Unity build succeeded. On the realme phone, the user confirmed the larger instructions and counter are readable, that level 1 shows stars and a Next Level button, and that level 2 starts at 0 / 25. Full level progression and broader device testing remain to be verified.

2026-11-27 — Added a Jungle map for levels 1–10, local best-star saves and unlocks for the first five levels. Editor checks verified saved progress after a Play Mode restart and that a lower replay score preserves the best stars. At the user’s request, one-time restoration on their phone recorded one star for levels 1–3 and unlocked level 4 because older star totals were unavailable. Close-dodge detection now measures proximity while the obstacle passes the player and displays a confirmation.

2026-11-27 — Installed the regular map build on the realme phone after the one-time progress restoration. The Android build succeeded through the offline build script. Close-dodge proximity and the in-game confirmation were verified in the Editor. Full device playtesting of star criteria and other screen sizes remains.

2026-11-27 — Replaced the edge and close-dodge bonus goals with five gems and three checkpoints. Editor checks verified collection counters, three-star and two-star awards, and preservation of a previous best score. Items remain until collected, but at that point, obstacle placement did not check paths to items. Android device testing remains pending.

2026-11-27 — Gems now fall, stay horizontally separated from active blocks, and respawn if missed. The gem and checkpoint counters are hidden during gameplay at the user’s request; the results retain both counts. Editor checks verified height-sensitive collection, respawn eligibility and separation from spawned blocks. Checkpoint placement and overall safe routes still need device playtesting.

2026-11-27 — Gems fall in lanes separated from active blocks and are collected at player height; missed gems can return. Gem and checkpoint counters are hidden during play. New collectibles have delays after collection and their appearances are staggered. Editor checks verified lane separation, height-sensitive collection, hidden counters and post-collection delays. On the realme phone, the user confirmed the gem and ring timing felt good; broader phone testing remains.

2026-11-27 — Added a conservative time-and-position route search for new block patterns and reachable gem/checkpoint placements, plus a gentle checkpoint pulse. Editor checks rejected a full-width barrier and accepted open routes. The search is an approximation; longer playtests, difficulty tuning, performance checks and more devices are still needed.

2026-11-27 — Installed route-search and pulsing-checkpoint update on the realme phone. The user reported the update felt smooth and gave them time to dodge. The user also confirmed earning three stars by completing a level with five gems and three checkpoints. Broader device and longer-session testing remain.

2026-11-28 — Added a pulsing orange lane warning before falling blocks appear. It previews single and paired block patterns for 0.65 seconds.

2026-11-28 — Opened the project in Unity 6000.3.23f1 and ran Jungle Level 1 in Play Mode. The orange lane warning appeared before its block, console logs confirmed the warning and spawn, and Unity reported zero console errors. Stopped Play Mode and removed the temporary verification logs. The Android phone check remains pending.

2026-11-28 — Added Jungle levels 6–10 with a gradual increase in dodge targets and block speed, plus named stages from Vine Bridge to Jungle Crown. Updated the saved scene level list and added a Jungle completion screen for Level 10. These new levels have not yet had full gameplay balance playtests.

2026-11-28 — In Unity Play Mode, confirmed the map lists all 10 stages, Level 6's ready screen shows Vine Bridge and 0 / 38, and Level 10's shows Jungle Crown and 0 / 50. The map correctly keeps later levels locked until earlier levels are completed. Unity reported zero console errors. Full obstacle gameplay and phone checks remain.

2026-11-28 — Built a new Android APK with the ten-level Jungle scene. The offline build succeeded, with a Unity licensing handshake warning in the log.

2026-11-28 — Installed the updated APK on the realme RMX3263 with `adb install -r` and launched it. The user later reported that phone testing was done. Detailed level-balance feedback was not provided.

2026-11-28 — The user reported the Jungle 1–10 check passed. Added Ice Land levels 11–20 with named stages, increasing dodge targets and speeds, periodic sliding blocks, blue slide stripes and advance warning cues. Added a separate Ice Land map tab that unlocks after Jungle Level 10, plus Ice color themes. Saved all 20 definitions in the scene. In Unity Play Mode, checked the locked map state, Level 11's Snowfield/48-dodge instructions and the slider's horizontal movement; the Editor reported zero console errors. The Ice Land APK built successfully; phone playtesting remains.

2026-11-28 — Built `Builds/Android/BlockDodge.apk` (offline Android build succeeded). Unity logged a licensing-client validation warning, but produced the APK. Project settings touched by the build were restored; the Ice Land source, scene and documentation changes remain.

2026-11-28 — Paired ADB over Wi-Fi with the realme RMX3263, installed the APK with `adb install -r` (saved app data preserved), and launched the Unity activity. The app process remained active and Android logs showed Unity startup without an AndroidRuntime crash. The user reports the Ice Land phone check passed; detailed timing and level-by-level feedback were not provided.

2026-11-28 — Implemented Phase 8: Desert levels 21–30 and Volcano levels 31–40, themed map previews, tumbleweed and vent hazards with advance warnings, safe-route checks, and performance-based star tiers with finish/continue choices. Verified all 40 definitions, locked-world previews, level goals and star thresholds in Unity Play Mode. Hazard collision and a safe vent pass were checked; the user’s existing progress data was not modified.

2026-11-28 — Built `Builds/Android/BlockDodge.apk` for Phase 8. The offline build script succeeded and reported the known Unity LicensingClient validation message. Android device playtesting remains pending.

2026-11-28 — Implemented Phase 9: added a main menu with Mission, Endless Run, Inventory and Settings; kept Mission level progression separate; added Easy/Normal/Hard Endless presets with difficulty-specific personal bests and a Neon Void theme cycling six named sectors every 30 dodges. Each sector has a distinct palette and gem tint, with sector-weighted hazard mixes: Skyrail favors sliding hazards, Flux Factory favors vents, Prism Harbor uses more paired patterns, Reactor Core favors tumbleweeds, and Stardust Tunnel mixes hazard families more frequently. Added persistent cosmetic gems and equip/buy character tints, vibration and keep-screen-awake settings. Unity Play Mode confirmed menu navigation, the difficulty picker, Hard ready screen, Endless HUD, Mission map access, Inventory and Settings; Unity reported zero console errors. Built `Builds/Android/BlockDodge.apk` offline. Phone balance checks remain; the build log included the existing LicensingClient validation warning.

2026-11-28 — Replaced color tints with ten original animal sprites in the character inventory. Pig is free. Panda, Cat, Dog, Tiger, Fox, Rabbit, Bear, Raccoon and Frog cost 10, 20, 30, 45, 60, 75, 90, 110 and 140 gems respectively. Each character has a preview and works as the player in both Mission and Endless Run. Existing ownership and equipped slots carry over to the corresponding animals.

2026-11-28 — Gave Endless Easy, Normal and Hard distinct opening speeds, warning times and wave patterns. Obstacles accelerate and spawn closer together as active play time increases. Added falling shield, clock and gem magnet pickups. The shield blocks one hit, the clock slows hazards for five seconds and the magnet attracts gems for eight seconds. Revives spend the same wallet as the character shop and start at 50 gems, then increase by 20 per revive in the same run. Continuing preserves the dodge count, difficulty, sector and pace.

2026-11-28 — Added Exit below Settings on the main menu. Exit saves preferences and closes the Android app or stops Unity Play Mode.

2026-11-28 — Unity Play Mode checked all ten character cards, a 10-gem Panda purchase, free re-equipping, and the equipped sprite in Mission and Endless. Verified distinct starting speeds, an opening paired wave on Hard, faster waves later in a run, and all three pickup effects. Checked that the first two revives charged 50 and 70 gems, the 90-gem offer was disabled with insufficient gems, and a fresh run returned to the 50-gem price. Confirmed Exit is wired in the main menu. The combined Android APK built successfully. Phone installation and gameplay checks are pending.

2026-11-28 — Changed Endless revive prices to 5, 10, 15, 20 and 25 gems, with a 5-gem increase for each revive and a reset to 5 when a new run starts. Expanded Settings to include sound effects for pickups, impacts, clears and revives, left and right control hints, and steady hazard warnings. Vibration and keep-screen-awake controls are available in the same menu.

2026-11-28 — Unity Play Mode confirmed that all five switches save, sound effects can mute and resume, control hints appear during Mission and Endless gameplay, and steady warnings apply. Paid for the first five revives using a temporary balance, checked that the 30-gem offer was blocked when unaffordable, and confirmed the price reset on a new run. Restored the desktop playtest preferences afterward. Built the refreshed Android APK.

2026-11-28 — Added Jungle at Dusk as the first build scene. Pig bobs and blinks while fireflies and mist drift. The gold bar follows the menu scene load over a five-second display window, then the poster fades into the menu. In the 720 × 1280 Unity preview, the menu scene activated at 5.007 seconds with a full bar, and the overlay cleared after the fade. Built the startup update for Android. Phone verification is pending.

2026-11-28 — Carried Jungle at Dusk into the main menu with a gold Mission card, teal Endless Run card, side-by-side Inventory and Settings buttons, and Exit at the bottom. The illustrated title and Pig sit above the controls beside the saved star and gem totals. Added a brief entrance fade and button press feedback. Unity verified five distinct tap areas inside the safe area at 480 × 800, 720 × 1280, and 720 × 1600. Pointer events opened Mission, Endless, Inventory, and Settings and returned to the new menu.

2026-11-28 — Added Pig's idle bob and blink, drifting fireflies, a staggered button entrance, an opening chime, and button tap sounds to the themed main menu. The audio follows the saved Sound Effects setting. Unity confirmed the separate blink frame, moving artwork, staggered buttons, and both enabled and muted menu audio.

2026-11-28 — Added a gentle idle float to all five menu buttons. The artwork moves inside fixed touch areas. Unity checked all five buttons at different points in the motion cycle and confirmed that their tap areas stayed in place, the artwork stayed inside those areas, and the existing navigation and audio still worked.

2026-11-28 — Changed the main menu buttons to lift and brighten on mouse hover, then settle when the cursor leaves. Touch uses a press animation. Unity checked all five buttons for the hover transition, return to rest, and fixed touch areas.

2026-11-29 — Restyled Inventory and Settings to use the Jungle at Dusk backdrop, dark rounded panels, cream labels and gold accents. The character collection keeps its existing prices, wallet, ownership and equip saves; locked animals have dimmed portraits with padlock badges, and only the equipped portrait idles. Added a clipped, scrollable character grid for shorter screens. Settings use individual large tap rows with animated switch tracks, retain their existing saved options, and keep the existing sound-effects behavior. Shared desktop hover lift, touch press feedback and menu tap sound now apply across both screens. In Unity at 720 × 1280, checked the screen layouts, all six locked badges, equipped portrait movement, hover/press/reset scales, Settings switch movement and saving, and Back to Menu navigation. Restored the original Settings preference after the click check; no character purchase was made. Android build and phone checks remain pending.

2026-11-29 — Restyled the Endless Run picker and ready screen in a restrained Neon Void theme. The picker has only Easy, Normal and Hard cards plus a short pace tip; its cards no longer show best scores. The ready screen changes its opening description and saved personal best for each selected difficulty, keeps the power-up hint, and uses prominent Play, Change Difficulty and Main Menu buttons. Per-difficulty bests remain on the Endless gameplay HUD. Reused the same tap sound, mouse hover lift, touch press and star twinkle. Unity Play Mode checked all three difficulty-to-ready transitions and their copy/best values, the shared button animations, Play/Change Difficulty/Main Menu navigation, and the picker at 720 × 1280. Restored the selected difficulty preference after the transition checks. No Android build or phone install has been performed for this update.

2026-11-29 — Reviewed the supplied Mission map video and replaced the four static level grids with one vertical trail from Jungle level 1 through Volcano level 40. The video informed the winding route, themed scenery between regions, and fixed navigation. Added original landscape artwork with open space for the trail, plus moving foliage and fireflies, snow and frost, drifting sand and heat shimmer, and lava flow, smoke, and embers. The map opens near the next unfinished level, shows saved stars, and keeps locked regions available to preview. World shortcuts scroll to their sections, and dismissing a locked level restores the previous map position. Unity Play Mode at 720 × 1280 confirmed all 40 nodes, all four landscapes, scrolling in both directions, a world shortcut, the locked-level return, and the unlocked level preview. Saved stars stayed at 12 during the check. Phone performance remains to be measured.

2026-11-29 — Approved UI checkpoint. The startup plays for five seconds. The Endless Run picker and ready screen share a gently moving bat-hero Pig backdrop, and ready screens show difficulty, best score, and one control hint. The Mission map has three illustrated biome crossings, animated fog over locked worlds, and padlocks on locked nodes. Adjacent level centers have about 30% more vertical spacing. The new locked-level dialog shows the world or level requirement, dismisses at the same scroll position, and offers a shortcut to the next playable level. Unity confirmed the map retains 40 nodes and checked the dialog actions. The user reported the desktop version passed.

2026-11-29 — Built `Builds/Android/BlockDodge-2026-11-29.apk` from Git checkpoint `33d2ac0` and installed it on the realme RMX3263 with `adb install -r`. Android reported a successful launch and retained the original installation date and app data directory. Device playtesting is next.

2026-11-29 — Approved the Mission gameplay polish checkpoint. Added four illustrated arenas with world-specific hazards, moving scenery, and original music loops. Volcano has a distant animated eruption separate from the floor vent. Updated the level preview to separate the clear goal from bonus stars, simplified the Mission HUD, and restyled pause, retry, bonus choices, and results. Added an independent Music toggle. Unity Play Mode verified all four arenas and track selection, pause and resume, restart confirmation, the Level 21 bonus targets of 84 and 95, and the world unlock display. The startup minimum is eight seconds, with a measured Unity handoff at 8.04 seconds. The next step is an Android build and phone playtest.

2026-11-30 — Fixed audited gameplay fairness issues. Tumbleweed guides now use the obstacle’s actual fall speed and camera-relative spawn point; route checks include hazards already in their warning phase and account for their warning delay; reachable collectible lanes are no longer discarded solely because passed blocks remain nearby; and warned obstacles are no longer silently canceled by a collectible. Blocks, gems and power-ups spawn above the visible camera on tall layouts. Targeted Unity Play Mode checks passed. Built and signature-verified `Builds/Android/BlockDodge-GameplayFix-2026-11-30.apk` (Android package `com.DefaultCompany.urp_2d`, target SDK 36). ADB had no connected device, so phone installation and playtesting remain pending.
