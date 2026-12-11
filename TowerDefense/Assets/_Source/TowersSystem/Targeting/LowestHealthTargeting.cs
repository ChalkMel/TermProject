using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class LowestHealthTargeting : ITargetingStrategy
    {
        public string DisplayName => "Меньше ХП";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestHp = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                if (e.CurrentHealth < bestHp) { bestHp = e.CurrentHealth; best = e; }
            }
            return best;
        }
    }
}