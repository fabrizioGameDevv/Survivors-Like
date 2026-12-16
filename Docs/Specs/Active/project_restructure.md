# Spec: Project Restructure (align with ProjectSetup.md + RULES.md)

**Status:** Waiting for approval
**Unity:** 6000.3.9f1 (URP 2D)
**Scene:** `Assets/Scenes/SampleScene.unity` (only scene in Build Settings)

---

## 1. Goal

Move the existing project onto the structure in `ProjectSetup.md` and the rules in `RULES.md`. **Gameplay must not change**: every prefab, scene and ScriptableObject reference must survive. I'm not adding features and I'm not refactoring gameplay code here. RULES violations in the code are listed in §8 as follow-ups only.

---

## 2. Inspection results (current state)

| Area | Now | Target (ProjectSetup) |
|---|---|---|
| Git | **No repo**, no `.gitignore`, no LFS | Repo + Unity `.gitignore` + LFS |
| Root folder | `Arts/`, `Prefab/`, `Script/`, `ScriptableObjects/`, `Scenes/`, `Settings/`, `Specs/`, `_Recovery/`, loose `.inputactions`/`.asset` files | Everything under `Assets/_Project/` |
| Specs | `Assets/Specs/{Actives,Archived}` (inside Assets, so Unity imports them) | `Docs/Specs/{Active,Archived}` (outside Assets) |
| Code | 16 scripts, **no namespaces**, **no `.asmdef`** | `MyGame.Runtime` / `MyGame.Editor` asmdefs, `MyGame.<Feature>` namespaces |
| File = class | `Stat.cs` holds `UpgradeDataSO` (mismatch: SO assets can break) | `UpgradeDataSO.cs` |
| Scenes | `SampleScene`, plus `_Recovery/0.unity` (crash leftover) | `Bootstrap`, `MainMenu`, `Game` |
| Hierarchy groups | `--- Canvas`, `--- Managers`, `--- Tilemap (1)`, `--- Camera`, one unnamed `-----` | `--- MANAGERS/CAMERA/ENVIRONMENT/GAMEPLAY/UI/LIGHTING ---` |
| Sorting layers | `Default` only | `Background … UI` (7 layers) |
| Physics layers | Built-ins only | `Player, Enemy, PlayerProjectile, EnemyProjectile, Pickup, Wall` + matrix |
| Packages | Input System, Cinemachine 3, 2D Sprite/Animation/Tilemap Extras, UGUI already installed | OK, nothing to install |
| Editor settings | Force Text already set. Enter Play Mode Options on, but Domain Reload is still **on** | Domain Reload off |
| PPU | Characters/world tiles 8 PPU, Point filter. `walls/water/clouds` tilesets 100 PPU, Bilinear | One project PPU (8) |
| Hardcoded path | `ArenaMapConfigSO.tilesFolder` = `Assets/Arts/Cenario e Inimigos/tileset/Tiles` (code default and the value in `ArenaMap_Default.asset`) | Points to the new folder |

---

## 3. How assets get moved (safety)

- **Step 0: Git snapshot first.** `git init`, Unity `.gitignore`, `.gitattributes` with LFS for `*.png *.psd *.wav *.mp3 *.ogg *.fbx *.aseprite`, then the commit `chore: snapshot before restructure`. Any mistake can be rolled back.
- Moves are done through **MCP (`manage_asset` move)** when the Editor is connected, since that is `AssetDatabase.MoveAsset` and keeps GUIDs.
  Fallback, only if you OK it: move on disk **with Unity closed**, always moving `X` together with `X.meta` (GUID kept, file contents never edited).
- After the moves: open Unity, run `read_console`, open the scene and check that there are no missing scripts, sprites or prefabs.

---

## 4. Folder move map

