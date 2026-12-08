using Core.Effects;
using TowersSystem.Stats;

namespace TowersSystem.StatusEffects
{
    public sealed class TowerAttackSpeedEffect : ModifierStatusEffect
    {
        public TowerAttackSpeedEffect(
            TowerStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(TowerStat.AttackSpeed),
                multiplier,
                v => $"Скорость атаки: {(v >= 1f ? "+" : "")}{(v - 1f) * 100f:F0}%")
        {
        }
    }
}