using System.Collections.Generic;
using EnemySystem;
using TowersSystem.Runtimes;
using UnityEngine;

namespace TowersSystem
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class TowerRangeDetector : MonoBehaviour
    {
        private TowerRuntimeBase _tower;
        private CircleCollider2D _collider;

        private readonly HashSet<TowerRuntimeBase> _towersInRange = new();
        private readonly List<TowerRuntimeBase> _tempTowers = new();
        private readonly Collider2D[] _buffer = new Collider2D[32];

        public void Initialize(TowerRuntimeBase tower)
        {
            _tower = tower;
            _collider = GetComponent<CircleCollider2D>();
            tower.OnRangeChanged += HandleRangeChanged;
        }

        private void OnDestroy()
        {
            if (_tower != null) _tower.OnRangeChanged -= HandleRangeChanged;
        }

        private void HandleRangeChanged(float radius)
        {
            if (_collider != null) _collider.radius = radius;
        }

        private void FixedUpdate()
        {
            if (_tower == null) return;
            PollTowers();
        }

        private void PollTowers()
        {
            _tempTowers.Clear();
            float range = _tower.Range;
            float rangeSqr = range * range;

            int count = Physics2D.OverlapCircleNonAlloc(
                transform.position, range, _buffer);

            Vector2 myPos = transform.position;
            for (int i = 0; i < count; i++)
            {
                var hit = _buffer[i];
                if (hit == null) continue;

                var tower = hit.GetComponent<TowerRuntimeBase>();
                if (tower == null || tower == _tower) continue;
                
                if (((Vector2)tower.transform.position - myPos).sqrMagnitude > rangeSqr)
                    continue;

                _tempTowers.Add(tower);
            }
            
            _towersInRange.RemoveWhere(t =>
            {
                if (t == null) return true;
                if (_tempTowers.Contains(t)) return false;
                _tower.OnTowerExitedRange(t);
                return true;
            });
            
            foreach (var t in _tempTowers)
            {
                if (_towersInRange.Add(t))
                    _tower.OnTowerEnteredRange(t);
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_tower == null) return;
            var enemy = other.GetComponent<EnemyRuntime>();
            if (enemy != null) _tower.OnEnemyEnteredRange(enemy);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_tower == null) return;
            var enemy = other.GetComponent<EnemyRuntime>();
            if (enemy != null) _tower.OnEnemyExitedRange(enemy);
        }
    }
}