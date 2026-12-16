using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using MyGame.Data;
using MyGame.Map;

namespace MyGame.Editor
{
    // Editor-time generator: paints the ArenaMap tilemaps from its ArenaMapConfigSO and seed.
    public static class ArenaMapGenerator
    {
        private const int MaxPlacementAttempts = 200;

        public static void Generate(ArenaMap map)
        {
            ArenaMapConfigSO cfg = map.config;
            if (!Validate(map)) return;

            Tilemap[] layers = Layers(map);
            Undo.RegisterCompleteObjectUndo(layers, "Generate Arena Map");
            foreach (BoxCollider2D wall in map.walls) Undo.RecordObject(wall, "Generate Arena Map");

            foreach (Tilemap tm in layers) tm.ClearAllTiles();

            Dictionary<Vector2Int, TileBase> sheet = BuildSheetLookup(cfg);
            var rng = new System.Random(cfg.seed);
            RectInt play = map.PlayableCells;
            int outer = cfg.outerMargin + 1; // border ring + margin
            RectInt full = new RectInt(play.xMin - outer, play.yMin - outer, play.width + outer * 2, play.height + outer * 2);
            var occupied = new HashSet<Vector2Int>();

            // 1. Ground
            PaintGround(map.ground, full, cfg.baseGroundTile);

            // 2. Border ring
            PaintBorder(map.border, play, cfg.border);

            // 3. Obstacles
            var obstacleRects = new List<RectInt>();
            int obstaclesPlaced = PlaceStamps(map.obstacles, cfg.obstacles, cfg.obstacleCount, play, sheet, rng, occupied, obstacleRects,
                rect => IsValidObstacleRect(rect, play, cfg, obstacleRects));

            // 4. Ground patches
            var patchRects = new List<RectInt>();
            int patchesPlaced = PlaceStamps(map.groundDetail, cfg.groundPatches, cfg.groundPatchCount, play, sheet, rng, occupied, patchRects,
                rect => IsInside(rect, play) && !Overlaps(rect, obstacleRects, 0) && !Overlaps(rect, patchRects, 0));

            // 5. Decoration
            int decoCount = PaintDecoration(map.decoration, full, play, cfg, rng, occupied);

            // 6. Walls
            PlaceWalls(map, play);

            foreach (Tilemap tm in layers)
            {
                tm.CompressBounds();
                EditorUtility.SetDirty(tm);
            }
            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);

            string summary = $"[ArenaMapGenerator] Arena {play.width}x{play.height} | seed {cfg.seed} | obstacles {obstaclesPlaced}/{cfg.obstacleCount} | patches {patchesPlaced}/{cfg.groundPatchCount} | deco {decoCount}";
            if (obstaclesPlaced < cfg.obstacleCount || patchesPlaced < cfg.groundPatchCount)
                Debug.LogWarning(summary + " (not every stamp fit, try another seed or fewer stamps)");
            else
                Debug.Log(summary);
        }

        public static void Clear(ArenaMap map)
        {
            Tilemap[] layers = Layers(map);
            if (System.Array.Exists(layers, t => t == null))
            {
                Debug.LogError("[ArenaMapGenerator] Missing tilemap references on ArenaMap.");
                return;
            }
            Undo.RegisterCompleteObjectUndo(layers, "Clear Arena Map");
            foreach (Tilemap tm in layers)
            {
                tm.ClearAllTiles();
                EditorUtility.SetDirty(tm);
            }
            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
        }

        // ---------------------------------------------------------------- setup

        private static Tilemap[] Layers(ArenaMap map) =>
            new[] { map.ground, map.groundDetail, map.decoration, map.obstacles, map.border };

        private static bool Validate(ArenaMap map)
        {
            ArenaMapConfigSO cfg = map.config;
            string error = null;
            if (cfg == null) error = "ArenaMap has no config.";
            else if (System.Array.Exists(Layers(map), t => t == null)) error = "Missing tilemap references on ArenaMap.";
            else if (map.walls == null || map.walls.Length != 4 || System.Array.Exists(map.walls, w => w == null)) error = "ArenaMap needs 4 wall colliders.";
            else if (cfg.sourceSheet == null) error = "Config has no source sheet.";
            else if (cfg.baseGroundTile == null) error = "Config has no base ground tile.";

            if (error != null) Debug.LogError("[ArenaMapGenerator] " + error);
            return error == null;
        }

