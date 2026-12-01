using System.Collections.Generic;
using UnityEngine;
using EnemySystem;
using EnemySystem.StatusEffects;

namespace TowersSystem.Runtimes
{
    public class SlowdownTowerRuntime : TowerRuntimeBase
    {
        private const int SlowBonusPerLevel = 5;
        private const float RangeBonusPerLevel = 0.2f;

        private readonly Dictionary<EnemyRuntime, SlowEffect>
            _affectedEnemies = new();

        private int _levelBuffBonus;

        public float EffectiveSlowPercent =>
            Mathf.Clamp(Config.Buff + _levelBuffBonus, 0f, 100f);

        protected override Color GizmoColor =>
            new Color(0.4f, 0.7f, 1f);

        public override void OnEnemyEnteredRange(EnemyRuntime enemy)
        {
            if (enemy == null || !enemy.IsAlive)
                return;

            if (_affectedEnemies.ContainsKey(enemy))
                return;

            var effect = new SlowEffect(
                enemy.Status,
                EffectiveSlowPercent / 100f
            );

            _affectedEnemies.Add(enemy, effect);

            enemy.Status.Apply(this, effect);
        }

        public override void OnEnemyExitedRange(EnemyRuntime enemy)
        {
            if (enemy == null)
                return;

            if (!_affectedEnemies.TryGetValue(enemy, out var effect))
                return;

            _affectedEnemies.Remove(enemy);

            enemy.Status.Remove(this, effect);
        }

        public override bool UpgradeTower()
        {
            if (!base.UpgradeTower())
                return false;

            _levelBuffBonus += SlowBonusPerLevel;
            _levelRangeBonus += RangeBonusPerLevel;

            RefreshEffects();

            return true;
        }

        private void RefreshEffects()
        {
            foreach (var pair in _affectedEnemies)
            {
                pair.Value.SetValue(
                    EffectiveSlowPercent / 100f
                );
            }
        }

        public override void OnBeforeDestroy()
        {
            foreach (var pair in _affectedEnemies)
            {
                if (pair.Key != null)
                    pair.Key.Status.Remove(this, pair.Value);
            }

            _affectedEnemies.Clear();
        }

        public override string GetTooltipText()
        {
            return $"<b>{Config.Name}</b> (Lv. {Level})\n" +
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