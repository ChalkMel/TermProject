using Core.Effects;
using EnemySystem.Status;

namespace EnemySystem.StatusEffects
{
    public sealed class MoveSpeedMultiplierEffect : ModifierStatusEffect
    {
        public MoveSpeedMultiplierEffect(
            EnemyStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(EnemyStat.MoveSpeed),
                multiplier,
                v => $"Скорость: {(v >= 1f ? "+" : "")}{(v - 1f) * 100f:F0}%")
        {
        }
    }
}