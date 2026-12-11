using EnemySystem;
using TowersSystem.BuildSystem;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TowersSystem
{
    public class TowerFacing : MonoBehaviour
    {
        [SerializeField] private int roadSearchRadius = 3;

        private EnemyPath _path;
        private Tilemap _tilemap;
        private Tilemap _roadTilemap;
        private Vector3Int _cell;

        public void Initialize(EnemyPath path, Tilemap tilemap, Vector3Int cell, Tilemap roadTilemap = null)
        {
            _path = path;
            _tilemap = tilemap;
            _cell = cell;
            _roadTilemap = roadTilemap;
            FaceRoad();
        }

        public void FaceRoad()
        {
            if (_tilemap == null) return;

            Vector2 towerPos = _tilemap.GetCellCenterWorld(_cell);
            Vector2 dir;
            
            if (_roadTilemap != null)
            {
                if (!TryFindNearestRoadDirection(towerPos, out dir)) return;
            }
            else
            {
                if (_path == null || _path.PointCount < 2) return;
                Vector2 nearest = NearestPointOnPath(towerPos);
                dir = nearest - towerPos;
            }

            if (Mathf.Abs(dir.x) < 0.0001f) return;

            Matrix4x4 matrix = Matrix4x4.TRS(
                Vector3.zero,
                Quaternion.identity,
                new Vector3(dir.x > 0f ? 1f : -1f, 1f, 1f));

            _tilemap.SetTransformMatrix(_cell, matrix);

            var overlay = GetComponentInChildren<TowerVisualOverlay>();
            overlay?.Refresh();
        }

        private bool TryFindNearestRoadDirection(Vector2 towerPos, out Vector2 dir)
        {
            dir = Vector2.zero;
            if (_roadTilemap == null) return false;

            Vector3Int towerCell = _roadTilemap.WorldToCell(towerPos);

            Vector2 bestAnyPos   = Vector2.zero;
            float   bestAnySqr   = float.MaxValue;
            bool    hasAny       = false;

            Vector2 bestHorizPos = Vector2.zero;
            float   bestHorizSqr = float.MaxValue;
            bool    hasHorizontal = false;

            int r = Mathf.Max(1, roadSearchRadius);
            const float horizontalThreshold = 0.1f;

            for (int dx = -r; dx <= r; dx++)
            for (int dy = -r; dy <= r; dy++)
            {
                var cell = new Vector3Int(towerCell.x + dx, towerCell.y + dy, towerCell.z);
                if (!_roadTilemap.HasTile(cell)) continue;

                Vector2 roadPos = _roadTilemap.GetCellCenterWorld(cell);
                float sqr = (roadPos - towerPos).sqrMagnitude;
                if (sqr < 0.0001f) continue;
                
                if (sqr < bestAnySqr)
                {
                    bestAnySqr = sqr;
                    bestAnyPos = roadPos;
                    hasAny = true;
                }
                
                float dxWorld = roadPos.x - towerPos.x;
                if (Mathf.Abs(dxWorld) >= horizontalThreshold && sqr < bestHorizSqr)
                {
                    bestHorizSqr = sqr;
                    bestHorizPos = roadPos;
                    hasHorizontal = true;
                }
            }
            
            if (hasHorizontal)
            {
                dir = bestHorizPos - towerPos;
                return true;
            }
            
            if (hasAny)
            {
                dir = bestAnyPos - towerPos;
                return true;
            }

            return false;
        }

        private Vector2 NearestPointOnPath(Vector2 point)
        {
            Vector2 best = _path.GetPoint(0);
            float bestSqr = float.MaxValue;

            for (int i = 0; i < _path.PointCount - 1; i++)
            {
                Vector2 a = _path.GetPoint(i);
                Vector2 b = _path.GetPoint(i + 1);
                Vector2 closest = ClosestOnSegment(point, a, b);
                float sqr = (closest - point).sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = closest; }
            }
            return best;
        }

        private static Vector2 ClosestOnSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float denom = ab.sqrMagnitude;
            if (denom < 0.0001f) return a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / denom);
            return a + ab * t;
        }
    }
}