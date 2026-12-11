using System.Collections.Generic;
using Core.Effects;
using UnityEngine;

namespace EnemySystem.Status
{
    public sealed class EnemyStatusController : StatusEffectHost
    {
        private readonly ModifierSet _slowPercent =
            new(ModifierSet.Combine.Max);

        private readonly Dictionary<EnemyStat, ModifierSet> _multipliers =
            new()
            {
                {
                    EnemyStat.MoveSpeed,
                    new ModifierSet(ModifierSet.Combine.Product)
                },
                {
                    EnemyStat.OutgoingDamage,
                    new ModifierSet(ModifierSet.Combine.Product)
                }
            };

        private float _stunTimer;

        public bool IsSlowed => !_slowPercent.IsEmpty;

        public bool IsStunned => _stunTimer > 0f;

        public float StunRemaining => _stunTimer;
        
        
        public float MoveSpeedMultiplier =>
            (1f - _slowPercent.Resolve()) *
            GetMultiplier(EnemyStat.MoveSpeed);

        public float DamageMultiplier =>
            GetMultiplier(EnemyStat.OutgoingDamage);

        public event System.Action OnStunStarted;
        public event System.Action OnStunEnded;

        public ModifierSet SlowPercent => _slowPercent;

        private void Update()
        {
            if (!IsStunned)
                return;

            _stunTimer -= Time.deltaTime;

            if (_stunTimer <= 0f)
            {
                _stunTimer = 0f;
                OnStunEnded?.Invoke();
            }
        }
        
        public ModifierSet GetMultiplierSet(EnemyStat stat)
        {
            return _multipliers.TryGetValue(stat, out var set)
                ? set
                : null;
        }

        public float GetMultiplier(EnemyStat stat)
        {
            return GetMultiplierSet(stat)?.Resolve() ?? 1f;
        }

        public void AddStun(float duration)
        {
            if (duration <= 0f)
                return;

            bool wasStunned = IsStunned;

            _stunTimer = Mathf.Max(_stunTimer, duration);

            if (!wasStunned)
                OnStunStarted?.Invoke();
        }
        
        public void ResetForPool()
        {
            _stunTimer = 0f;
            ClearEffects();
        }

        protected override void OnDestroy()
        {
            _stunTimer = 0f;
            base.OnDestroy();
        }
    }
}