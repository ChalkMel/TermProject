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

            return new ModifierStatusEffect(
                enemy.GetMultiplierSet(targetStat),
                multiplier
            );
        }
        
        public string Type()
        {
            switch ()
            {
                case EnemyStat.MoveSpeed:
                    return "Скорость+";
                break;
                case EnemyStat.OutgoingDamage:
                    return "Урон+"; 
                    break;
            }

            return "";
        }
    }
}