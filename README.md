# Street Racing — Time Attack (Unity Semester Project)

A 3D arcade racing game made with **Unity** and **C#**. Pick one of four cars and race three laps through the checkpoint rings before the clock runs out. Collect time pickups, hit boost pads, avoid traffic cones, and try to beat your best time.

> **Based on [Street Racing](https://github.com/lcscout/street-racing-unity) by Lucas Coutinho (MIT license).**
> This semester project extends that game with a time limit and failure condition, a Results scene, restart, sound effects, new interactive objects, bug fixes and automated tests. See [What I changed](#what-i-changed) and [Credits](#credits).

![Results screen](Docs/Screenshots/results-screen.png)

## Features

- **4 playable cars** with different handling. The Jumpy car can jump and the Shark Truck can switch modes.
- **Realistic car physics** with WheelColliders: friction changes on grass, plus downforce, drifting, skid marks and tyre smoke.
- **3 laps of checkpoint rings**, with a lap counter, race timer and minimap.
- **Race time limit (failure condition):** each checkpoint adds time based on the distance to the next one. If the clock reaches 0, or you fall off the track, it's **Game Over**.
- **Time Pickups:** spinning clocks that add +5 seconds and come back after 20 seconds.
- **Boost Pads:** a burst of speed, with a higher top speed for 2.5 seconds.
- **Traffic Cones:** physics objects you can knock over, but each hit costs 2 seconds.
- **Results scene:** WIN or GAME OVER, race time, best time and a "NEW RECORD!" badge, with **Restart**, **Main Menu** and **Quit** buttons.
- **Best times saved** for each car, so they survive closing the game.
- **Sound effects:** engine (pitch follows speed), tyre skid, crash, countdown beeps, checkpoint chime, pickup, boost, cone hit, win, lose and button clicks.
- **Pause menu:** Resume, Recover car, Restart, Menu.

| Time Pickup | Boost Pad | Traffic Cones |
|---|---|---|
| ![Time pickup](Docs/Screenshots/time-pickup.png) | ![Boost pad](Docs/Screenshots/boost-pad.png) | ![Traffic cones](Docs/Screenshots/traffic-cones.png) |

## Controls

| Key | Action |
|---|---|
| W / S or ↑ / ↓ | Accelerate / reverse |
| A / D or ← / → | Steer (also rotates the car in the air) |
| Space | Handbrake / drift |
| Left Shift | Special: jump (Jumpy) or switch mode (Shark Truck) |
| Esc | Pause menu |
| R or Enter | Restart (on the Results screen) |

## How to win and lose

- **Win:** drive through every checkpoint ring for all 3 laps before the time runs out.
- **Lose:** the time limit reaches 0, or the car falls off the track.
- **Restart:** use the Restart button on the Results screen or in the pause menu, or press R.

## Technologies

- Unity **2022.3.57f1 LTS** with the Universal Render Pipeline (URP)
- C#
- TextMesh Pro, Unity UI, Animator, WheelCollider physics
- Unity Test Framework (play-mode tests)
- Git and GitHub

## How to run

**Play the Windows build:** download the zip from the repository's **Releases** page, unzip it and run `StreetRacing.exe`. You don't need Unity.

**Open the project:**
1. Install Unity **2022.3.57f1** (any 2022.3 LTS version should work) through Unity Hub.
2. Clone this repository.
3. In Unity Hub choose **Add → Add project from disk** and select the `Programming-Theory` folder.
4. Open `Assets/Scenes/Menu Scene.unity` and press Play.

**Build it yourself:** File → Build Settings → Windows → Build. The scene order is already set: Menu, Game, Results.

## Project structure

```
Programming-Theory/Assets/
├── Scenes/            Menu Scene, Game Scene, Results Scene
├── Scripts/
│   ├── GameManager.cs        game state, win/lose, best times, scene loading
│   ├── LapsManager.cs        checkpoints, laps, race timer
│   ├── RaceTimeLimit.cs      time limit (failure condition)
│   ├── AudioManager.cs       sound effects and button clicks
│   ├── ResultsController.cs  Results scene
│   ├── UIManager.cs, PauseMenu.cs, MenuController.cs, ...
│   ├── Vehicles/             CarController (abstract) + 4 car types
│   └── Interactables/        TimePickup, BoostPad, TrafficCone
├── Prefabs/Gameplay/  Time Pickup, Boost Pad, Traffic Cone, Audio Manager
├── Animations/        menu animations + Time Pickup Spin, Boost Pad Pulse, New Record Pulse
├── Audio/SFX/         sound effects
└── Tests/PlayMode/    automated game-loop tests
```

## What I changed

New features, added to the original game:
- Race time limit with a checkpoint bonus based on distance (`RaceTimeLimit.cs`)
- Results scene and Restart (`ResultsController.cs`, `GameManager.EndRace` / `RestartRace`)
- Time Pickup, Boost Pad and Traffic Cone, each with its own script, prefab and (for the pickup and pad) animation
- Audio system and 12 sound effects (`AudioManager.cs`, engine and skid audio in `CarController.cs`)
- Best times saved with `PlayerPrefs`
- Project upgraded from Unity 2020.3 to 2022.3 LTS

Bugs fixed in the original code:
1. The final lap's time was missing from the total race time.
2. The race timer started only at the first ring and kept running after the race ended.
3. The wheel-ground check crashed if the ground had no Renderer, and it copied a material every physics frame. It now uses `sharedMaterial`.
4. The top-speed limit compared metres per second with miles per hour in Imperial mode.
5. After "GO!", a new coroutine started every frame.
6. Any collider, for example a pushed cone, could trigger a checkpoint. Now only the player's car can.
7. Scenes were loaded by build index. They're now loaded by name.
8. The minimap and camera threw errors when the Game Scene was reloaded.

## Testing

Automated play-mode tests (`Assets/Tests/PlayMode/GameLoopTests.cs`) play the real game and check:
- losing when time runs out shows Game Over
- passing every checkpoint across 3 laps shows the win screen and saves the best time, and **Restart** starts a new race
- a Time Pickup adds time, a Boost Pad boosts the car, and hitting a cone costs time

Run them with **Window → General → Test Runner → PlayMode → Run All**. Any error in the console fails a test.

## Credits

- **Original game:** [Street Racing](https://github.com/lcscout/street-racing-unity) by [Lucas Coutinho](https://lucascoutinho.dev/gh), MIT license (see [LICENSE](LICENSE)).
- **Car models:** [Cartoon Car - Vehicle Pack](https://assetstore.unity.com/packages/3d/vehicles/cartoon-car-vehicle-pack-180962) (Unity Asset Store).
- **Roads:** [Low Poly Road Pack](https://assetstore.unity.com/packages/3d/environments/roadways/low-poly-road-pack-67288) by BrokenVector (Unity Asset Store).
- **Prototype objects and particles:** the Course Library from Unity Learn's [Junior Programmer](https://learn.unity.com/pathway/junior-programmer) pathway (included in the original project).
- **Mesh Combiner:** a free Unity Asset Store editor tool (included in the original project).
- **Sound effects:** generated for this project (synthesized), no third-party audio.
- **Engine:** Unity, with TextMesh Pro and the Universal Render Pipeline.
