using Core.Effects;
using EnemySystem.Status;
using UnityEngine;

namespace EnemySystem.StatusEffects
{
    public sealed class SlowEffect : ModifierStatusEffect
    {
        public SlowEffect(EnemyStatusController target, float slowPercent)
            : base(
                target.SlowPercent,
                Mathf.Clamp01(slowPercent),
                v => $"Замедление: -{v * 100f:F0}%")
        {
        }
    }
}