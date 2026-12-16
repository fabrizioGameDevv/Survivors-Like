# Spec: Arena Scenario (Survivors-like map)

**Status:** Approved (2026-12-16). SO path changed to Assets/ScriptableObjects/Map
**Scene:** `Assets/Scenes/SampleScene.unity`
**Unity:** 6000.3.9f1 (URP 2D)

---

## 1. Goal

Build a bounded arena for the survivors-like gameplay with the existing `world-tileset`. It has:

- an open, walkable ground area with the player spawning in the middle;
- visual variety (grass tufts, pebbles, ground patches) so movement reads clearly;
- solid obstacles (plateaus and mounds) that block the player and break up the space;
- a visible hedge border, and invisible walls that keep the player inside;
- an outer margin painted outside the border, so the camera never shows empty space.

The map is **generated in the Editor** from a ScriptableObject plus a seed, then saved in the scene. It is **not** generated at runtime. It costs nothing at runtime, it's repeatable (same seed gives the same map), and you can still touch it up by hand with the Tile Palette after generating.

---

## 2. What already exists (inspection results)

| Item | Current state | Use in this spec |
|---|---|---|
| `Grid` (root) | `Grid`, cellSize (1,1,0), pos (0,0,0) | Kept. Becomes the map root |
| `Grid/Tilemap` | `Tilemap` + `TilemapRenderer` (Chunk), **empty**, sorting Default/0 | Reused and renamed to `Ground` |
| `--- Tilemap -------------------- (1)` | Separator | Kept as is |
| `world-tileset.png` | 288×192 px, **8 PPU**, Point filter, sliced 8×8, so **1 tile = 1 unit**. 698 sprites | The only tileset used |
| `tileset/Tiles/world-tileset_N.asset` | 698 `Tile` assets, colliderType = Sprite | Referenced by the generator |
| `tileset/TilePallete/world.prefab` | Palette with all 698 tiles | Not changed. Still used for manual touch-ups |
| `walls/water/clouds-tileset.png` | 100 PPU, Bilinear (different pixel density) | **Not used** (scale mismatch) |
| `Player` | pos (0,0), scale 0.5, sprite PPU 8, Dynamic RB (gravity 0), solid `BoxCollider2D`, child `EnemySpawns/NormalSpawn` | Spawns in the arena center. Collides with obstacles and walls |
| `Main Camera` + `CinemachineCamera` | Orthographic size 7 (about 25×14 units visible at 16:9), PositionComposer | No change. The outer margin covers the view |
| Sorting layers | Only `Default` | Map uses `Default` with negative orders (no new layers) |
| Physics layers | Default, TransparentFX, Ignore Raycast, Water, UI | Map colliders stay on `Default` |
| Existing SOs | `Assets/ScriptableObjects/*.asset`, class in `Assets/Script/ScriptableObjects/` | Same pattern for the new SO class |

### Tileset map (sheet coordinates: col, row from the top-left of `world-tileset.png`)

| Role | Sheet cells | Tile assets |
|---|---|---|
| Base ground (solid color) | (2,18) | `world-tileset_557` |
| Grass tufts | row 3 cols 0–12, row 4 cols 0–12 | `_101`…`_113`, `_136`…`_148` |
| Pebbles (gray) | row 5 cols 0–12, row 6 cols 0–12 | `_171`…`_183`, `_206`…`_218` |
| Small rocks | (26,18) (27,18) (26,19) | `_570`, `_571`, `_594` |
| Hedge border (ring) | block cols 0–4, rows 16–20 | TL `_500`, T `_502`, TR `_504`, L `_555`, R `_559`, BL `_598`, B `_600`, BR `_602` |
| Ground patch: dirt ring | rect x10 y16 w3 h3 | stamp |
| Ground patch: dark grass | rect x10 y19 w3 h3 | stamp |
| Obstacle: pale plateau | rect x13 y0 w8 h8 | stamp |
| Obstacle: pale plateau + shadow | rect x21 y0 w8 h9 | stamp |
| Obstacle: green plateau | rect x21 y10 w8 h8 | stamp |
| Obstacle: pale mound | rect x13 y19 w5 h5 | stamp |
| Obstacle: green mound | rect x18 y19 w5 h5 | stamp |

