# Interview practice: Polarity

10 questions an interviewer could ask about this project, from easier to harder (intern / junior level). Answer out loud first, then open the answer to check. Written 2026-12-27.

**How to use it:** read the question, answer in 30 to 60 seconds as if someone were listening, then click "Answer". If you missed it, reread the file named in the answer.

---

## 1. The magnet force (how it works)

How does a magnet pull or push the ball? What makes the force stronger or weaker?

<details><summary>Answer</summary>

Each magnet computes a **vector**. It finds the nearest point of its own shape to the ball, so a long bar pulls along its whole length and not only towards its centre. The direction is from the ball to that point, divided by the distance so its length is 1. The size is `strength * (1 - distance / range)`: full strength at the surface, fading in a straight line to zero at the edge of the range. Opposite colours use that direction (pull); matching colours use the opposite one (push). The player adds up the forces of every magnet, and Unity's physics adds gravity.

Files: `Assets/Scripts/Magnet.cs` (`ForceOn`), `Assets/Scripts/PlayerController.cs` (`FixedUpdate`).
</details>

## 2. Three states (how it works)

What is a state machine, and how does the player use one?

<details><summary>Answer</summary>

It's a design where an object is always in exactly one state, and the state decides what it does. The ball has three: **Playing** (keys and magnets move it), **Dying** (it shrinks for 0.35 s, then respawns) and **Complete** (it's drawn into the goal). All changes go through `EnterState`, which resets the timer and turns physics off outside Playing. `Die` and `ReachGoal` do nothing unless the state is Playing, so the ball can't die twice or die after winning.

Files: `Assets/Scripts/PlayerController.cs` (`PlayerState`, `Update`, `EnterState`).
</details>

## 3. Update and FixedUpdate (how it works)

Why are the keys read in `Update` but the forces added in `FixedUpdate`?

<details><summary>Answer</summary>

`Update` runs once per drawn frame, so its rate depends on the computer. `FixedUpdate` runs at a steady 50 times per second of game time. A key press lasts one frame, so reading it in `FixedUpdate` could miss it. Forces have to be added at a steady rate, or the ball would behave differently at 30 and 144 frames per second. The steady step is also what makes the replayed solutions in the tests reliable.

Files: `Assets/Scripts/PlayerController.cs`.
</details>

## 4. Not a real magnet (why this choice)

Real magnetic force doesn't fade in a straight line. Why did you use a linear formula?

<details><summary>Answer</summary>

Because the goal is a game that feels fair, not a simulation. With an inverse-square law, the force becomes huge near the surface and never quite reaches zero, so the ball snaps to magnets and far ones still disturb it. The linear version has a known maximum and a clear edge, which can be drawn on screen as the magnet's field and tuned with two numbers, `strength` and `range`. The cost is realism, which nobody asks for in a puzzle game.

Files: `Assets/Scripts/Magnet.cs`.
</details>

## 5. Testing a game (why this choice)

How do you test automatically that a level can be finished?

<details><summary>Answer</summary>

The player reads its commands from an interface, `IPlayerInput`. In the game it's the keyboard and touch screen; in tests it's `ReplayInput`, which plays a list of steps such as "roll right until x > 6.6" or "switch". Steps end on a position or a time, not on a frame number. One test per level replays its solution and checks that the goal is reached with no death. A second one holds right without ever switching, and checks that this does **not** finish the level, so each level really needs its idea. If I change a level and break it, a test fails.

Limit: this proves a level is *possible*, not that it's fun or fair. That's what the playtest data is for.

Files: `Assets/Tests/PlayMode/LevelSolutionTests.cs`, `Assets/Scripts/ReplayInput.cs`, `Assets/Scripts/LevelSolutions.cs`.
</details>

## 6. When the player closes the tab (how it works)

You want to know who gives up. But a player who gives up just closes the page. How do you still get their data?

<details><summary>Answer</summary>

While a level is played, the game hands the browser an up-to-date copy of the run every 2 seconds and after each death, marked as `left`. If the page is closed, JavaScript sends that copy with `navigator.sendBeacon`, which is made for this: the browser finishes sending it after the page is gone. If the level ends normally, the copy is cleared and the real result is sent. Without this, the data would only show people who finished, and the levels would look easier than they are (survivorship bias).

Files: `Assets/Scripts/LevelFlow.cs` (`Update`, `SendRun`), `Assets/Scripts/Telemetry.cs`, `Assets/Plugins/WebGL/Telemetry.jslib`.
</details>

## 7. An open endpoint (security)

Anyone can send data to your `POST /runs` without logging in. What could go wrong, and what protects it?

<details><summary>Answer</summary>

Someone could send garbage, huge bodies or thousands of requests. So the API checks every field (types, ranges, a strict format for the id), stops reading after 16 KB, and limits runs per visitor (120 per 10 minutes) and in total (3,000 per hour). Reading the data back needs a secret token, compared in constant time. The token is on the server and never in the game.

What it can't stop: someone sending believable **fake** runs, because all the game's code is in the player's browser. For balancing 5 levels that risk is acceptable. For a leaderboard with prizes it wouldn't be.

Files (portfolio repo): `api/app/runs.py`.
</details>

## 8. Privacy (why this choice)

What do you store about players, and why is that enough?

<details><summary>Answer</summary>

A random id per browser, the game version, the level, the result, the time, the restarts and where each death happened. No name, email or IP address in the database. The random id is needed to count *players* rather than attempts, because one person who retries 20 times shouldn't look like 20 people. The menu explains it and has a switch to turn it off. The version number lets me compare before and after a balance change.

Files: `Assets/Scripts/Progress.cs` (`PlayerId`, `TelemetryOn`), `Assets/Scripts/Telemetry.cs`.
</details>

## 9. A lost run (debugging)

A friend finishes level 1, but no run appears in the database. How do you investigate?

<details><summary>Answer</summary>

Follow the data from the game to the database, one step at a time:

1. **Is it meant to send?** Play data may be off in the menu, and nothing is ever sent from the Unity editor.
2. **Did the browser send it?** Open the Network tab and look for `POST /runs`. An ad blocker can block it.
3. **What did the API answer?** 201 is saved, 422 is a wrong field, 429 is the rate limit. No answer can mean the free server was asleep: it sleeps after 15 minutes, which is why the menu calls `/health` to wake it.
4. **Which database?** `/health` says `postgres` or `sqlite (temporary)`. With SQLite on Render, runs vanish at each restart. This project ran that way until the database address was set on the server.

Files: `Assets/Scripts/Telemetry.cs`, and in the portfolio repo `api/app/runs.py` (`storage`).
</details>

## 10. Reading the numbers (harder)

The data says 40% of players finish level 3, against 80% for the others. What do you do? And how would you know that your change worked?

<details><summary>Answer</summary>

First, how many players is that? 40% of 5 people is 2 people, which proves very little, so I'd always give the count with the percentage. Then I'd look for the reason: deaths in one spot suggest a jump that's too tight, while long times with few deaths suggest people don't understand what to do. Those need different fixes.

I'd change **one thing**, with a target chosen beforehand ("completion from 40% to 60%"), and publish it as a new version so the runs can be separated by `build`. Then I'd compare new players on both versions, because someone who already played has learned the level. I'd also remember that levels unlock in order, so level 3 is only played by people who passed level 2: compare each level with those who **started** it, not with everyone.

Files: `tools/download_runs.py`, and the `playtest-analyst` subagent in claude-dev-toolkit.
</details>
