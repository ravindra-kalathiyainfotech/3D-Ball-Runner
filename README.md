# BALL RUNNER — 3D Stylized Low-Poly Arcade Game

A complete, modular **3D Ball Runner** game built with **Unity 6000.7.1f1 (URP)**, **Cinemachine 3.1.8**, **New Input System**, and custom low-poly 3D assets.

## Project Structure

```
BallRunner/
  Assets/
    Art/
      Models/          # 33 custom low-poly .obj 3D models (ball, platforms, collectibles, obstacles, environment)
      Materials/       # 23 URP Lit & procedural skybox palette materials
      Textures/        # 8 procedural stylized PNG textures (checkered track, ball chevrons, star cubes, stripes, jump pad, finish banner)
    Audio/
      Music/           # BGM_SkyRunner.wav (124 BPM arcade loop)
      SFX/             # 10 SFX WAV clips (Coin, Gem, Diamond, Jump, Land, Hit, Checkpoint, GameOver, Victory, Button)
    Prefabs/
      Player/          # PlayerBall.prefab (Rigidbody, SphereCollider, Trail, Particles, SkinApplier, BallController)
      Platforms/       # Straight, Wide, Narrow, LeftTurn, RightTurn, Floating, Moving, JumpPad, Ramp, Checkpoint
      Obstacles/       # Barrier, Spikes, RotatingBar, SwingingMallet, MovingBlock, Barrel, Spinner
      Collectibles/    # Coin, Gem, Diamond, Crown, Star
      Environment/     # FloatingIsland, IslandLarge, TreePalm, TreeCube, Cloud, Rock, Mountain, ArchGate, Fence, WaterPlane
    Scenes/
      MainMenu.unity
      LevelSelection.unity
      Gameplay.unity
      GameOver.unity
      LevelComplete.unity
    Scripts/
      Core/            # Palette, GameConstants, Ease, SceneLoader, GameManager
      Player/          # BallController, BallSkinApplier, BallVisualFX
      Camera/          # RunnerCameraFollow
      Gameplay/        # MovingPlatform, RotatingObstacle, SwingingMallet, MovingBlock, HazardTrigger, JumpPad, Checkpoint, FinishGate, CloudDrift
      Levels/          # LevelData, LevelDefinitions (5 handcrafted levels), LevelBuilder
      Collectibles/    # CollectibleItem
      UI/              # UITheme, UIButtonJuice, MainMenuUI, LevelSelectionUI, GameplayHUD, GameOverUI, LevelCompleteUI
      Audio/           # AudioManager
      SaveSystem/      # SaveData, SaveManager (PlayerPrefs JSON persistence)
      Editor/          # BallRunnerAssetGenerator, BallRunnerAudioGenerator, BallRunnerSceneBuilder, BallRunnerBuildScript
    Settings/          # BallRunnerPostProfile.asset (ACES Tonemapping, Bloom, Vignette, Color Adjustments)
```

## Controls

### PC (Windows / macOS)
- **A / Left Arrow:** Move Left
- **D / Right Arrow:** Move Right
- **Space / W / Up Arrow:** Jump
- **Escape:** Pause / Resume

### Android Mobile
- Switchable in **Settings**: **Buttons** (Left / Right / Jump touch buttons) or **Swipe** (Swipe Left / Right / Up to jump).

## 5 Playable Levels
1. **LEVEL 1 — BEGINNER** (*Tropical Sky Run*): Wide checkered platforms, coin arcs, barriers, barrels, jump pad, checkpoint, crown.
2. **LEVEL 2 — ADVENTURE** (*Breezy Bridges*): Narrow pathways, moving purple star blocks, spikes, floating slabs, gems & diamond.
3. **LEVEL 3 — CHALLENGE** (*Mallet Mayhem*): Swinging red/white mallets, rotating bars, moving platforms, ramps, jump pads.
4. **LEVEL 4 — SKY ADVENTURE** (*Floating Archipelago*): High floating islands, dual checkpoints, spinner obstacles, complex combos.
5. **LEVEL 5 — FINAL RUN** (*Golden Sky Citadel*): Fast pace, narrow passages, full obstacle combinations, crowns, diamonds & grand finish gate.

## How to Open & Run
1. Open **Unity Hub** → **Add** → select `BallRunner/` folder (`Unity 6000.7.1f1`).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
3. Use the top menu **`BallRunner/`** to regenerate assets, audio, scenes, or run builds:
   - `BallRunner → BUILD EVERYTHING (Assets + 5 Scenes)`
   - `BallRunner → 1. Generate Assets & Prefabs`
   - `BallRunner → 2. Build All 5 Scenes`
   - `BallRunner → 3. Generate Audio WAV Assets`
   - `BallRunner → 4. Build macOS Standalone`

## Exporting Android APK & Windows EXE
This machine currently has `MacStandaloneSupport` and `WebGLSupport` installed under Unity `6000.7.1f1`.
To build for **Android** and **Windows**:
1. Open **Unity Hub → Installs → 6000.7.1f1 → Add Modules**.
2. Install **Android Build Support** (with OpenJDK + Android SDK & NDK) and **Windows Build Support (Mono)**.
3. In Unity: **File → Build Profiles**, choose **Android** or **Windows**, ensure all 5 scenes (`MainMenu` at index 0) are enabled, and click **Build**.

## Note on 3D Models
Because Blender was not running / connected to the Blender MCP server during generation, all 33 low-poly 3D `.obj` models were procedurally generated in `Assets/Art/Models/` by `BallRunnerAssetGenerator.cs`. Once Blender is open with the official Blender Lab MCP add-on started, you can swap or enhance any `.obj` model in `Assets/Art/Models/` and re-run `BallRunner → 1. Generate Assets & Prefabs`.
