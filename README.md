# Chess | Board logic in Unity

A chess prototype exploring board representation, piece movement and turn-based interaction.

**Unity 2022.3.11f1** · **C#** · **Game development prototype**

![Gameplay preview](media/gameplay.png)

## Gameplay

**Gameplay preview** (30-second excerpt; full recording linked below)

https://github.com/user-attachments/assets/3b6a254e-f728-43ec-b180-cc21aa30a298

- [Watch gameplay recording 1](media/gameplay-1.mp4)

The recordings were captured in the Unity Editor.

## Code highlights

- **[Board state and turns](Assets/Scripts/Controller.cs)** — Stores pieces in an 8×8 array, tracks the active player and manages turn changes and promotion.
- **[Piece movement](Assets/Scripts/Chesssman.cs)** — Generates move plates for different piece patterns, including line and L-shaped movement.
- **[Move selection](Assets/Scripts/MovePlate.cs)** — Handles interaction with move indicators and updates the board when a move is selected.

These links point to the actual implementation, making it easy to explore the mechanics in context.

## Open in Unity

1. Install Unity Hub, Unity **2022.3.11f1**, and [Git LFS](https://git-lfs.com/).
2. Run `git lfs install`, then clone this repository.
3. Add the cloned directory in Unity Hub and allow Unity to import its assets.
4. Open `Assets/Resources/Scenes/SampleScene.unity` and press Play.

## Repository layout

- `Assets/` — C# scripts, scenes, prefabs and game assets
- `Packages/` — Unity package configuration
- `ProjectSettings/` — Unity project and build settings
- `media/` — gameplay recording(s) and preview image

## Status and credits

The project is shared as a learning and portfolio prototype; behaviour and full rule coverage have not been independently verified in Unity.
> **Project note:** This is a development prototype. Review third-party asset licenses and verify individual contributions before reuse or attribution.