A **stamp** is a rectangle of the sheet copied as-is onto the map. Transparent cells in the rectangle are skipped.

---

## 3. C# architecture

### 3.1 `Assets/Script/ScriptableObjects/ArenaMapConfigSO.cs` (runtime)

```csharp
[CreateAssetMenu(fileName = "ArenaMapConfig", menuName = "Map/Arena Map Config")]
public class ArenaMapConfigSO : ScriptableObject
{
    [Header("Layout")]
    public Vector2Int arenaSize = new Vector2Int(80, 80); // playable cells, centered at (0,0)
    public int outerMargin = 16;                          // cells painted outside the border
    public int seed = 12345;

    [Header("Source sheet")]
    public Texture2D sourceSheet;       // world-tileset.png
    public string tilesFolder;          // "Assets/Arts/Cenario e Inimigos/tileset/Tiles"
    public int cellPixelSize = 8;

    [Header("Ground")]
    public TileBase baseGroundTile;

    [Header("Decoration")]
    public WeightedTile[] decorationTiles;
    [Range(0f, 1f)] public float decorationDensity = 0.06f;      // inside the arena
    [Range(0f, 1f)] public float outerDecorationDensity = 0.30f; // in the outer margin

    [Header("Border")]
    public BorderTileSet border;

    [Header("Ground patches (walkable)")]
    public SheetStamp[] groundPatches;
    public int groundPatchCount = 14;

    [Header("Obstacles (solid)")]
    public SheetStamp[] obstacles;
    public int obstacleCount = 12;
    public int spawnSafeRadius = 10;     // no obstacle within this many cells of (0,0)
    public int obstacleMinSpacing = 4;   // free cells between obstacle rects
    public int edgePadding = 3;          // free cells between obstacles and the border
}

[System.Serializable] public struct WeightedTile { public TileBase tile; public float weight; }

[System.Serializable] public class BorderTileSet
{
    public TileBase topLeft, top, topRight, left, right, bottomLeft, bottom, bottomRight;
}

[System.Serializable] public class SheetStamp
{
    public string name;
    public RectInt sheetRect;   // col,row from top-left of sourceSheet; w,h in cells
    public float weight = 1f;
}
```

### 3.2 `Assets/Script/Map/ArenaMap.cs` (runtime MonoBehaviour, on `Grid`)

Holds the references the generator needs and shows the arena in the Scene view. It has no `Update`.

```csharp
public class ArenaMap : MonoBehaviour
{
    public ArenaMapConfigSO config;
    public Tilemap ground, groundDetail, decoration, obstacles, border;
    public BoxCollider2D[] walls = new BoxCollider2D[4]; // N, S, E, W on Grid/ArenaWalls

    public RectInt PlayableCells { get; }   // computed from config.arenaSize, centered at 0
    public Bounds PlayableBounds { get; }   // same thing in world units
    void OnDrawGizmosSelected();            // draws the playable rect and the spawn safe radius
}
```

`PlayableBounds` is there so a future spawn or wave system can clamp spawn points to the arena. Nothing reads it yet.

### 3.3 `Assets/Script/Editor/ArenaMapGenerator.cs` (Editor only, static)

- `Generate(ArenaMap map)`: runs the full pipeline below, wrapped in `Undo.RegisterCompleteObjectUndo` for every tilemap and wall, then calls `EditorSceneManager.MarkSceneDirty`.
- `Clear(ArenaMap map)`: `ClearAllTiles()` on all 5 tilemaps (with Undo).
- `BuildSheetLookup(config)`: loads every `Tile` in `tilesFolder` (`AssetDatabase.FindAssets("t:Tile")`) and maps each one to a sheet cell from its sprite's rect, using `col = rect.x / 8` and `row = (texH - rect.y - rect.height) / 8`. Stamps are resolved through this lookup, so they don't depend on the palette's layout.

**Generation pipeline** (uses `System.Random(config.seed)`; cell coordinates with the arena centered at 0):

