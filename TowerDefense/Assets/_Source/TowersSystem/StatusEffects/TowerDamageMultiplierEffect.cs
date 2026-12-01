using Core.Effects;
using TowersSystem.Stats;

namespace TowersSystem.StatusEffects
{
    public sealed class TowerDamageMultiplierEffect
        : ModifierStatusEffect
    {
        public TowerDamageMultiplierEffect(
            TowerStatusController target,
            float multiplier)
            : base(
                target.GetMultiplierSet(TowerStat.OutgoingDamage),
                multiplier)
        {
        }
    }
}