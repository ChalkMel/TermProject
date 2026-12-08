using System.Collections.Generic;
using Core.Effects;
using Core.Effects.Visuals;
using UnityEngine;
using TowersSystem.Stats;
using TowersSystem.StatusEffects;

namespace TowersSystem.Runtimes
{
    public class BufferTowerRuntime : TowerRuntimeBase
    {
        private const int BuffBonusPerLevel = 5;
        private const float RangeBonusPerLevel = 0.2f;

        private readonly Dictionary<AttackerTowerRuntime, BuffEntry> _buffedAttackers = new();
        
        private sealed class BuffEntry
        {
            public ModifierStatusEffect Modifier;
            public IStatusEffect Applied;
        }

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
            if (other is not AttackerTowerRuntime attacker) return;
            if (_buffedAttackers.ContainsKey(attacker)) return;

            var modifier = new TowerDamageMultiplierEffect(
                attacker.Status, 1f + EffectiveBuff / 100f);

            IStatusEffect applied = modifier;
            if (Config.BuffVisual != null)
                applied = new VisualStatusEffect(modifier, attacker.Status, Config.BuffVisual);

            _buffedAttackers[attacker] = new BuffEntry { Modifier = modifier, Applied = applied };
            attacker.Status.Apply(this, applied);
        }

        public override void OnTowerExitedRange(TowerRuntimeBase other)
        {
            if (other is not AttackerTowerRuntime attacker) return;
            if (!_buffedAttackers.TryGetValue(attacker, out var entry)) return;

            _buffedAttackers.Remove(attacker);
            attacker.Status.Remove(this, entry.Applied);
        }

        private void RefreshBuffs()
        {
            float value = 1f + EffectiveBuff / 100f;
            foreach (var entry in _buffedAttackers.Values)
                entry.Modifier.SetValue(value);
        }

        public override void OnBeforeDestroy()
        {
            foreach (var pair in _buffedAttackers)
                if (pair.Key != null)
                    pair.Key.Status.Remove(this, pair.Value.Applied);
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