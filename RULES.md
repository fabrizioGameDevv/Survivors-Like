# Unity 2D – Project Rules

Rules I follow while working on a Unity 2D project.
For the first setup of a project, see [ProjectSetup.md](ProjectSetup.md).

---

## 1. Folders & Assets

- **Everything I create goes inside `_Project/`.** Third-party code goes in `Plugins/`, Asset Store packs in `ThirdParty/`.
- **Never edit Asset Store packs in place.** Copy what you need into `_Project` and edit that copy.
- **Organize by type at the top, by feature inside.** If the project grows a lot, switch to feature folders (`_Project/Features/Player/{Scripts,Prefabs,Art}`).
- **No empty "Misc" or "New Folder"** folders. If something has no home, the structure needs a new folder.
- `Editor/` folders only hold editor code. It is stripped from builds.
- **Avoid `Resources/`.** Everything inside it ships in the build and loads by string. Prefer serialized references or Addressables.

---

## 2. Naming Conventions

| Thing              | Convention                       | Example                         |
|--------------------|----------------------------------|---------------------------------|
| Folders            | PascalCase                       | `Enemies`, `Sprites`            |
| Scripts / classes  | PascalCase = file name           | `EnemyFollowPlayer.cs`          |
| Prefabs            | PascalCase (optional `P_`)       | `Enemy_Slime`, `P_Enemy_Slime`  |
| Sprites            | `SPR_` / `T_` + name             | `SPR_Player_Idle_01`            |
| Animations         | `ANIM_Object_Action`             | `ANIM_Player_Run`               |
| Animator Controller| `AC_Object`                      | `AC_Player`                     |
| Materials          | `M_Name`                         | `M_SpriteLit_Flash`             |
| Audio              | `SFX_` / `MUS_`                  | `SFX_Hit_01`, `MUS_MainTheme`   |
| ScriptableObjects  | `SO_Type_Name` / `Data_`         | `SO_Upgrade_Speed`              |
| Scenes             | PascalCase                       | `MainMenu`, `Level01`           |

---

## 3. Code Style (C#)

- `PascalCase` for classes, methods, properties, public fields.
- `_camelCase` for private fields: `private float _moveSpeed;`
- Use `[SerializeField] private` instead of `public` fields for Inspector values.
- One `MonoBehaviour` per file, file name = class name.
- Every script uses the project namespace: `namespace MyGame.Player { ... }`.
- Use `[Tooltip("...")]` and `[Header("...")]` so the Inspector explains itself.

---

## 4. Code Organization

- **Single responsibility**: `PlayerMovement`, `PlayerHealth`, `PlayerShooting` instead of one giant `Player.cs`.
- **ScriptableObjects for data**: stats, upgrades, enemy configs, wave definitions. Designers tweak assets, not code.
- **Use singletons sparingly**: only for true global managers (GameManager, AudioManager). Put them in the `Bootstrap` scene with `DontDestroyOnLoad`.
- **Events over direct references**: use C# `event Action` / `UnityEvent` (or ScriptableObject event channels) so UI listens to the player instead of the player calling UI.
- **Cache components** in `Awake()` (`GetComponent` once, not in `Update`).
- **Physics in `FixedUpdate`**, input reading in `Update` (or Input System callbacks).
- **Object pooling** for anything spawned often (bullets, enemies, damage numbers). Use `UnityEngine.Pool.ObjectPool<T>`.
- Avoid `Find`, `FindObjectOfType`, and string tags in gameplay code.
- **Reset statics manually** (Domain Reload is disabled, so static values survive between play sessions).

---

## 5. Scenes & Prefabs

- Prefer **prefabs for everything** in a scene, so edits propagate everywhere.
- Use **Prefab Variants** for enemy types that share a base.
- Parent runtime-spawned objects under `_Dynamic`.
- Keep scenes small; use **additive scene loading** for big levels.

---

## 6. 2D

- **Never mix PPU values.** Every sprite uses the project PPU.
- Move with `Rigidbody2D` (`linearVelocity` / `MovePosition`), not `transform.position`, when using physics.
- Set Rigidbody2D **Interpolate** on the player to avoid jitter.
- Top-down games: if not using the Transparency Sort Axis, use a Sorting Group with the pivot at the feet.
- Put sprites in **Sprite Atlases** to reduce draw calls.

---

## 7. Version Control (Git)

- **Always commit `.meta` files** together with their asset.
- Avoid two people editing the same scene: split work into prefabs/additive scenes.
- Commit messages: Conventional Commits (`feat:`, `fix:`, `refactor:`, `chore:`, `art:`).
