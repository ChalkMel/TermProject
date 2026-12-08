using UnityEngine;
using Core.Effects;
using EnemySystem.Status;

namespace EnemySystem.Auras
{
    public sealed class EnemyStatAura : EnemyAuraEmitter
    {
        [SerializeField] private EnemyStat targetStat =
            EnemyStat.OutgoingDamage;

        public EnemyStat TargetStat => targetStat;

        [SerializeField] private float multiplier = 1.1f;
        public float Multiplier => multiplier;

        protected override Component FindTarget(Collider2D other)
        {
            return other.GetComponentInParent<EnemyRuntime>();
        }

        protected override bool IsValidTarget(Component target)
        {
            var enemy = target as EnemyRuntime;

            return enemy != null
                   && enemy != GetComponentInParent<EnemyRuntime>()
                   && enemy.IsAlive;
        }

        protected override StatusEffectHost GetStatusHost(Component target)
        {
            return target.GetComponent<EnemyStatusController>();
        }

        protected override IStatusEffect CreateEffect(StatusEffectHost host)
        {
            var enemy = (EnemyStatusController)host;

            string statLabel = targetStat switch
            {
                EnemyStat.MoveSpeed      => "Скорость",
                EnemyStat.OutgoingDamage => "Урон",
                _                        => targetStat.ToString()
            };

            return new ModifierStatusEffect(
                enemy.GetMultiplierSet(targetStat),
                multiplier,
                v => $"{statLabel}: {(v >= 1f ? "+" : "")}{(v - 1f) * 100f:F0}% (аура)");
        }
        
        public override string GetDisplayText()
        {
            string stat = targetStat switch
            {
                EnemyStat.MoveSpeed      => "скорость",
                EnemyStat.OutgoingDamage => "урон",
                _                        => targetStat.ToString()
            };

            float percent = (multiplier - 1f) * 100f;
            string sign = percent >= 0f ? "+" : "";
            return $"Аура: {stat} {sign}{percent:F0}%";
        }
    }
}