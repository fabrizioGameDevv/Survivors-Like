using UnityEngine;
using UnityEngine.Tilemaps;
using MyGame.Data;

namespace MyGame.Map
{
    // Holds the references used by the editor-time ArenaMapGenerator and exposes the playable area.
    public class ArenaMap : MonoBehaviour
    {
        public ArenaMapConfigSO config;

        [Header("Tilemaps")]
        public Tilemap ground;
        public Tilemap groundDetail;
        public Tilemap decoration;
        public Tilemap obstacles;
        public Tilemap border;

        [Header("Walls (N, S, E, W)")]
        public BoxCollider2D[] walls = new BoxCollider2D[4];

        // Playable cells, centered at cell (0,0).
        public RectInt PlayableCells
        {
            get
            {
                if (config == null) return new RectInt();
                Vector2Int size = config.arenaSize;
                return new RectInt(-size.x / 2, -size.y / 2, size.x, size.y);
            }
        }

        // Playable area in world units (assumes a 1x1 Grid cell size).
        public Bounds PlayableBounds
        {
            get
            {
                RectInt cells = PlayableCells;
                Vector3 center = transform.position + new Vector3(cells.center.x, cells.center.y, 0f);
                return new Bounds(center, new Vector3(cells.width, cells.height, 0f));
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;

            Bounds b = PlayableBounds;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(b.center, b.size);

            Gizmos.color = Color.yellow;
            const int segments = 48;
            float r = config.spawnSafeRadius;
            Vector3 prev = transform.position + new Vector3(r, 0f, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 next = transform.position + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    }
}
