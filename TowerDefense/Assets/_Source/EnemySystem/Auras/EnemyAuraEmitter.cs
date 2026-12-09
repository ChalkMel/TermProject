using System.Collections.Generic;
using UnityEngine;
using EnemySystem;
using Core.Effects;

namespace EnemySystem.Auras
{
    [RequireComponent(typeof(CircleCollider2D))]
    public abstract class EnemyAuraEmitter : MonoBehaviour
    {
        public virtual Color AuraColor => new Color(1f, 0.7f, 0.2f, 0.25f);
        [SerializeField] private float radius = 3f;

        private sealed class TargetEntry
        {
            public StatusEffectHost Host;
            public IStatusEffect Effect;
        }

        private readonly Dictionary<Component, TargetEntry> _targets = new();
        private readonly List<Component> _tempTargets = new();
        private readonly Collider2D[] _buffer = new Collider2D[32];

        private CircleCollider2D _collider;
        private EnemyRuntime _owner;

        protected virtual void Awake()
        {
            _collider = GetComponent<CircleCollider2D>();
            _collider.isTrigger = true;
            _collider.radius = radius;

            _owner = GetComponentInParent<EnemyRuntime>();
            if (_owner != null) _owner.OnEnemyDied += HandleOwnerDied;
        }

        protected abstract Component FindTarget(Collider2D other);
        protected abstract StatusEffectHost GetStatusHost(Component target);
        protected abstract IStatusEffect CreateEffect(StatusEffectHost host);
        protected virtual bool IsValidTarget(Component target) => target != null;

        private void FixedUpdate()
        {
            PollTargets();
        }

        private void PollTargets()
        {
            _tempTargets.Clear();
            float r = _collider.radius;
            float rSqr = r * r;
            Vector2 myPos = transform.position;

            int count = Physics2D.OverlapCircleNonAlloc(transform.position, r, _buffer);
            for (int i = 0; i < count; i++)
            {
                var hit = _buffer[i];
                if (hit == null) continue;

                Component target = FindTarget(hit);
                if (!IsValidTarget(target)) continue;
                
                if (((Vector2)target.transform.position - myPos).sqrMagnitude > rSqr)
                    continue;

                if (!_tempTargets.Contains(target))
                    _tempTargets.Add(target);
            }
            
            List<Component> toRemove = null;
            foreach (var kv in _targets)
            {
                if (kv.Key == null || !_tempTargets.Contains(kv.Key))
                {
                    toRemove ??= new List<Component>();
                    toRemove.Add(kv.Key);
                }
            }
            if (toRemove != null)
                foreach (var t in toRemove) RemoveTarget(t);
            
            foreach (var target in _tempTargets)
            {
                if (_targets.ContainsKey(target)) continue;
                AddTarget(target);
            }
        }

        private void AddTarget(Component target)
        {
            StatusEffectHost host = GetStatusHost(target);
            if (host == null) return;

            IStatusEffect effect = CreateEffect(host);
            if (effect == null) return;

            _targets[target] = new TargetEntry { Host = host, Effect = effect };
            host.Apply(this, effect);
        }

        private void RemoveTarget(Component target)
        {
            if (target == null)
            {
                _targets.Remove(null);
                return;
            }
            if (!_targets.TryGetValue(target, out var entry)) return;
            _targets.Remove(target);
            if (entry.Host != null)
                entry.Host.Remove(this, entry.Effect);
        }

        private void HandleOwnerDied(EnemyRuntime enemy) => ClearAll();

        private void ClearAll()
        {
            var targets = new List<Component>(_targets.Keys);
            foreach (var t in targets) RemoveTarget(t);
            _targets.Clear();
        }

        protected virtual void OnDestroy()
        {
            if (_owner != null) _owner.OnEnemyDied -= HandleOwnerDied;
            ClearAll();
        }

        public abstract string GetDisplayText();

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            float r = _collider != null ? _collider.radius : radius;
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, r);
        }
#endif
    }
}