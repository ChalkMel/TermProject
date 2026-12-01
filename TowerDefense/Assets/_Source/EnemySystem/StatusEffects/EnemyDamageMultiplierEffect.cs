using Core.Effects;
using EnemySystem.Status;

namespace EnemySystem.StatusEffects
{
    public sealed class EnemyDamageMultiplierEffect
        : ModifierStatusEffect
    {
        public EnemyDamageMultiplierEffect(
            EnemyStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(EnemyStat.OutgoingDamage),
                multiplier)
        {
        }
    }
}