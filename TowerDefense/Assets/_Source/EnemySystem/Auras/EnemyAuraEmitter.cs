using System.Collections.Generic;
using UnityEngine;
using EnemySystem;
using Core.Effects;
using Core.Effects.Visuals;

namespace EnemySystem.Auras
{
    [RequireComponent(typeof(CircleCollider2D))]
    public abstract class EnemyAuraEmitter: MonoBehaviour
    {
        [SerializeField] private float radius = 3f;
        [SerializeField] private StatusEffectVisualConfig effectVisual;

        private sealed class TargetEntry
        {
            public StatusEffectHost Host;
            public IStatusEffect Effect;

            public readonly HashSet<Collider2D> Colliders = new();
        }

        private readonly Dictionary<Component, TargetEntry> _targets = new();
        private readonly Dictionary<Collider2D, Component> _colliderTargets = new();

        private CircleCollider2D _collider;
        private EnemyRuntime _owner;

        protected virtual void Awake()
        {
            _collider = GetComponent<CircleCollider2D>();
            _collider.isTrigger = true;
            _collider.radius = radius;

            _owner = GetComponentInParent<EnemyRuntime>();

            if (_owner != null)
                _owner.OnEnemyDied += HandleOwnerDied;
        }

        protected abstract Component FindTarget(Collider2D other);

        protected abstract StatusEffectHost GetStatusHost(Component target);

        protected abstract IStatusEffect CreateEffect(StatusEffectHost host);

        protected virtual bool IsValidTarget(Component target)
        {
            return target != null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || _colliderTargets.ContainsKey(other))
                return;

            Component target = FindTarget(other);

            if (!IsValidTarget(target))
                return;

            if (!_targets.TryGetValue(target, out var entry))
            {
                StatusEffectHost host = GetStatusHost(target);

                if (host == null)
                    return;

                IStatusEffect effect = CreateEffect(host);

                if (effect == null)
                    return;
                
                if (effectVisual != null)
                    effect = new VisualStatusEffect(effect, host, effectVisual);

                entry = new TargetEntry
                {
                    Host = host,
                    Effect = effect
                };

                _targets.Add(target, entry);

                host.Apply(this, effect);
            }

            entry.Colliders.Add(other);
            _colliderTargets.Add(other, target);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other == null)
                return;

            if (!_colliderTargets.TryGetValue(other, out var target))
                return;

            _colliderTargets.Remove(other);

            if (!_targets.TryGetValue(target, out var entry))
                return;

            entry.Colliders.Remove(other);
            
            if (entry.Colliders.Count > 0)
                return;

            RemoveTarget(target, entry);
        }

        private void RemoveTarget(
            Component target,
            TargetEntry entry)
        {
            _targets.Remove(target);

            if (entry.Host != null)
                entry.Host.Remove(this, entry.Effect);

            foreach (var collider in entry.Colliders)
                _colliderTargets.Remove(collider);

            entry.Colliders.Clear();
        }

        private void HandleOwnerDied(EnemyRuntime enemy)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            var targets = new List<Component>(_targets.Keys);

            foreach (var target in targets)
            {
                if (_targets.TryGetValue(target, out var entry))
                    RemoveTarget(target, entry);
            }

            _targets.Clear();
            _colliderTargets.Clear();
        }

        protected virtual void OnDestroy()
        {
            if (_owner != null)
                _owner.OnEnemyDied -= HandleOwnerDied;

            ClearAll();
        }
        
        public abstract string GetDisplayText();
    }
}