1. **Clear** all 5 tilemaps.
2. **Ground**: fill `ground` with `baseGroundTile` over the arena plus the border plus `outerMargin` on every side, using `SetTilesBlock`.
3. **Border**: paint the 1-cell ring just outside `PlayableCells` on `border` (corners plus repeated edges).
4. **Obstacles**: for `i < obstacleCount`, pick a weighted stamp and a random position. Try up to 200 times per obstacle. Reject a position when:
   - the stamp's rect leaves `PlayableCells` shrunk by `edgePadding`, or
   - it overlaps the circle of `spawnSafeRadius` around (0,0), or
   - it comes within `obstacleMinSpacing` of an obstacle already placed.

   Accepted stamps go onto `obstacles` and their cells are marked "occupied".
5. **Ground patches**: same as step 4 but onto `groundDetail`. The only rules are "inside the arena" and "doesn't overlap obstacles or other patches". Patches mark their cells "occupied" too.
6. **Decoration**: for every cell that isn't occupied, roll `decorationDensity` inside the arena, or `outerDecorationDensity` in the outer margin. On a hit, place a weighted random `decorationTiles` entry on `decoration`.
7. **Walls**: size and position the 4 `BoxCollider2D` on `Grid/ArenaWalls` as 1-unit-thick slabs that cover the border ring exactly. Their offsets and sizes are derived from `PlayableBounds`.
8. Call `CompressBounds()` on all tilemaps and log a summary (`Arena 80x80 | obstacles 12/12 | patches 14/14 | deco N`). If fewer obstacles or patches fit than requested, log a **warning**.

### 3.4 `Assets/Script/Editor/ArenaMapEditor.cs` (CustomEditor for `ArenaMap`)

Draws the default inspector plus 3 buttons:
- **Generate**: calls `ArenaMapGenerator.Generate`.
- **Randomize Seed + Generate**: sets a new seed on the SO (with Undo and `SetDirty`), then generates.
- **Clear**.

No events or interfaces are needed. The feature is self-contained and the existing scripts are not changed.

---

## 4. Scene plan (MCP)

All changes go through `unity-mcp` tools. I won't edit any YAML by hand.

### 4.1 Scripts (create, then wait for compile and check `read_console` = 0 errors)
1. `Assets/Script/ScriptableObjects/ArenaMapConfigSO.cs`
2. `Assets/Script/Map/ArenaMap.cs` (new folder `Map`)
3. `Assets/Script/Editor/ArenaMapGenerator.cs` (new folder `Editor`)
4. `Assets/Script/Editor/ArenaMapEditor.cs`

### 4.2 ScriptableObject asset: `Assets/ScriptableObjects/Map/ArenaMap_Default.asset`
(user decision: keep the existing SO folder)

| Field | Value |
|---|---|
| arenaSize | (80, 80) |
| outerMargin | 16 |
| seed | 12345 |
| sourceSheet | `Assets/Arts/Cenario e Inimigos/tileset/world-tileset.png` |
| tilesFolder | `Assets/Arts/Cenario e Inimigos/tileset/Tiles` |
| cellPixelSize | 8 |
| baseGroundTile | `world-tileset_557` |
| decorationTiles | `_101`–`_113` and `_136`–`_148` weight **1.0** · `_171`–`_183` and `_206`–`_218` weight **0.4** · `_570`, `_571`, `_594` weight **0.3** (55 entries) |
| decorationDensity | 0.06 |
| outerDecorationDensity | 0.30 |
| border | TL `_500` · T `_502` · TR `_504` · L `_555` · R `_559` · BL `_598` · B `_600` · BR `_602` |
| groundPatches | DarkGrass (10,19,3,3) w1 · MoundPale (13,19,5,5) w1 · MoundGreen (18,19,5,5) w1 *(changed during implementation, see §8)* |
| groundPatchCount | 14 |
| obstacles | PlateauPale (13,0,8,8) w1 · PlateauPaleShadow (21,0,8,9) w1 · PlateauGreen (21,10,8,8) w1 |
| obstacleCount | 8 *(changed during implementation, see §8)* |
| spawnSafeRadius | 10 |
| obstacleMinSpacing | 4 |
| edgePadding | 3 |

