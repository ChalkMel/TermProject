using Core.Effects;
using EnemySystem.Status;

namespace EnemySystem.StatusEffects
{
    public sealed class MoveSpeedMultiplierEffect : IStatusEffect
    {
        private readonly ModifierStatusEffect _modifier;

        public MoveSpeedMultiplierEffect(
            EnemyStatusController target,
            float multiplier)
        {
            _modifier = new ModifierStatusEffect(
                target.GetMultiplierSet(EnemyStat.MoveSpeed),
                multiplier
            );
        }

        public void Activate() => _modifier.Activate();

        public void Deactivate() => _modifier.Deactivate();
    }
}