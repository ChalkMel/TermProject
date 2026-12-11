using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class StrongestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Сильнейший";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestDmg = float.MinValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                if (e.Damage > bestDmg) { bestDmg = e.Damage; best = e; }
            }
            return best;
        }
    }
}