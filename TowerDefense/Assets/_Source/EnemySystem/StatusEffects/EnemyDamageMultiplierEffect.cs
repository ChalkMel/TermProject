using Core.Effects;
using EnemySystem.Status;

namespace EnemySystem.StatusEffects
{
    public sealed class EnemyDamageMultiplierEffect : ModifierStatusEffect
    {
        public EnemyDamageMultiplierEffect(
            EnemyStatusController target,
            float multiplier,
            string statName = "Урон")
            : base(
                target.GetMultiplierSet(EnemyStat.OutgoingDamage),
                multiplier,
                v => $"{statName}: {(v >= 1f ? "+" : "")}{(v - 1f) * 100f:F0}%") { }
    }
}