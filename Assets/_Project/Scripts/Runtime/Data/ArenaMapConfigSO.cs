using UnityEngine;
using UnityEngine.Tilemaps;

namespace MyGame.Data
{
    [CreateAssetMenu(fileName = "ArenaMapConfig", menuName = "Map/Arena Map Config")]
    public class ArenaMapConfigSO : ScriptableObject
    {
        [Header("Layout")]
        public Vector2Int arenaSize = new Vector2Int(80, 80); // playable cells, centered at (0,0)
        public int outerMargin = 16;                          // cells painted outside the border
        public int seed = 12345;

        [Header("Source sheet")]
        public Texture2D sourceSheet;
        public string tilesFolder = "Assets/_Project/Art/Tilemaps/World/Tiles";
        public int cellPixelSize = 8;

        [Header("Ground")]
        public TileBase baseGroundTile;

        [Header("Decoration")]
        public WeightedTile[] decorationTiles;
        [Range(0f, 1f)] public float decorationDensity = 0.06f;
        [Range(0f, 1f)] public float outerDecorationDensity = 0.30f;

        [Header("Border")]
        public BorderTileSet border = new BorderTileSet();

        [Header("Ground patches (walkable)")]
        public SheetStamp[] groundPatches;
        public int groundPatchCount = 14;

        [Header("Obstacles (solid)")]
        public SheetStamp[] obstacles;
        public int obstacleCount = 12;
        public int spawnSafeRadius = 10;
        public int obstacleMinSpacing = 4;
        public int edgePadding = 3;
    }

    [System.Serializable]
    public struct WeightedTile
    {
        public TileBase tile;
        public float weight;
    }

    [System.Serializable]
    public class BorderTileSet
    {
        public TileBase topLeft, top, topRight, left, right, bottomLeft, bottom, bottomRight;
    }

    [System.Serializable]
    public class SheetStamp
    {
        public string name;
        public RectInt sheetRect; // x = column, y = row from the top-left of the sheet; w,h in cells
        public float weight = 1f;
    }
}