| From | To |
|---|---|
| `Assets/Script/Player/*` | `Assets/_Project/Scripts/Runtime/Player/` |
| `Assets/Script/Enemy/*` | `Assets/_Project/Scripts/Runtime/Enemies/` |
| `Assets/Script/Weapons/*` | `Assets/_Project/Scripts/Runtime/Combat/` |
| `Assets/Script/Manager/StartEndGameManager.cs` | `Assets/_Project/Scripts/Runtime/Core/` |
| `Assets/Script/Manager/HUDManager.cs`, `UpgradeStatsManager.cs`, `Upgrades/UpgradeButtonUI.cs` | `Assets/_Project/Scripts/Runtime/UI/` (HUD + upgrade UI) — see Q4 |
| `Assets/Script/Map/ArenaMap.cs` | `Assets/_Project/Scripts/Runtime/Map/` (new feature folder) |
| `Assets/Script/ScriptableObjects/ArenaMapConfigSO.cs`, `Stat.cs` → `UpgradeDataSO.cs` | `Assets/_Project/Scripts/Runtime/Data/` |
| `Assets/Script/Editor/*` | `Assets/_Project/Scripts/Editor/` |
| `Assets/Script/General/` (empty) | deleted |
| `Assets/ScriptableObjects/{Damage,Life,Speed,Xp}.asset` | `Assets/_Project/Data/Upgrades/SO_Upgrade_{Damage,Life,Speed,Xp}.asset` |
| `Assets/ScriptableObjects/Map/ArenaMap_Default.asset` | `Assets/_Project/Data/Map/SO_ArenaMap_Default.asset` |
| `Assets/Prefab/Enemy/*` | `Assets/_Project/Prefabs/Enemies/` (`Enemy_Capsule`, `Enemy_Square`, `Enemy_Triangle`) |
| `Assets/Prefab/Weapons/Projectile.prefab` | `Assets/_Project/Prefabs/Projectiles/Projectile_Basic.prefab` |
| `Assets/Prefab/LevelUpStats/ButtonStat.prefab` | `Assets/_Project/Prefabs/UI/UpgradeButton.prefab` |
| `Assets/Scenes/SampleScene.unity` | `Assets/_Project/Scenes/Game.unity` |
| `Assets/_Recovery/` | deleted after you confirm (crash leftover from Nov 12) |
| `Assets/Settings/*`, `DefaultVolumeProfile.asset` | `Assets/_Project/Settings/` (URP keeps references by GUID) |
| `Assets/UniversalRenderPipelineGlobalSettings.asset` | stays at `Assets/` root (Unity expects it there) |
| `Assets/PlayerInput.inputactions` | `Assets/_Project/Input/` |
| `Assets/InputSystem_Actions.inputactions` | deleted if unused, otherwise `_Project/Input/` (I'll check references first) |
| `Assets/Arts/Icons/*` | `Assets/_Project/Art/Sprites/UI/` |
| `Assets/Arts/Cenario e Inimigos/` | see Q2: `Assets/ThirdParty/<PackName>/` **or** split into `_Project/Art/Sprites/{Characters,Enemies,Environment}` + `_Project/Art/Tilemaps/` |
| `Assets/Specs/Archived/arena_scenario.md` | `Docs/Specs/Archived/` (then `Assets/Specs/` deleted) |

Empty target folders from ProjectSetup §2 (Audio, Fonts, Materials, Shaders, VFX, Animations, Atlases, Pickups, Managers, `_Sandbox`, `Plugins/`) are created too. Note: Unity doesn't keep empty folders in Git, so they get a `.gitkeep`.

---

## 5. C# Architecture changes (no logic changes)

- `Assets/_Project/Scripts/Runtime/MyGame.Runtime.asmdef`: references `Unity.InputSystem`, `Unity.Cinemachine`, `UnityEngine.UI` (+ TMP/Tilemap if the compiler asks).
- `Assets/_Project/Scripts/Editor/MyGame.Editor.asmdef`: Editor only, references `MyGame.Runtime`.
- Namespaces wrap each file:
  `MyGame.Player`, `MyGame.Enemies`, `MyGame.Combat`, `MyGame.Core`, `MyGame.UI`, `MyGame.Map`, `MyGame.Data`, `MyGame.Editor`.
  Components in scenes/prefabs are linked by script GUID, so adding namespaces and asmdefs **does not break references** as long as class names stay the same. (Class names stay. `StatType` / `UpgradeDataSO` only move file.)
- `ArenaMapConfigSO.tilesFolder` default → the new Tiles path. The value inside `SO_ArenaMap_Default` is changed via MCP/Inspector (not YAML).
- After compiling: `read_console` must have 0 errors.

---

## 6. Scene Plan (MCP)

**Game.unity** (ex-SampleScene). Re-parent only, no component/value changes:

```
--- MANAGERS ---      StartEndGameManager, UpgradeStatsManager, HUDManager
--- CAMERA ---        Main Camera, CinemachineCamera
--- ENVIRONMENT ---   Grid (Ground + existing generated tilemaps)
--- GAMEPLAY ---      Player, Spawners (SpawnManager object), _Dynamic (new, empty)
--- UI ---            Canvas + EventSystem
--- LIGHTING ---      Global Light 2D
```
Old separators are renamed/removed. `Tilemap_*` names from ProjectSetup are **not** forced: the arena generator expects its own layer names (see arena spec).

**Bootstrap.unity** / **MainMenu.unity**: new, with the empty group skeleton only (no managers moved yet: moving singletons to Bootstrap with `DontDestroyOnLoad` is a gameplay change, so it gets its own spec).
**Build Settings:** `Bootstrap` (0), `MainMenu` (1), `Game` (2). See Q5: until Bootstrap/MainMenu do something, pressing Play from index 0 shows an empty scene.

**Project settings (via MCP/Editor, not YAML):**
- Sorting layers: `Background, Ground, Decoration, Characters, Projectiles, Foreground, UI`. **No renderer is reassigned now** (everything stays on `Default`, so nothing changes visually).
- Physics layers: `Player, Enemy, PlayerProjectile, EnemyProjectile, Pickup, Wall` + collision matrix. **Objects are not reassigned now** (they use tags today; changing layers could change collisions).
- Transparency Sort Axis (0,1,0). Visible Meta Files. Domain Reload off: safe, since the only statics are `Instance` singletons that are reassigned in `Awake`.

---

## 7. Docs

- `README.md`: Unity version, how to run, controls, folder overview.
- `Docs/` with `Specs/Active`, `Specs/Archived`, and an empty `TODO.md`.
- Update my two memory notes (SO in `Assets/ScriptableObjects`, specs in `Assets/Specs`) to the new paths, since this spec replaces them.

---

## 8. Out of scope (follow-up specs)

- `GameObject.FindGameObjectWithTag` / `FindGameObjectsWithTag` in EnemyBehavior, EnemyStats, HUDManager, UpgradeStatsManager, BasicProjectile → serialized refs / events.
- Object pooling for enemies and projectiles (CLAUDE.md requires it).
- Assigning sorting/physics layers to objects.
- Renaming the pack's sprites to `SPR_` (700+ files; only if Q2 = "ours").
- Fixing the 100-PPU tilesets.

---

## 9. Open questions

1. **Git:** OK to `git init` + LFS + snapshot commit before anything moves?
2. **"Cenario e Inimigos" art:** is it a downloaded pack (→ `ThirdParty/`, untouched, per RULES §1) or art made for this game (→ `_Project/Art/`)?
3. **Unity:** will you open the Editor so I can move things via MCP (preferred)? Or do you OK moving files + `.meta` on disk with Unity closed?
4. Upgrade logic (`UpgradeStatsManager`): `UI/`, or its own `Upgrades/` folder (`MyGame.Upgrades`)?
5. Build index 0 = `Bootstrap` now (empty), or keep `Game` first until the Bootstrap spec is done?
6. Delete `_Recovery/0.unity`?
