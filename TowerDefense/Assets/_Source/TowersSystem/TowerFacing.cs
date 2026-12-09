using EnemySystem;
using TowersSystem.BuildSystem;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TowersSystem
{
    public class TowerFacing : MonoBehaviour
    {
        private EnemyPath _path;
        private Tilemap _tilemap;
        private Vector3Int _cell;

        public void Initialize(EnemyPath path, Tilemap tilemap, Vector3Int cell)
        {
            _path = path;
            _tilemap = tilemap;
            _cell = cell;
            FaceRoad();
        }

        public void FaceRoad()
        {
            if (_path == null || _path.PointCount < 2 || _tilemap == null) return;

            Vector2 towerPos = _tilemap.GetCellCenterWorld(_cell);
            Vector2 nearest = NearestPointOnPath(towerPos);
            Vector2 dir = nearest - towerPos;
            
            if (Mathf.Abs(dir.x) < 0.0001f) return;

            var scale = _tilemap.GetTransformMatrix(_cell).lossyScale;
            scale.x = Mathf.Abs(scale.x) * (dir.x > 0f ? 1f : -1f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                Vector3.zero,
                Quaternion.identity,
                new Vector3(dir.x > 0f ? 1f : -1f, 1f, 1f));

            _tilemap.SetTransformMatrix(_cell, matrix);
            
            var overlay = GetComponentInChildren<TowerVisualOverlay>();
            overlay?.Refresh();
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