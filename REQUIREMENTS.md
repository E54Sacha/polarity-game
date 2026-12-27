# Magnet game (working title): Requirements

> A short 2D browser game where you can't jump: you switch your magnetic polarity to be pulled toward or pushed away from magnets, across 5 levels. Playable on itch.io and inside my portfolio, and balanced with real playtest data read by an AI analyst.

**Time budget:** 5 days × ~5 h/day = 25 h (plan: ≈ 28.5 h, tight) · **Written:** 2026-12-08

## Goal and audience

- **Problem:** my portfolio has no game made in a real game engine, and I haven't learned the game loop, vectors and forces, state machines or C# yet.
- **For whom:** recruiters and visitors who play it on the portfolio in under 5 minutes; friends who playtest it.
- **Why build it:** portfolio piece and learning goal (Project 6 of my plan). The story to tell: "I balanced it with telemetry from real players and an AI analyst".

## Must-have (v1)

| # | Feature | Estimate |
|---|---|---|
| 1 | A player switches polarity (attract / repel) to be pulled toward or pushed away from magnets, avoids hazards and reaches the goal, across 5 levels that teach the idea step by step | 8 h |
| 2 | A player starts from a title screen, picks any unlocked level, restarts instantly, and finds their progress saved next visit | 2 h |
| 3 | Every run sends anonymous data (level, time, where and how you died) to my portfolio API, and a `playtest-analyst` subagent reads it and suggests balance changes, which I apply and measure (before/after) | 5 h |
| 4 | A player can play it in a desktop browser (keyboard) and in a phone browser (touch buttons) | 2 h |
| 5 | Anyone can play it on itch.io and inside the portfolio card, and the repo has a README with a GIF | 2.5 h |
| | Setup (Unity 6 + WebGL, Unity MCP check, first browser build) | 3.5 h |
| | Look: shapes, colour palette, particles, CC0 sounds | 2 h |
| | Polish slot (fixes from real play) | 3.5 h |
| | **Total** | **≈ 28.5 h** / 25 h budget |

The polish slot is for what playing it for real brings up ("this jump feels floaty", "level 3 is confusing"). Keep those ideas for Day 4.

## Nice-to-have (v1.1+)

- A 30-second gameplay trailer: the GIF covers the README and the card first.
- More levels, sideways magnets, moving magnets: 5 good levels beat 10 rushed ones.
- A level timer leaderboard: needs accounts or anti-cheat, too much for v1.
- An AI that learns to play the game (Unity ML-Agents): a project of its own.

## Out of scope

Things I'll be tempted to add, but won't in this version:

- Unreal, 3D, multiplayer, procedural levels: out of the plan's scope for a 5-day game.
- Chronofall: my bigger 3D prototype stays separate; nothing is reused from it.
- Hand-drawn art or a custom shader look: clean shapes and colour are the style.
- Personal data in telemetry: no names, emails or IP addresses stored; only a random id per browser.

## Tech stack

| Part | Choice | Why |
|---|---|---|
| Engine | Unity 6 (LTS), 2D, C# | The plan's target; a real game engine on the CV |
| Physics | Unity 2D physics (Rigidbody2D) + my own magnet force | I write the force (vector toward the magnet, weaker with distance) and learn the maths |
| Build | Unity WebGL | Plays in a browser, on itch.io and in an iframe on the portfolio |
| AI tooling | A community Unity MCP server, after reading its source | Claude can create objects, edit scenes and read console errors |
| Telemetry | New endpoint on the portfolio's FastAPI back end (Render), with tests | Data from every player without a new server |
| Analysis | `playtest-analyst` subagent in claude-dev-toolkit | Reads the runs and suggests balance changes with numbers |
| Hosting | itch.io (game), Vercel (portfolio card) | Free; itch.io gives play counts and ratings |
| Sound | CC0 sounds from Freesound (sfx tool) | Licence-safe |

## Day-by-day plan

Each day ends on something you can demo.

