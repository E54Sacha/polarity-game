# Polarity

> A short 2D browser puzzle-platformer where you can't jump: you flip your magnetic polarity to be pulled toward or pushed away from magnets, across 5 levels.

![Levels 1 and 5 being solved](docs/images/demo.gif)

**[Play it on itch.io](https://sacha-cn.itch.io/polarity)** (free, in the browser)

![Unity](https://img.shields.io/badge/Unity_6-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)
![WebGL](https://img.shields.io/badge/WebGL-990000?logo=webgl&logoColor=white)
![FastAPI](https://img.shields.io/badge/FastAPI-009688?logo=fastapi&logoColor=white)

## Features

- **Play with magnets instead of jumping:** red and blue pull together, matching colours push apart. Roll left and right, flip colour to hang, bounce or get launched.
- **Learn it step by step:** 5 levels, each adding one idea ("Opposites attract", "Same colours push", "Switch in the air", "Launch", "All together"), with instant restart.
- **Play on a computer or a phone:** keyboard (arrows or A/D, Space or click to switch, R to restart) or on-screen touch buttons.
- **Pick up where you left off:** a title screen with level select; unlocked levels are saved in the browser.
- **Help balance the game:** each attempt sends anonymous data (level, time, where and how you died) to my portfolio API. It can be turned off from the menu.

## Architecture

```mermaid
flowchart LR
  Input["Keyboard / touch"] --> Player["PlayerController<br/>(Rigidbody2D)"]
  Magnets["Magnets<br/>(force by distance)"] --> Player
  Player --> Flow["LevelFlow<br/>(play, die, complete)"]
  Flow --> Progress["Progress<br/>(browser storage)"]
  Flow --> Telemetry["Telemetry<br/>(jslib, sendBeacon)"]
  Telemetry -->|POST /runs| API["Portfolio API<br/>(FastAPI on Render)"]
  API --> DB[("Postgres")]
  DB -->|GET /runs| Analyst["playtest-analyst<br/>subagent"]
```

Unity's 2D physics moves the player, and each magnet adds its own force: a vector toward or away from the magnet, strongest at its surface and fading to zero at the edge of its range. The player is a small state machine (playing, dying, complete), and `LevelFlow` tracks each level's time, deaths and result. When an attempt ends, the browser sends it to the portfolio's API, even if the page is being closed. The `playtest-analyst` subagent from [claude-dev-toolkit](https://github.com/E54Sacha/claude-dev-toolkit) reads those runs and suggests balance changes with numbers.

## Run it locally

**Requirements:** Unity 6000.0.85f2 (Unity 6 LTS) with the **WebGL Build Support** module.

```bash
git clone https://github.com/E54Sacha/polarity-game.git
```

1. Open the folder in Unity Hub (*Add → Add project from disk*) and open it.
2. Menu **Magnet → 2. Build Levels** builds the menu and the 5 level scenes from code, then sets the build order.
3. Press Play in the `Menu` scene, or **Magnet → 3. Build WebGL** to make a browser build.

**Tests:** *Window → General → Test Runner → PlayMode → Run All*. Each level's recorded solution must finish it, and holding right alone must not.

**Playtest data:** `python tools/download_runs.py` downloads every run into `playtest/runs.json` (needs `RUNS_TOKEN`).

## Project structure

```
Assets/
  Scripts/         game code: player, magnets, level flow, menu, touch controls, telemetry
  Editor/          builds the levels and the menu from code, and the WebGL build menu
  Plugins/WebGL/   Telemetry.jslib: sends runs from the browser, also when the page closes
  Tests/PlayMode/  replays each level's solution
  Art/, Audio/     sprites, glow materials, CC0 sounds (see Audio/CREDITS.md)
tools/             download_runs.py: fetch playtest runs from the API
REQUIREMENTS.md    scope, day-by-day plan and definition of done
```

## What I learned

<!-- TODO: check these are true for you, or replace them with /learning-log -->
- **Forces as vectors:** each magnet's pull is a direction times a strength that fades with distance, added to gravity every physics step.
- **State machines:** a player is always in exactly one state (playing, dying, level complete), which kept restarts and deaths bug-free.
- **Tests for a game:** recording a solution and replaying it in a play-mode test catches a level broken by a tuning change.

## What I'd do differently

- Levels are built from code, which is great for tests and diffs but slow to tweak by eye; a small level editor would make balancing faster.
- Telemetry is one record per attempt; recording the player's path would show *how* people fail, not just where.

## License

The code and art are under the MIT license, see [LICENSE](LICENSE). The sounds are CC0 ([credits](Assets/Audio/CREDITS.md)) and the Exo 2 font is under the [SIL Open Font License](Assets/Art/Fonts/OFL.txt).
