# Galaxy Shooter Pro

Galaxy Shooter Pro is a 2D single-player endless space shooter developed using Unity and C#. It was my first Unity game development project, created while following the Udemy course *The Ultimate Guide to Game Development with Unity (Official)*.

The objective is to survive for as long as possible, destroy enemy spaceships, collect power-ups, and earn points before losing all three lives.

## Game Information

| Category | Details |
|---|---|
| Version | 0.1 (Original course project) |
| Genre | 2D Arcade / Endless Space Shooter |
| Game Mode | Single-player |
| Engine | Unity 2021.3.13f1 (LTS) |
| Programming Language | C# |
| Target Platform | WebGL (Desktop Browser) |

## Gameplay Features

- Horizontal and vertical spaceship movement with horizontal screen wrapping.
- Laser-based combat with a firing cooldown.
- Randomized enemy and power-up spawning.
- Three lives with visual engine damage effects.
- A scoring system that awards 10 points for each enemy destroyed by laser fire.
- Animated explosions, sound effects, and background music.
- Main menu, game-over display, and restart functionality.

## How to Play

1. Start the game from the main menu.
2. Shoot the asteroid to begin the enemy and power-up spawning sequence.
3. Destroy enemy spaceships and avoid collisions.
4. Collect power-ups to improve your chances of survival.
5. Earn as many points as possible before losing all three lives.

### Controls

| Action | Keyboard Input |
|---|---|
| Move | WASD or Arrow Keys |
| Fire Laser | Spacebar (press repeatedly) |
| Restart After Game Over | R |

### Power-ups

| Power-up | Effect |
|---|---|
| Triple Shot | Fires three lasers simultaneously for five seconds. |
| Speed Boost | Doubles movement speed for five seconds. |
| Shield | Absorbs one incoming hit. |

## What I Learned

This project introduced me to foundational Unity and C# game development concepts, including:

- Player movement, input handling, and projectile systems.
- Collision detection and damage handling.
- Prefabs, components, and object instantiation.
- Coroutines for enemy spawning and temporary power-ups.
- Scene management and gameplay state handling.
- User interface updates, animations, and audio integration.

## Running the Project Locally

1. Clone or download this repository.
2. Install Unity 2021.3.13f1 through Unity Hub or the Unity Download Archive.
3. In Unity Hub, add the `Galaxy Shooter Pro` folder containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project and allow Unity to import its assets.
5. Open `Assets/Scenes/Main_Menu.unity` and enter Play Mode.

Install the WebGL Build Support module if you intend to create a browser build.

## Project Status

Version 0.1 represents the original course-based project and serves as a development baseline. The game has been uploaded to itch.io but is not yet publicly available.

Future development will focus on updating the Unity Editor, fixing bugs, refining the existing gameplay, improving enemy variety and difficulty, and polishing the interface, visuals, and audio while maintaining a straightforward arcade experience.

## Credits and Acknowledgments

- **Course:** *The Ultimate Guide to Game Development with Unity (Official)* on Udemy.
- **Development tools:** Unity and C#.
- **Assets:** Third-party/course assets are subject to their respective licenses. Redistribution permissions should be verified before making the source project or game publicly available.

This project is a learning project based on the course above. Future independent improvements will be documented separately from the original version.
