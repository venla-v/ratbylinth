# Ratbylinth

A small 2D maze game made with Unity. You're a hungry rat in a randomly generated labyrinth: find and eat cheese to win. Avoid rat poison. Every round builds a new maze, so no two runs look the same.

## How to play

| Key | Action |
| --- | --- |
| `W` | Move up |
| `A` | Move left |
| `S` | Move down |
| `D` | Move right |

1. Press **Options** on the main menu to choose your rat color and change sound options.
2. Press **Start** on the main menu to play.
2. Run through the maze and touch the cheese to eat it. Avoid touching the rat poison.

## Features

- **Random spawns**: the rat, the cheese and the poison are placed on random open tiles.
- **Animated sprites**: the rat has idle, run and death animations and faces the way it moves; the cheese bobs up and down and has an eating animation; the poison bobs up and down and has a drinking animation.
- **Sound**: separate menu and in-game music, sewer ambience, footsteps, eating sounds, drinking sounds, dying sounds, a click for UI buttons and a stage-clear jingle.
- **Pixel-art look**: all items (rat, cheese, poison) drawn by creator

## Getting started

### Requirements

- **Unity 6000.6.11f1** (Unity 6). Other Unity 6 versions may work, but this is the version the project was made with.
- Unity Hub (recommended)

### Open the project

```bash
git clone https://github.com/venla-v/ratbylinth.git
```

1. In Unity Hub, choose **Add → Add project from disk** and select the `ratbylinth` folder.
2. Open it with Unity 6000.6.11f1. The first import can take a few minutes.
3. Open `Assets/Scenes/StartScene.unity` and press **Play**.

### Build

The build settings already include both scenes, with `StartScene` first. Go to **File → Build Profiles**, pick your platform and build. The default resolution is 1920 × 1080.

### How it works

- **`MazeGenerator`** starts with a grid of walls and digs tunnels with a stack-based depth-first search. Each wall tile becomes a cube with a `BoxCollider2D`, so the rat can't pass through. The open tiles are saved and used to place the rat, the cheese and the poison. `ResetMaze()` clears everything and builds a new maze, which the restart button uses.
- **`PlayerMovement`** reads WASD through the new Input System and sets the `Rigidbody2D` velocity directly, with gravity off and rotation frozen.
- **`CheeseScript`** detects the rat with a 2D trigger (the rat is on layer 3), plays the eating animation and sound, adds a point and briefly stops the rat while it eats.
- **`PoisonScript`** detects the rat with a 2D trigger (the rat is on layer 3), plays the drinking animation and sound, and triggers the rat dying animation.
- **`LogicScript`** keeps the score, shows the win screen at 3 points and handles the restart and menu buttons.

## Built with

- Unity 6 with the Universal Render Pipeline (2D)
- Unity Input System
- TextMesh Pro
- Unity 2D Animation

## Credits

Music and sound effects are third-party royalty-free tracks.

## License

Copyright © 2026 venla-v. **All rights reserved.** See [LICENSE](LICENSE).
