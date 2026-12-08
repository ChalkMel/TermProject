using System.Collections.Generic;
using Core.Effects;
using Core.Effects.Visuals;
using UnityEngine;
using EnemySystem;
using EnemySystem.StatusEffects;

namespace TowersSystem.Runtimes
{
    public class SlowdownTowerRuntime : TowerRuntimeBase
    {
        private const int SlowBonusPerLevel = 5;
        private const float RangeBonusPerLevel = 0.2f;

        private sealed class EffectEntry
        {
            public SlowEffect      Modifier;
            public IStatusEffect   Applied;
        }
        
        private readonly Dictionary<EnemyRuntime, EffectEntry> _affectedEnemies = new();

        private int _levelBuffBonus;

        public float EffectiveSlowPercent =>
            Mathf.Clamp(Config.Buff + _levelBuffBonus, 0f, 100f);

        protected override Color GizmoColor =>
            new Color(0.4f, 0.7f, 1f);

        public override void OnEnemyEnteredRange(EnemyRuntime enemy)
        {
            if (enemy == null || !enemy.IsAlive) return;
            if (_affectedEnemies.ContainsKey(enemy)) return;

            var modifier = new SlowEffect(
                enemy.Status,
                EffectiveSlowPercent / 100f
            );

            IStatusEffect applied = modifier;
            if (Config.BuffVisual != null)
                applied = new VisualStatusEffect(modifier, enemy.Status, Config.BuffVisual);

            _affectedEnemies[enemy] = new EffectEntry
            {
                Modifier = modifier,
                Applied  = applied,
            };

            enemy.Status.Apply(this, applied);
        }

        public override void OnEnemyExitedRange(EnemyRuntime enemy)
        {
            if (enemy == null) return;
            if (!_affectedEnemies.TryGetValue(enemy, out var entry)) return;

            _affectedEnemies.Remove(enemy);

            enemy.Status.Remove(this, entry.Applied);
        }

        public override bool UpgradeTower()
        {
            if (!base.UpgradeTower()) return false;

            _levelBuffBonus += SlowBonusPerLevel;
            _levelRangeBonus += RangeBonusPerLevel;

            RefreshEffects();

            return true;
        }

        private void RefreshEffects()
        {
            float value = EffectiveSlowPercent / 100f;
            foreach (var entry in _affectedEnemies.Values)
                entry.Modifier.SetValue(value);
        }

        public override void OnBeforeDestroy()
        {
            foreach (var pair in _affectedEnemies)
            {
                if (pair.Key != null)
                    pair.Key.Status.Remove(this, pair.Value.Applied);
            }
            _affectedEnemies.Clear();
        }

        public override string GetTooltipText()
        {
            return $"<b>{Config.Name}</b> (Ур. {Level})\n" +
                   $"Type: Slowdown\n" +
                   $"Slow: -{EffectiveSlowPercent}%\n" +
                   $"Range: {Range:F1}";
        }

        public override string GetUpgradePreviewText()
        {
            float nextSlow = Mathf.Clamp(
                Config.Buff + _levelBuffBonus + SlowBonusPerLevel,
                0f,
                100f
            );

            float nextRange = Range + _levelRangeBonus + RangeBonusPerLevel;

            return $"Slow:\n -{EffectiveSlowPercent}% → -{nextSlow}%\n" +
                   $"Range:\n {Range:F1} → {nextRange:F1}";
        }
    }
}