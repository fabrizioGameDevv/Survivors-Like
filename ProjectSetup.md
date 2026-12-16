# Unity 2D – Project Setup

The steps I follow to set up a new Unity 2D project, from an empty repo to the first commit.
Rules to follow while working on the project are in [RULES.md](RULES.md).

---

## 1. Before Opening Unity

- [ ] Create the Git repo **first** and add a Unity `.gitignore` (see [section 6](#6-version-control-git)).
- [ ] Pick the template: **Universal 2D** (URP + 2D Renderer, gives 2D lights and shadows).
- [ ] Use an **LTS** Unity version and write it down in the README.
- [ ] Name the project with no spaces or special characters, e.g. `MySurvivorGame`.

---

## 2. Folder Structure

Create this tree. Everything I make goes inside `_Project`; the underscore keeps it at the top of the list, apart from third-party assets.

```
MySurvivorGame/                    # repo root
├── Assets/
│   ├── _Project/
│   │   ├── Art/
│   │   │   ├── Sprites/
│   │   │   │   ├── Atlases/
│   │   │   │   ├── Characters/
│   │   │   │   ├── Enemies/
│   │   │   │   ├── Environment/
│   │   │   │   └── UI/
│   │   │   ├── Animations/        # .anim clips + Animator Controllers
│   │   │   ├── Materials/
│   │   │   ├── Shaders/
│   │   │   ├── Tilemaps/          # Tile Palettes + Tile assets
│   │   │   └── VFX/               # Particle systems, VFX graphs
│   │   ├── Audio/
│   │   │   ├── Music/
│   │   │   ├── SFX/
│   │   │   └── Mixers/
│   │   ├── Data/                  # ScriptableObject *instances* (stats, upgrades, waves…)
│   │   ├── Fonts/
│   │   ├── Input/                 # .inputactions files
│   │   ├── Prefabs/
│   │   │   ├── Characters/
│   │   │   ├── Enemies/
│   │   │   ├── Pickups/
│   │   │   ├── Projectiles/
│   │   │   ├── UI/
│   │   │   └── Managers/
│   │   ├── Scenes/
│   │   │   ├── Bootstrap.unity    # first scene: loads managers
│   │   │   ├── MainMenu.unity
│   │   │   ├── Game.unity
│   │   │   └── _Sandbox/          # personal test scenes (never shipped)
│   │   ├── Scripts/
│   │   │   ├── Runtime/
│   │   │   │   ├── Core/          # Singletons, GameManager, Bootstrap, utilities
│   │   │   │   ├── Player/
│   │   │   │   ├── Enemies/
│   │   │   │   ├── Combat/
│   │   │   │   ├── UI/
│   │   │   │   ├── Audio/
│   │   │   │   └── Data/          # ScriptableObject *classes*
│   │   │   └── Editor/            # Custom inspectors, editor tools
│   │   └── Settings/              # URP assets, 2D Renderer, Volume profiles
│   ├── Plugins/                   # Third-party code (DOTween, etc.)
│   └── ThirdParty/                # Asset Store art/audio packs
├── Docs/                          # outside Assets/ so Unity doesn't import it
│   ├── Specs/
│   │   ├── Active/                # specs waiting for approval or being implemented
│   │   └── Archived/              # implemented specs, kept as a record
│   └── ...                        # GDD, design notes, TODO list
├── CLAUDE.md
└── README.md
```

---

## 3. Code Setup

- [ ] Add an **Assembly Definition** to `Scripts/Runtime`: `MyGame.Runtime`.
- [ ] Add an **Assembly Definition** to `Scripts/Editor`: `MyGame.Editor` (Editor platform only, references `MyGame.Runtime`).
- [ ] Pick the project namespace: `MyGame` (sub-namespaces per folder, e.g. `MyGame.Player`).

---

## 4. Scenes & Hierarchy

- [ ] Create the `Bootstrap`, `MainMenu` and `Game` scenes.
- [ ] Add the separators/groups to each scene (empty GameObjects, transform reset to `0,0,0`):

```
--- MANAGERS ---
    GameManager
    AudioManager
--- CAMERA ---
    Main Camera
    CinemachineCamera
--- ENVIRONMENT ---
    Grid
        Tilemap_Ground
        Tilemap_Walls
        Tilemap_Decoration
--- GAMEPLAY ---
    Player
    Spawners
    _Dynamic           # parent for runtime-spawned objects
--- UI ---
    Canvas_HUD
    Canvas_Menus
    EventSystem
--- LIGHTING ---
    Global Light 2D
```

---

## 5. 2D Settings

### Packages
- [ ] **Input System** (new): set Active Input Handling to *Input System Package*.
- [ ] **Cinemachine**: camera follow, confiner, screen shake.
- [ ] **2D Sprite / 2D Animation / 2D Tilemap Extras** (Rule Tiles!).
- [ ] **TextMeshPro** (bundled in UGUI in Unity 6).
- [ ] Optional: **DOTween** (tweens), **Addressables**.

### Sprites / Pixel Art
- [ ] Choose the project's **Pixels Per Unit (PPU)** (e.g. 16, 32 or 100).
- [ ] Create a sprite import **Preset** (Project Settings → Preset Manager) so every imported sprite gets the right settings.
  - Pixel art: Filter Mode = **Point (no filter)**, Compression = **None**.
- [ ] Create a **Sprite Atlas** in `Art/Sprites/Atlases`.
- [ ] Pixel art: add a **Pixel Perfect Camera** component to the camera.

### Sorting
- [ ] Create the **Sorting Layers**: `Background`, `Ground`, `Decoration`, `Characters`, `Projectiles`, `Foreground`, `UI`.
- [ ] Top-down games: Project Settings → Graphics → **Transparency Sort Axis = (0, 1, 0)**.

### Physics 2D
- [ ] Create the **Layers**: `Player`, `Enemy`, `PlayerProjectile`, `EnemyProjectile`, `Pickup`, `Wall`.
- [ ] Configure the **Layer Collision Matrix** (Project Settings → Physics 2D).

---

## 6. Version Control (Git)

- [ ] Project Settings → Editor → **Version Control: Visible Meta Files**.
- [ ] Project Settings → Editor → **Asset Serialization: Force Text**.
- [ ] Use the official Unity `.gitignore` (ignores `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.sln`).
- [ ] **Git LFS** for binaries: `*.png`, `*.psd`, `*.wav`, `*.mp3`, `*.ogg`, `*.fbx`, `*.aseprite`.
- [ ] Optional: configure **UnityYAMLMerge** (Smart Merge) for scene/prefab conflicts.

---

## 7. Project Settings

- [ ] Player Settings: Company Name, Product Name, Version, Icon.
- [ ] **Enter Play Mode Options**: disable Domain Reload for faster play mode.
- [ ] Quality: remove unused quality levels.
- [ ] Time: check Fixed Timestep (default 0.02 = 50Hz).
- [ ] Build Settings: add `Bootstrap` as scene index 0, then `MainMenu` and `Game`.
- [ ] Set the Game view to the target resolution/aspect ratio (e.g. 1920x1080, 16:9).

---

## 8. Documentation

- [ ] `README.md` at the repo root: Unity version, how to run, controls, folder overview.
- [ ] `Docs/` folder (outside `Assets/`) for GDD, design notes, and a TODO list.
- [ ] `Docs/Specs/Active/` (specs waiting for approval or being implemented) and `Docs/Specs/Archived/` (implemented specs, kept as a record).

---

## 9. Quick Start Checklist (TL;DR)

1. Create repo + `.gitignore` + Git LFS.
2. New project → Universal 2D template (LTS).
3. Visible Meta Files + Force Text.
4. Create the `_Project/` folder tree.
5. Install Input System, Cinemachine, 2D packages.
6. Define PPU, sprite import Preset, Sorting Layers, Physics Layers + collision matrix.
7. Create `Bootstrap`, `MainMenu`, `Game` scenes; add to Build Settings.
8. Add `.asmdef` files + project namespace.
9. Set up the hierarchy separators in each scene.
10. First commit: `chore: initial project structure`.
