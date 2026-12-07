using System.Collections.Generic;
using UnityEngine;
using TowersSystem.Stats;
using TowersSystem.StatusEffects;

namespace TowersSystem.Runtimes
{
    public class BufferTowerRuntime : TowerRuntimeBase
    {
        private const int BuffBonusPerLevel = 5;
        private const float RangeBonusPerLevel = 0.2f;

        private readonly Dictionary<AttackerTowerRuntime, TowerDamageMultiplierEffect>
            _buffedAttackers = new();

        private int _levelBuffBonus;

        public int EffectiveBuff =>
            (int)(Config.Buff + _levelBuffBonus);

        protected override Color GizmoColor => Color.cyan;

        public override bool UpgradeTower()
        {
            if (!base.UpgradeTower())
                return false;

            _levelBuffBonus += BuffBonusPerLevel;
            _levelRangeBonus += RangeBonusPerLevel;

            RefreshBuffs();

            return true;
        }

        public override void OnTowerEnteredRange(TowerRuntimeBase other)
        {
            if (other is not AttackerTowerRuntime attacker)
                return;

            if (_buffedAttackers.ContainsKey(attacker))
                return;

            var effect = new TowerDamageMultiplierEffect(
                attacker.Status,
                1f + EffectiveBuff / 100f
            );

            _buffedAttackers.Add(attacker, effect);

            attacker.Status.Apply(this, effect);
        }

        public override void OnTowerExitedRange(TowerRuntimeBase other)
        {
            if (other is not AttackerTowerRuntime attacker)
                return;

            if (!_buffedAttackers.TryGetValue(attacker, out var effect))
                return;

            _buffedAttackers.Remove(attacker);

            attacker.Status.Remove(this, effect);
        }

        private void RefreshBuffs()
        {
            foreach (var pair in _buffedAttackers)
            {
                pair.Value.SetValue(
                    1f + EffectiveBuff / 100f
                );
            }
        }

        public override void OnBeforeDestroy()
        {
            foreach (var pair in _buffedAttackers)
            {
                if (pair.Key != null)
                    pair.Key.Status.Remove(this, pair.Value);
            }

            _buffedAttackers.Clear();
        }

        public override string GetTooltipText()
        {
            return $"<b>{Config.Name}</b> (Ур. {Level})\n" +
                   $"Тип: Поддерживающий\n" +
                   $"Бафф урона: +{EffectiveBuff}%\n" +
                   $"Радиус: {Range:F1}";
        }

        public override string GetUpgradePreviewText()
        {
            int nextBuff = EffectiveBuff + BuffBonusPerLevel;
            float nextRange = Range + _levelRangeBonus + RangeBonusPerLevel;

            return $"Бафф:\n +{EffectiveBuff}% → +{nextBuff}%\n" +
                   $"Радиус:\n {Range:F1} → {nextRange:F1}";
        }
    }
}