### 4.3 Hierarchy under `Grid`

| GameObject | Action | Components and Inspector values |
|---|---|---|
| `Grid` | modify | + `ArenaMap` (config = `ArenaMap_Default`, tilemap and wall references wired as below) |
| `Grid/Ground` | **rename** from `Tilemap` | `TilemapRenderer`: sortingLayer Default, **order -10** |
| `Grid/GroundDetail` | create | `Tilemap`, `TilemapRenderer` order **-9** |
| `Grid/Decoration` | create | `Tilemap`, `TilemapRenderer` order **-8** |
| `Grid/Obstacles` | create | `Tilemap`, `TilemapRenderer` order **-5**; `Rigidbody2D` bodyType **Static**; `TilemapCollider2D` compositeOperation **Merge**; `CompositeCollider2D` geometryType **Polygons**, generationType Synchronous |
| `Grid/Border` | create | `Tilemap`, `TilemapRenderer` order **-4** (visual only, no collider) |
| `Grid/ArenaWalls` | create | `Rigidbody2D` bodyType **Static**; 4× `BoxCollider2D` (size and offset set by the generator) |

The Player (order 0) draws above every map layer.

### 4.4 Generate and verify
1. Call `ArenaMapGenerator.Generate` once through `execute_code`. This runs the same code path as the inspector button.
2. `read_console`: no errors. The summary line shows obstacles 12/12.
3. Take a Scene view screenshot of the whole arena and a Game view screenshot at the player's spawn.
4. Enter Play mode and check that the player is stopped by an obstacle and by the border wall, then exit Play mode.
5. Save the scene.

---

## 5. Acceptance criteria

- [ ] An 80×80 playable arena centered at (0,0), with a hedge ring around it and a 16-cell decorated margin outside.
- [ ] No obstacle within 10 cells of the player's spawn.
- [ ] The player can't pass through obstacles or leave the arena.
- [ ] At the arena edge, the camera never shows empty (unpainted) space.
- [ ] Generating twice with the same seed gives an identical map. A different seed gives a different layout.
- [ ] The Tile Palette can still be used to edit any layer by hand after generating.
- [ ] 0 console errors. No existing script is changed.

---

## 6. Known limitations (out of scope, possible follow-up specs)

1. **Enemies ignore the map's colliders.** `EnemyBehavior` moves with `transform.position = MoveTowards(...)` and uses a trigger collider, so enemies pass through plateaus and walls. Fixing this needs a Rigidbody2D-based enemy movement change, which is a separate spec.
2. **Enemy spawns can fall inside obstacles or outside the arena.** `EnemySpawns` is a child of the Player, and there's no `SpawnManager` in the scene right now. A later spawn/wave spec can use `ArenaMap.PlayableBounds` to clamp spawn points.
3. **Pixel density:** the Player uses 8 PPU at scale 0.5, so its pixels are half the size of the tile pixels. This is only cosmetic and isn't touched here.
4. Diagonal path tiles (sheet rows 7–15), stone-border patches, and the 100-PPU tilesets (walls, water, clouds) aren't used in this version.

---

## 7. Open questions

- **Q1. Data asset location:** resolved. `Assets/ScriptableObjects/Map/`.
- **Q2. Arena size:** resolved. 80×80.
- **Q3. Bounded or infinite:** resolved. Bounded arena.

---

## 8. Implementation notes (2026-12-16)

- **Config change after the first render:** the mounds turned out to be faint outlines almost the same color as the ground. As solid obstacles they would have been near-invisible walls, so they moved to `groundPatches` (walkable). `DirtRing` rendered as a hard-edged square and was removed. Obstacles are now only the 3 plateaus, with `obstacleCount` = 8.
- **Result (seed 12345):** obstacles 8/8, patches 14/14, about 2,200 decoration tiles. The obstacle collider has 8 merged paths.
- **Collision check** (BoxCast with the player's collider size from (0,0)): walls hit at about 39.8 units in every direction. The nearest obstacle is 11.2 units away, outside `spawnSafeRadius` = 10.
- Changing an SO value means pressing **Generate** on `Grid` again. Hand-painted tiles are wiped on regenerate.
