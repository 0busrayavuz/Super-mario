# Super Mario - Unity 2D Platformer

A Unity-based 2D platformer inspired by the classic Super Mario gameplay loop.
The project includes player movement, enemies, collectibles, power-ups, audio,
HUD elements, lives, a countdown timer, game-over handling, and a level-complete
sequence.

## Features

- Responsive horizontal movement and variable-height jumping
- Goomba and Koopa enemy behavior
- Coins, extra lives, and multiple power-ups
- Breakable blocks, mystery blocks, pipes, and flag-pole completion
- HUD for coins, lives, and remaining time
- Start, victory, and game-over interfaces
- Sound effects for movement, collectibles, damage, and level completion
- Side-scrolling camera behavior

## Controls

| Action | Keyboard |
| --- | --- |
| Move | `A` / `D` or Left / Right Arrow |
| Jump | `Space`, `W`, or Up Arrow |

## Requirements

- Unity `6000.3.9f1`
- A desktop platform supported by Unity

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/0busrayavuz/Super-mario.git
   ```

2. Open Unity Hub and select **Add project from disk**.
3. Choose the cloned project directory.
4. Open `Assets/Scenes/1-1.unity`.
5. Press **Play** in the Unity Editor.

Unity will regenerate local folders such as `Library`, `Logs`, and
`UserSettings` when the project is opened.

## Project Structure

```text
Assets/
  Audio/       Sound effects
  Materials/   Physics materials
  Prefabs/     Reusable game objects
  Scenes/      Playable Unity scenes
  Scripts/     Gameplay and UI logic
  Sprites/     2D visual assets
Packages/      Unity package manifest and lock file
ProjectSettings/
               Unity project configuration
```

## Disclaimer

This is a non-commercial educational fan project. Super Mario and related
characters, names, audio, and visual assets are trademarks or copyrighted
works of Nintendo. This repository is not affiliated with or endorsed by
Nintendo.
