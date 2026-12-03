# Cube Shooter

A 3D first-person timed target-shooting game built with **Unity 6000.3.21f1** using the Unity Input System.

## Gameplay & Mechanics
- **Color-Matched Shooting:** Aim and fire raycast shots at oscillating red and blue target cubes (`CubeMovement`, `ShootingSystem`):
  - Hit `3` `RedTarget` cubes using the **Shoot Red** action.
  - Hit `3` `BlueTarget` cubes using the **Shoot Blue** action.
- **Time Attack:** Each round starts with a `20`-second countdown (`GameManager`). Every matching target hit destroys the cube and adds `+5` seconds to the timer.
- **Win / Loss:** Destroy `3` Red and `3` Blue targets before the timer reaches `0` to win; otherwise the round ends in a loss with a Replay option.

## Controls
Configured via Unity Input System callbacks (`PlayerMovement`, `ShootingSystem`):
- **Move:** `MoveInput` (WASD / Arrow keys)
- **Look:** `LookInput` (Mouse look, cursor locked during gameplay)
- **Shoot Red / Blue:** `ShootRed` and `ShootBlue` input actions

## Project Structure
- `Assets/Scenes/` — `SampleScene.unity`
- `Assets/Scripts/` — `PlayerMovement.cs`, `ShootingSystem.cs`, `CubeMovement.cs`, `GameManager.cs`

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.3.21f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/SampleScene.unity` and press **Play**.