        // Maps sheet cells (col, row from the top-left) to the Tile assets in tilesFolder.
        private static Dictionary<Vector2Int, TileBase> BuildSheetLookup(ArenaMapConfigSO cfg)
        {
            var lookup = new Dictionary<Vector2Int, TileBase>();
            int texH = cfg.sourceSheet.height;
            int px = cfg.cellPixelSize;

            foreach (string guid in AssetDatabase.FindAssets("t:Tile", new[] { cfg.tilesFolder }))
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(AssetDatabase.GUIDToAssetPath(guid));
                if (tile == null || tile.sprite == null || tile.sprite.texture != cfg.sourceSheet) continue;

                Rect r = tile.sprite.rect;
                var cell = new Vector2Int((int)r.x / px, (texH - (int)r.y - (int)r.height) / px);
                lookup[cell] = tile;
            }
            return lookup;
        }

        // ---------------------------------------------------------------- painting

        private static void PaintGround(Tilemap tm, RectInt area, TileBase tile)
        {
            var bounds = new BoundsInt(area.xMin, area.yMin, 0, area.width, area.height, 1);
            var tiles = new TileBase[area.width * area.height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = tile;
            tm.SetTilesBlock(bounds, tiles);
        }

        private static void PaintBorder(Tilemap tm, RectInt play, BorderTileSet b)
        {
            int left = play.xMin - 1, right = play.xMax, bottom = play.yMin - 1, top = play.yMax;

            for (int x = play.xMin; x < play.xMax; x++)
            {
                tm.SetTile(new Vector3Int(x, top, 0), b.top);
                tm.SetTile(new Vector3Int(x, bottom, 0), b.bottom);
            }
            for (int y = play.yMin; y < play.yMax; y++)
            {
                tm.SetTile(new Vector3Int(left, y, 0), b.left);
                tm.SetTile(new Vector3Int(right, y, 0), b.right);
            }
            tm.SetTile(new Vector3Int(left, top, 0), b.topLeft);
            tm.SetTile(new Vector3Int(right, top, 0), b.topRight);
            tm.SetTile(new Vector3Int(left, bottom, 0), b.bottomLeft);
            tm.SetTile(new Vector3Int(right, bottom, 0), b.bottomRight);
        }

        // Candidate origins are sampled so the stamp fits inside searchArea; isValid applies the remaining rules.
        private static int PlaceStamps(Tilemap tm, SheetStamp[] stamps, int count, RectInt searchArea, Dictionary<Vector2Int, TileBase> sheet,
            System.Random rng, HashSet<Vector2Int> occupied, List<RectInt> placedRects, System.Func<RectInt, bool> isValid)
        {
            if (stamps == null || stamps.Length == 0 || count <= 0) return 0;

            int placed = 0;
            for (int i = 0; i < count; i++)
            {
                SheetStamp stamp = PickWeighted(stamps, s => s.weight, rng);
                Vector2Int size = stamp.sheetRect.size;
                int maxX = searchArea.xMax - size.x, maxY = searchArea.yMax - size.y;
                if (maxX < searchArea.xMin || maxY < searchArea.yMin) continue; // stamp bigger than the arena

                for (int attempt = 0; attempt < MaxPlacementAttempts; attempt++)
                {
                    var origin = new Vector2Int(rng.Next(searchArea.xMin, maxX + 1), rng.Next(searchArea.yMin, maxY + 1));
                    var rect = new RectInt(origin, size);
                    if (!isValid(rect)) continue;

                    PaintStamp(tm, stamp, rect.position, sheet, occupied);
                    placedRects.Add(rect);
                    placed++;
                    break;
                }
            }
            return placed;
        }

        private static void PaintStamp(Tilemap tm, SheetStamp stamp, Vector2Int origin, Dictionary<Vector2Int, TileBase> sheet, HashSet<Vector2Int> occupied)
        {
            RectInt src = stamp.sheetRect;
            for (int r = 0; r < src.height; r++)
            {
                for (int c = 0; c < src.width; c++)
                {
                    if (!sheet.TryGetValue(new Vector2Int(src.x + c, src.y + r), out TileBase tile)) continue; // transparent cell
                    // Sheet rows go down, map rows go up.
                    var cell = new Vector2Int(origin.x + c, origin.y + (src.height - 1 - r));
                    tm.SetTile((Vector3Int)cell, tile);
                    occupied.Add(cell);
                }
            }
        }

        private static int PaintDecoration(Tilemap tm, RectInt full, RectInt play, ArenaMapConfigSO cfg, System.Random rng, HashSet<Vector2Int> occupied)
        {
            if (cfg.decorationTiles == null || cfg.decorationTiles.Length == 0) return 0;

            var ring = new RectInt(play.xMin - 1, play.yMin - 1, play.width + 2, play.height + 2);
            var positions = new List<Vector3Int>();
            var tiles = new List<TileBase>();

            for (int y = full.yMin; y < full.yMax; y++)
            {
                for (int x = full.xMin; x < full.xMax; x++)
                {
                    var cell = new Vector2Int(x, y);
                    bool inside = play.Contains(cell);
                    if (!inside && ring.Contains(cell)) continue; // border ring cell
                    if (occupied.Contains(cell)) continue;

                    float density = inside ? cfg.decorationDensity : cfg.outerDecorationDensity;
                    if (rng.NextDouble() >= density) continue;

                    positions.Add(new Vector3Int(x, y, 0));
                    tiles.Add(PickWeighted(cfg.decorationTiles, t => t.weight, rng).tile);
                }
            }
            tm.SetTiles(positions.ToArray(), tiles.ToArray());
            return positions.Count;
        }

        private static void PlaceWalls(ArenaMap map, RectInt play)
        {
            Vector2 c = play.center;
            float w = play.width, h = play.height;
            // N, S, E, W: 1-unit slabs covering the border ring.
            SetWall(map.walls[0], new Vector2(c.x, play.yMax + 0.5f), new Vector2(w + 2f, 1f));
            SetWall(map.walls[1], new Vector2(c.x, play.yMin - 0.5f), new Vector2(w + 2f, 1f));
            SetWall(map.walls[2], new Vector2(play.xMax + 0.5f, c.y), new Vector2(1f, h + 2f));
            SetWall(map.walls[3], new Vector2(play.xMin - 0.5f, c.y), new Vector2(1f, h + 2f));

            void SetWall(BoxCollider2D col, Vector2 worldCenterFromGrid, Vector2 size)
            {
                Vector3 world = map.transform.position + (Vector3)worldCenterFromGrid;
                col.offset = col.transform.InverseTransformPoint(world);
                col.size = size;
                EditorUtility.SetDirty(col);
            }
        }

        // ---------------------------------------------------------------- rules

        private static bool IsValidObstacleRect(RectInt rect, RectInt play, ArenaMapConfigSO cfg, List<RectInt> placed)
        {
            var inner = new RectInt(play.xMin + cfg.edgePadding, play.yMin + cfg.edgePadding,
                play.width - cfg.edgePadding * 2, play.height - cfg.edgePadding * 2);
            if (!IsInside(rect, inner)) return false;

            // Closest point of the rect (in world space, cells are 1x1) to the spawn at (0,0).
            float cx = Mathf.Clamp(0f, rect.xMin, rect.xMax);
            float cy = Mathf.Clamp(0f, rect.yMin, rect.yMax);
            if (cx * cx + cy * cy < cfg.spawnSafeRadius * cfg.spawnSafeRadius) return false;

            return !Overlaps(rect, placed, cfg.obstacleMinSpacing);
        }

        private static bool IsInside(RectInt rect, RectInt area) =>
            rect.xMin >= area.xMin && rect.yMin >= area.yMin && rect.xMax <= area.xMax && rect.yMax <= area.yMax;

        private static bool Overlaps(RectInt rect, List<RectInt> others, int spacing)
        {
            var grown = new RectInt(rect.xMin - spacing, rect.yMin - spacing, rect.width + spacing * 2, rect.height + spacing * 2);
            foreach (RectInt o in others)
                if (grown.Overlaps(o)) return true;
            return false;
        }

        private static T PickWeighted<T>(T[] items, System.Func<T, float> weightOf, System.Random rng)
        {
            float total = 0f;
            foreach (T item in items) total += Mathf.Max(0f, weightOf(item));
            if (total <= 0f) return items[rng.Next(items.Length)];

            double roll = rng.NextDouble() * total;
            foreach (T item in items)
            {
                roll -= Mathf.Max(0f, weightOf(item));
                if (roll < 0) return item;
            }
            return items[items.Length - 1];
        }
    }
}
