using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class HighestHealthTargeting : ITargetingStrategy
    {
        public string DisplayName => "Больше ХП";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestHp = float.MinValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                if (e.CurrentHealth > bestHp) { bestHp = e.CurrentHealth; best = e; }
            }
            return best;
        }
    }
}