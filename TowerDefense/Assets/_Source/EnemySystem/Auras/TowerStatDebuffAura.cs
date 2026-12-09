using UnityEngine;
using Core.Effects;
using TowersSystem.Runtimes;
using TowersSystem.Stats;
using TowersSystem.StatusEffects;

namespace EnemySystem.Auras
{
    public sealed class TowerStatDebuffAura : EnemyAuraEmitter
    {
        public override Color AuraColor => new Color(0.8f, 0.35f, 1f, 0.25f);
        [SerializeField] private TowerStat targetStat =
            TowerStat.OutgoingDamage;
        public TowerStat TargetStat => targetStat;
        [SerializeField] private float multiplier = 0.9f;
        public float Multiplier => multiplier;

        protected override Component FindTarget(Collider2D other)
        {
            return other.GetComponentInParent<TowerRuntimeBase>();
        }

        protected override StatusEffectHost GetStatusHost(Component target)
        {
            return target.GetComponent<TowerStatusController>();
        }

        protected override IStatusEffect CreateEffect(StatusEffectHost host)
        {
            var tower = (TowerStatusController)host;

            return targetStat switch
            {
                TowerStat.OutgoingDamage =>
                    new TowerDamageMultiplierEffect(tower, multiplier),

                TowerStat.AttackSpeed =>
                    new TowerAttackSpeedEffect(tower, multiplier),

                _ => null
            };
        }
        
        public override string GetDisplayText()
        {
            string stat = targetStat switch
            {
                TowerStat.OutgoingDamage => "урон башен",
                TowerStat.AttackSpeed    => "скорость атаки башен",
                _                        => targetStat.ToString()
            };

            float percent = (multiplier - 1f) * 100f;
            string sign = percent >= 0f ? "+" : "";
            return $"Дебафф: {stat} {sign}{percent:F0}%";
        }
    }
}