# Game design

Block Dodge is a portrait 2D arcade game for Android and iOS. The player moves an animal character left and right by holding either side of the screen, avoiding falling and themed hazards. Colliding with a hazard ends a Mission attempt or a life in Endless Run.

## Mission journey

Mission contains 40 sequential levels, shown on one vertically scrollable map. The four regions connect into a continuous route:

| Levels | Region | Theme and signature hazards |
| --- | --- | --- |
| 1–10 | Jungle | Forest trails, falling crates and natural scenery |
| 11–20 | Ice Land | Snowy routes and sliding ice blocks |
| 21–30 | Desert | Dunes, ruins and diagonal rolling tumbleweeds |
| 31–40 | Volcano | Ash and lava scenery with timed floor vents |

Players unlock the next level by earning at least one star on the previous level. Locked regions remain visible through fog so players can preview the journey. The map opens near the next unfinished level and preserves its scroll position when a level preview closes.

Levels 1–20 use three criteria: meet the dodge goal for one star, collect five gems for another, and reach three ground checkpoints for the third. Gems fall as objects, and checkpoints sit on the ground. Their counters appear on the preview and results screens, not during play.

Levels 21–40 award stars by dodge score. Meeting the level goal awards one star and unlocks progression. Reaching 115% of the goal awards two stars and offers a finish-or-continue choice; reaching 130% awards three stars. Values round up. The saved result keeps the best star total for that level.

## Endless Run

Endless Run is a separate main-menu mode with Easy, Normal and Hard starts, their own Neon Void environments and separate saved personal bests. Each difficulty starts at a different pace. Hazards gradually speed up as the run continues, and the environment shifts to a new sector every 30 dodges.

Falling power-ups provide a Shield, Slow Time (10 seconds), Gem Magnet (15 seconds), or EMP Pulse that clears the nearest falling block without adding a dodge point. A player can spend gems to revive after a hit. Revive prices rise by five gems each time in the same run, then reset on a new run.

## Characters, rewards and settings

The player chooses from ten animal characters. Pig is free; the other characters unlock with earned gems, with prices ranging from 10 to 140 gems. The selected character appears in both Mission and Endless.

Progress is local to the device: best stars, level unlocks, cosmetic gems, character ownership and selection, options, and per-difficulty Endless bests. There is no online account or cloud save in the current prototype.

Settings include sound effects, music, vibration, control hints, steady hazard warnings, and keeping the screen awake. Jungle, Ice Land, Desert and Volcano each have their own gameplay soundtrack and animated environment.

## Fairness and presentation

Hazards show a readable warning before entering the play area. Falling objects and safe-route checks account for existing hazards; the solver searches reachable horizontal positions over time but is still an approximation, not a guarantee for every input or device. Continue checking hazard timing and route fairness during longer device playtests.

Keep controls simple, counters readable, and hazards high contrast. Use small, responsive animation and theme-specific movement to make each region feel distinct without obscuring the character or collision lanes.
