using Core.Effects;
using TowersSystem.Stats;

namespace TowersSystem.StatusEffects
{
    public sealed class TowerDamageMultiplierEffect : ModifierStatusEffect
    {
        public TowerDamageMultiplierEffect(
            TowerStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(TowerStat.OutgoingDamage),
                multiplier,
                v => $"Урон: {(v >= 1f ? "+" : "")}{(v - 1f) * 100f:F0}%")
        {
        }
    }
}