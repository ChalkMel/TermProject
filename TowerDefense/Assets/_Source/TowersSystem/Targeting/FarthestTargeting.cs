using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class FarthestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Дальний";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestSqr = -1f;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                float sqr = ((Vector2)e.transform.position - towerPos).sqrMagnitude;
                if (sqr > bestSqr) { bestSqr = sqr; best = e; }
            }
            return best;
        }
    }
}