using System.Collections.Generic;
using UnityEngine;
using EnemySystem;
using SoundSystem;
using TowersSystem.Stats;
using TowersSystem.Targeting;

namespace TowersSystem.Runtimes
{
    public class AttackerTowerRuntime : TowerRuntimeBase
    {
        private float _currentCooldown;
        private readonly List<EnemyRuntime> _enemiesInRange = new();
        private readonly List<EnemyRuntime> _targetCandidates = new();
        private ObjectPool<Projectile> _projectilePool;
        private EnemyRuntime _currentTarget;
        private float _levelDamageBonus;
        private int maxLevel = 7;

        private ITargetingStrategy _strategy = TargetingStrategyRegistry.All[0];

        public ITargetingStrategy Strategy => _strategy;

        public float Damage =>
            (Tower.Damage + _levelDamageBonus) * Status.GetMultiplier(TowerStat.OutgoingDamage);

        public bool IsReadyToShoot => _currentCooldown <= 0f;

        protected override Color GizmoColor => Color.yellow;
        protected EnemyRuntime CurrentTarget => _currentTarget;
        protected float LevelDamageBonus => _levelDamageBonus;
        protected void ResetCooldown() => _currentCooldown = Config.Cooldown;
        
        public override bool SupportsTargetingModes => true;
        public override string GetTargetingModeDisplayName() => _strategy.DisplayName;
        public override string GetTargetingModeDescription() => _strategy.Description;

        public override void CycleTargetingMode()
        {
            var all = TargetingStrategyRegistry.All;
            int idx = 0;
            for (int i = 0; i < all.Count; i++)
                if (ReferenceEquals(all[i], _strategy)) { idx = i; break; }

            idx = (idx + 1) % all.Count;
            _strategy = all[idx];
            _currentTarget = null;
        }
        
        public override bool UpgradeTower()
        {
            if (!base.UpgradeTower()) return false;
            _levelDamageBonus += Config.Damage * 0.3f;
            return true;
        }

        private void Update()
        {
            if (Paused) return;
            if (_currentCooldown > 0f)
                _currentCooldown -= Time.deltaTime * Status.GetMultiplier(TowerStat.AttackSpeed);

            UpdateTarget();
            if (IsReadyToShoot && _currentTarget != null) Shoot();
        }

        public override void OnEnemyEnteredRange(EnemyRuntime enemy)
        {
            if (enemy != null && !_enemiesInRange.Contains(enemy))
                _enemiesInRange.Add(enemy);
        }

        public override void OnEnemyExitedRange(EnemyRuntime enemy)
        {
            _enemiesInRange.Remove(enemy);
        }

        private void UpdateTarget()
        {
            _enemiesInRange.RemoveAll(e => e == null || !e.IsAlive);

            bool targetInvalid =
                _currentTarget == null ||
                !_currentTarget.IsAlive ||
                !IsEnemyInRange(_currentTarget);

            if (targetInvalid)
                _currentTarget = FindTarget();
        }

        private EnemyRuntime FindTarget()
        {
            _targetCandidates.Clear();
            float rangeSqr = Range * Range;
            Vector2 pos = transform.position;

            for (int i = 0; i < _enemiesInRange.Count; i++)
            {
                var e = _enemiesInRange[i];
                if (e == null || !e.IsAlive) continue;
                if (((Vector2)e.transform.position - pos).sqrMagnitude > rangeSqr) continue;
                _targetCandidates.Add(e);
            }

            if (_targetCandidates.Count == 0) return null;
            return _strategy.SelectTarget(_targetCandidates, pos);
        }
        
        public EnemyRuntime FindClosestEnemy()
        {
            float rangeSqr = Range * Range;
            Vector2 pos = transform.position;
            EnemyRuntime closest = null;
            float closestSqr = float.MaxValue;

            foreach (var e in _enemiesInRange)
            {
                if (e == null || !e.IsAlive) continue;
                float sqr = ((Vector2)e.transform.position - pos).sqrMagnitude;
                if (sqr <= rangeSqr && sqr < closestSqr) { closestSqr = sqr; closest = e; }
            }
            return closest;
        }

        public void UpdateCooldown() => _currentCooldown = 0f;

        private bool IsEnemyInRange(EnemyRuntime enemy)
        {
            if (enemy == null) return false;
            return ((Vector2)enemy.transform.position - (Vector2)transform.position).sqrMagnitude
                   <= Range * Range;
        }

        protected virtual float StunOnHit => 0f;

        protected virtual void Shoot()
        {
            if (_currentTarget == null) return;

            if (_projectilePool == null)
            {
                var prefabComp = Config.ProjectilePrefab != null
                    ? Config.ProjectilePrefab.GetComponent<Projectile>()
                    : null;

                var factory = new Factory<Projectile>(prefabComp);
                _projectilePool = new ObjectPool<Projectile>(factory, maxPoolSize: 16, startPoolSize: 2);
            }

            if (!_projectilePool.TryGet(out var proj)) return;

            proj.transform.position = transform.position;
            proj.transform.rotation = Quaternion.identity;
            proj.Initialize(_currentTarget, Damage, Config.ProjectileSpeed, this, StunOnHit, Audio);

            Audio.Play(SoundType.AttackHit);
            _currentCooldown = Config.Cooldown;
        }

        public override void OnBeforeDestroy()
        {
            _enemiesInRange.Clear();
            _targetCandidates.Clear();
        }

        public override string GetTooltipText()
        {
            return $"Урон: {Damage}\n" +
                   $"Радиус: {Range:F1}\n" +
                   $"Перезарядка: {Config.Cooldown * Status.GetMultiplier(TowerStat.AttackSpeed)}s";
        }

        public override string GetUpgradePreviewText()
        {
            float nextBonus  = _levelDamageBonus + Config.Damage * 0.3f;
            float nextDamage = (Config.Damage + nextBonus) * Status.GetMultiplier(TowerStat.OutgoingDamage);
            float nextRange  = Range + level_range_bonus;

            return $"Урон: {Damage:F1} → <color=#7CFC00>{nextDamage:F1}</color>\n" +
                   $"Радиус: {Range:F1} → <color=#7CFC00>{nextRange:F1}</color>";
        }
    }
}