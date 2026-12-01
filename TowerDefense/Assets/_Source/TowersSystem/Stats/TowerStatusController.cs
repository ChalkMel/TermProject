using System.Collections.Generic;
using Core.Effects;

namespace TowersSystem.Stats
{
    public sealed class TowerStatusController : StatusEffectHost
    {
        private readonly Dictionary<TowerStat, ModifierSet> _multipliers =
            new()
            {
                {
                    TowerStat.OutgoingDamage,
                    new ModifierSet(ModifierSet.Combine.Product)
                },
                {
                    TowerStat.AttackSpeed,
                    new ModifierSet(ModifierSet.Combine.Product)
                }
            };

        public float DamageMultiplier =>
            GetMultiplier(TowerStat.OutgoingDamage);

        public float AttackSpeedMultiplier =>
            GetMultiplier(TowerStat.AttackSpeed);

        public ModifierSet GetMultiplierSet(TowerStat stat)
        {
            return _multipliers.TryGetValue(stat, out var set)
                ? set
                : null;
        }

        public float GetMultiplier(TowerStat stat)
        {
            return GetMultiplierSet(stat)?.Resolve() ?? 1f;
        }
    }
}