using System.Collections.Generic;
using EnemySystem;
using TowersSystem.Stats;
using UnityEngine;

namespace TowersSystem.Runtimes
{
    public class AreaTowerRuntime : AttackerTowerRuntime
    {
        private readonly Collider2D[] _buffer = new Collider2D[32];
        private readonly HashSet<EnemyRuntime> _hitEnemies = new();

        public float ExplosionRadius => Config.ExplosionRadius;

        protected override Color GizmoColor => new Color(1f, 0.55f, 0.1f);

        protected override void Shoot()
        {
            var target = CurrentTarget;
            if (target == null) return;

            Vector2 center = target.transform.position;

            ApplySplashDamage(center);
            SpawnExplosionVisual(center);
            ResetCooldown();
        }

        private void ApplySplashDamage(Vector2 center)
        {
            float dmg = Damage;   // = (Tower.Damage + levelBonus) * Status.Multiplier
            if (dmg <= 0f) return;

            _hitEnemies.Clear();

            int count = Physics2D.OverlapCircleNonAlloc(
                center, Config.ExplosionRadius, _buffer);

            for (int i = 0; i < count; i++)
            {
                var h = _buffer[i];
                if (h == null) continue;

                var enemy = h.GetComponentInParent<EnemyRuntime>();
                if (enemy == null || !enemy.IsAlive) continue;
                if (!_hitEnemies.Add(enemy)) continue;

                enemy.TakeDamage(dmg);
            }
        }

        private void SpawnExplosionVisual(Vector2 center)
        {
            if (Config.ExplosionVfxPrefab == null)
            {
                Debug.LogWarning("[AreaTower] ExplosionVfxPrefab не назначен в TowerConfig!");
                return;
            }

            var vfx = Instantiate(Config.ExplosionVfxPrefab, center, Quaternion.identity);

            var s = vfx.transform.localScale;
            s.x *= Config.ExplosionRadius * 2f;
            s.y *= Config.ExplosionRadius * 2f;
            vfx.transform.localScale = s;
            
            var particles = vfx.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].Clear();
                particles[i].Play();
            }

            Destroy(vfx, Config.ExplosionVfxLifetime);
        }

        public override string GetTooltipText()
        {
            return $"<b>{Config.Name}</b> (Ур. {Level})\n" +
                   $"Урон: {Damage:F1} (по области)\n" +
                   $"Радиус обзора: {Range:F1}\n" +
                   $"Радиус взрыва: {ExplosionRadius:F1}\n" +
                   $"Перезарядка: {Config.Cooldown * Status.GetMultiplier(TowerStat.AttackSpeed)}s";
        }

        public override string GetUpgradePreviewText()
        {
            float nextBonus  = LevelDamageBonus + Config.Damage * 0.3f;
            float nextDamage = (Config.Damage + nextBonus)
                               * Status.GetMultiplier(TowerStat.OutgoingDamage);
            float nextRange  = Range + level_range_bonus;

            return $"Урон:\n {Damage:F1} → <color={color}>{nextDamage:F1}</color>\n" +
                   $"Радиус:\n {Range:F1} → <color={color}>{nextRange:F1}</color>";
        }
    }
}