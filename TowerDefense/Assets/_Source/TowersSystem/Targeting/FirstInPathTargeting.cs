using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class FirstInPathTargeting : ITargetingStrategy
    {
        public string DisplayName => "Ближе к базе";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            int bestIndex = -1;
            float bestNextSqr = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive || e.Path == null) continue;

                int idx = e.CurrentPointIndex;
                Vector2 next = e.Path.GetNextPoint(idx);
                float sqr = ((Vector2)e.transform.position - next).sqrMagnitude;

                if (idx > bestIndex || (idx == bestIndex && sqr < bestNextSqr))
                {
                    bestIndex = idx;
                    bestNextSqr = sqr;
                    best = e;
                }
            }
            return best;
        }
    }
}