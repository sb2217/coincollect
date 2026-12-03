# 2 Player Coin Collect

A 3D local 2-player competitive coin-collection game built with **Unity 6000.5.8f1**, featuring customizable keybindings and adjustable game speed.

## Gameplay & Mechanics
- **Head-to-Head Coin Race (`GameManager`, `Coin`):** Two players move and jump across the 3D arena to grab spinning coins before their opponent does.
- **Win Condition:** First player to collect `8` coins wins immediately—or if the `60`-second match timer runs out, the player with more coins wins (ties end in `DRAW!`).
- **Options & Customization (`OptionsManager`, `KeyBindings`):**
  - Adjust game speed (`0.50x` to `2.00x`).
  - Rebind all 10 movement/jump keys interactively (persisted via `PlayerPrefs`; press `R` in Options to restore defaults).

## Default Controls
- **Player 1 (`Player1.cs`):** `W` `A` `S` `D` to move, `Space` to jump
- **Player 2 (`Player2.cs`):** `Up` `Left` `Down` `Right` Arrow keys to move, `Right Ctrl` to jump
- **Pause / Resume:** `Esc` (`PauseMenu.cs`)

## Project Structure
- `Assets/Scenes/` — `MainMenu.unity`, `GameScene.unity`
- `Assets/Scripts/` — `Player1.cs`, `Player2.cs`, `Coin.cs`, `GameManager.cs`, `KeyBindings.cs`, `OptionsManager.cs`, `MenuManager.cs`, `PauseMenu.cs`, `ButtonSound.cs`

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.5.8f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