### Day 1: Set up and feel the magnet
- [x] Before the day: install Unity Hub's Unity 6 LTS with the WebGL Build Support module (~10 GB), and create an itch.io account (Unity 6000.0.85f2)
- [x] Read the Unity MCP server's source; install it only if it's safe, and connect it (MCP for Unity 10.3.0, telemetry off, stdio bridge because port 8080 is taken on this PC)
- [x] Unity 2D project in this repo, with a Unity `.gitignore`
- [x] A player, one magnet and the polarity switch: pulled in one mode, pushed in the other (test level: ceiling bar, floor pad, goal)
- [x] First WebGL build (4 MB): served from the PC on the local network for the phone test; the itch.io private draft moves to Day 3, when friends need a link
- [x] Try it on the real targets: your desktop browser and your iPhone (both work, 2026-12-09)
- **Demo at the end of the day:** in the browser and on the phone, switching polarity pulls or pushes the player around one magnet ✅

### Day 2: The game
- [x] Magnet strength and range tuned, magnets of both polarities, solid ground and walls
- [x] Hazards (death and respawn), goal, player state machine (playing, dying, level complete)
- [x] Levels 1 to 5, each adding one idea, with instant restart
- [x] Colour palette so polarity is readable at a glance
- [x] Play-mode tests: each level's recorded solution finishes it, and holding right alone doesn't (10 tests)
- **Demo at the end of the day:** all 5 levels can be finished from start to end

### Day 3: Menu, phone and telemetry
- [x] Title screen, level select with unlocked levels, progress saved in the browser
- [x] Touch buttons for phones
- [x] Portfolio API: `POST` endpoint for runs (validated, rate limited, tested), and a way for me to download them
- [x] The game sends each run (random browser id, level, time, deaths with position and cause); a short privacy note in the menu
- [x] Upload the build to itch.io (public since 2026-12-27; no friends were available, so I look for players online: `docs/playtest-posts.md`)
- **Demo at the end of the day:** a friend plays on their phone, and their runs appear in the API

### Day 4: Balance and polish
- [x] `playtest-analyst` subagent written (not used on real runs yet): reads the runs, finds where people die and give up, suggests changes with numbers
- [ ] Apply one balance round and compare before/after (e.g. completion rate of the hardest level)
- [ ] Fixes and upgrades found by playing it for real, added here as you find them
- **Demo at the end of the day:** the same game, fairer and nicer to play, with a before/after number

### Day 5: Ship
- [x] Particles and CC0 sounds (polarity switch, death, goal)
- [x] Pick the final name and rename the repo to match it (Polarity, `polarity-game`)
- [x] Public itch.io page with screenshots
- [x] Portfolio card with the game playable inside it (`/add-project-to-portfolio`)
- [x] README with GIF, licence, interview questions (`docs/INTERVIEW.md`)
- [ ] Release with `/release`, `/learning-log`
- **Demo at the end of the day:** a stranger plays it on itch.io or the portfolio

## Definition of done

Every item must be testable by someone else.

- [ ] A visitor can play all 5 levels in a desktop browser on itch.io, from the title screen to the last level
- [ ] A visitor can play it in a phone browser with touch buttons (or, if cut, the page says desktop only)
- [x] The portfolio card has the game playable inside it
- [ ] Runs from real players reach the portfolio API, and the API's tests cover the new endpoint
- [ ] The `playtest-analyst` subagent is in claude-dev-toolkit, and one balance change backed by its report is recorded with a before/after number
- [x] README with a gameplay GIF, how to play and how to run it
- [ ] At least 3 people other than me have played it

## Risks

| Risk | What to do if it happens |
|---|---|
| Unity WebGL is slow or crashes on the iPhone browser | Found at the end of Day 1; cut phone support and say "desktop only" on the page |
| Unity MCP server is unsafe or won't connect | Don't install it; write C#, scenes and prefabs as files and check the console log after each build |
| The magnet feels bad (too floaty or too strong) | Spend Day 2 morning only on feel; levels go faster once the controls feel right |
| Running out of time | Cut in this order: phone support, 5th level, sounds |
| Few playtesters | Ask friends from Day 3; use my own runs plus theirs, and say how many people in the stats |
