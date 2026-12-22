# Coin Island (Остров монет)

A small 3D game: a boy runs around a tropical island and collects 12 coins as fast as he can. The same island is made in two looks, and one key switches between them.

**Created by Abdulloh** ([@vosiqovabdulloh08-dev](https://github.com/vosiqovabdulloh08-dev))

![The island](docs/island.jpg)

## Download and play

1. Open [Releases](../../releases/latest) and download `OstrovMonet-Windows.zip`.
2. Unpack the whole archive.
3. Run `OstrovMonet.exe`.

Windows may show a blue "Unknown publisher" window, because the game has no paid signature. Press "More info", then "Run anyway".

The game runs on 64-bit Windows. The text in the game is in Russian.

## Controls

| Key | Action |
|---|---|
| WASD or arrows | Walk |
| Space | Jump |
| Tab | Switch the look: plain or polished |
| R | Start again |
| Esc | Quit |

## Two looks, one game

The game starts in the plain look. Press **Tab** to see the polished one. The rules, the island plan and the places of the coins are the same, so you can compare what art, light and sound add to a game.

| | Plain | Polished |
|---|---|---|
| Ground | One green colour | Grass, flowers and a path |
| Water | A flat blue surface | Waves, foam at the shore, colour that depends on depth |
| Sky | Unity's standard sky | Its own sky with clouds |
| Picture | Straight from the camera | Bloom, richer colours, light fog |
| Coins | Disappear | Sparks, a sound and a small hop |
| Victory | Text | Confetti, a melody and a banner |

| Plain | Polished |
|---|---|
| ![](docs/plain.jpg) | ![](docs/polished.jpg) |

## How it works

1. **The rules are in one short file.** `Game.cs` checks the distance from the boy to each coin. If it is close enough, the coin is taken.
2. **`Game.cs` only announces events:** "coin taken" and "won". `Juice.cs` listens to them and adds sparks, sounds and animation. That is why both looks share the same rules.
3. **The sounds have no files.** `Juice.cs` calculates the sound waves for the coin, the victory melody and the sea.
4. **The scenes are built by code.** `BuildAll.cs` places the island, the coins, the light and the camera, then builds the game.
5. **If the boy goes too deep into the water,** he returns to the start.

## How it was made

| | |
|---|---|
| Date | 16 December 2026 |
| Engine | [Unity 6](https://unity.com/) (6000.6.12f1) with the Universal Render Pipeline |
| Language | **C#**, about 500 lines, plus **HLSL** shaders for the sky and the water |
| 3D models | [Blender](https://www.blender.org/): the boy, the island, palms, rocks and coins |
| Sounds | Made in code |

### Where to look in the code

| File | What it does |
|---|---|
| `Assets/Scripts/Game.cs` | The rules: coins, time, winning |
| `Assets/Scripts/Player.cs` | The boy: walking, jumping, animation |
| `Assets/Scripts/FollowCamera.cs` | The camera |
| `Assets/Scripts/Juice.cs` | Sparks, sounds and the screen of the polished look |
| `Assets/Scripts/PlainHud.cs` | The screen of the plain look |
| `Assets/Shaders` | Sky and water |
| `Assets/Editor` | Builds both scenes and the game |
| `Assets/Scripts/Bot.cs` | A bot that plays both looks to the end |

### Open the project

Open the folder in Unity 6000.6.12f1. The scenes are `Assets/Plain.unity` and `Assets/Polished.unity`. To build the game, run `BuildAll.Run`:

```
Unity.exe -batchmode -quit -buildTarget StandaloneWindows64 -projectPath . -executeMethod BuildAll.Run
```
