using Core.Effects;
using TowersSystem.Stats;

namespace TowersSystem.StatusEffects
{
    public sealed class TowerAttackSpeedEffect
        : ModifierStatusEffect
    {
        public TowerAttackSpeedEffect(
            TowerStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(TowerStat.AttackSpeed),
                multiplier)
        {
        }
    }
}