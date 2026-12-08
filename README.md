<div align="center">

# 🥕 Carrot Defense

**A 3D top-down elemental shooter built in 48 hours at the FH Salzburg Game Jam (March 8–10, 2024).**

![Unity](https://img.shields.io/badge/Unity-2022.3.21f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue)
![Game Jam](https://img.shields.io/badge/Game%20Jam-48h-orange)
![License](https://img.shields.io/badge/License-MIT-green)

![Gameplay](docs/screenshots/gameplay.gif)

</div>

---

## About the game

Monsters made of fire, water and stone are marching towards your precious carrot.
You play a small burrow animal that has to protect it. Grab elemental power-up orbs,
change your attack element and pick the right element against the right enemy:
the wrong one does no damage at all.

The game was created from scratch by a team of three in one weekend at the
**Game Jam of FH Salzburg** (Salzburg University of Applied Sciences).

## Features

- **Elemental combat system** — Fire, Water and Earth with rock-paper-scissors style
  weaknesses (×1.5 damage on weakness, immunity on resistance)
- **Power-up state machine** — orbs switch the player into an elemental state with its own
  projectile, sound, skin material and particle effects for a limited duration
- **Enemy spawner** with random spawn points and enemy types that rush the carrot
- **Mouse aiming** via ray-plane intersection, WASD movement with a physics-driven controller
- **Juice**: VFX for hits, deaths, spawns and power-ups, animated main menu, music and SFX
- World-space health bars and a carrot health bar; game over when the carrot is eaten

### Elemental damage chart

| Bullet ↓ / Enemy → | 🔥 Fire | 💧 Water | 🪨 Earth |
|---|:---:|:---:|:---:|
| 🔥 **Fire**  | 1×   | **1.5×** | 0 |
| 💧 **Water** | 0    | 1×       | **1.5×** |
| 🪨 **Earth** | **1.5×** | 0    | 1× |

## Screenshots

| Main menu | Fire power-up: defending the carrot |
|---|---|
| ![Main menu](docs/screenshots/main-menu.png) | ![Gameplay](docs/screenshots/gameplay.png) |
| **Water power-up** | **Fire vs. elemental enemies** |
| ![Water power-up](docs/screenshots/powerup.png) | ![Enemies](docs/screenshots/enemies.png) |

## Controls

| Input | Action |
|---|---|
| `W` `A` `S` `D` | Move |
| Mouse | Aim |
| Left mouse button | Shoot |
| Walk into an orb | Pick up an elemental power-up |

## Play / build it yourself

1. Install **Unity 2022.3.21f1** (LTS) via Unity Hub.
2. Clone the repository and open the folder `Gamejam 08_03_2024` as a project.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

Build from the editor menu **Build → macOS / Windows**, or headless:

```bash
Unity -batchmode -quit -projectPath "Gamejam 08_03_2024" -executeMethod BuildScript.BuildMac
```

Builds end up in `Gamejam 08_03_2024/Builds/`.

## Project structure

```
Gamejam 08_03_2024/
└── Assets/
    ├── _Scripts/           # Gameplay code (player, enemies, bullets, power-ups, UI)
    ├── Scriptable Objects/ # PowerState assets (Fire / Water / Earth / Normal)
    ├── Prefabs/            # Player, enemies, bullets, orbs, spawner
    ├── Scenes/             # MainMenu.unity, Game.unity (+ team test scenes)
    ├── VFX_Graphs/ Shaders/ Animations/ Audio/
    └── …                   # Third-party asset packs (see Credits)
```

Key scripts:

| Script | Responsibility |
|---|---|
| `PlayerController.cs` | Shooting, fire rate, power-state switching and timers |
| `PowerState.cs` | ScriptableObject describing an element (bullet, sound, skin, VFX, duration) |
| `Movement.cs` | WASD movement and mouse aiming |
| `Enemy.cs` | Chasing the carrot and elemental damage resolution |
| `EnemySpawner.cs` | Timed spawning at random spawn points |
| `CarrotSystem.cs` | Carrot health, health bar and game over |

## Team

| Who | Focus |
|---|---|
| **Linus** ([@Linus132](https://github.com/Linus132)) | Enemies & spawner, shooting & bullets, elemental enemy types, sound design / SFX, walk animation |
| **Allen Bateman** ([@allenbateman](https://github.com/allenbateman)) | Player power-up system & state transitions, camera, main menu, VFX |
| **Maja** | Player movement, 3D models & textures, terrain / level, music |

Original repository: [allenbateman/GamejamFh](https://github.com/allenbateman/GamejamFh)

## Post-jam fixes

The jam version is kept as-is, with a few bug fixes so the project builds and plays correctly:

- Removed a `UnityEditor` import from a runtime script, which broke standalone builds
- The player's health component was created with `new` instead of being fetched from the
  GameObject, so the player had 0 HP and died on the first enemy contact
- The enemy spawner never picked the last spawn point or the last enemy type (off-by-one)
- Null-safe target lookup for enemies and a death VFX when enemies are shot down
- Added a command-line build script (`Assets/Editor/BuildScript.cs`)

## Credits

Built with Unity and the following third-party packs (all rights remain with their authors):
Cartoon FX Remaster (Jean Moreno), Kevin Iglesias animations, Highlight Plus, Graphy,
Cinemachine, Flat Textures Pack, Kawaii Slimes, Free Burrow Cute Series, Simple Nature Pack,
Low Poly Dungeons Lite, Cartoon Farm Crops, Free Stylized Skybox, Vefects, Piloto Studio,
Bitgem, Desdinova, amusedART and TextMesh Pro.

## License

Game code is released under the [MIT License](LICENSE).
Third-party assets are subject to their own licenses (e.g. the Unity Asset Store EULA).
