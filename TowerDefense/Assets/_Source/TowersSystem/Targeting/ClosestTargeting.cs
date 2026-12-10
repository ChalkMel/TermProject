using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public sealed class ClosestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Ближайший";
        public string Description => "Атакует ближайшего к башне врага.";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestSqr = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                float sqr = ((Vector2)e.transform.position - towerPos).sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = e; }
            }
            return best;
        }
    }

    public sealed class FarthestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Дальний";
        public string Description => "Атакует самого дальнего врага в радиусе.";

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

    public sealed class HighestHealthTargeting : ITargetingStrategy
    {
        public string DisplayName => "Больше ХП";
        public string Description => "Атакует врага с максимальным запасом здоровья.";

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

    public sealed class LowestHealthTargeting : ITargetingStrategy
    {
        public string DisplayName => "Меньше ХП";
        public string Description => "Атакует самого раненого врага.";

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

    public sealed class FirstInPathTargeting : ITargetingStrategy
    {
        public string DisplayName => "Первый на пути";
        public string Description => "Атакует врага, ближайшего к чайнику.";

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

    public sealed class LastInPathTargeting : ITargetingStrategy
    {
        public string DisplayName => "Последний на пути";
        public string Description => "Атакует врага, только что вошедшего на карту.";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            int bestIndex = int.MaxValue;
            float bestNextSqr = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive || e.Path == null) continue;

                int idx = e.CurrentPointIndex;
                Vector2 next = e.Path.GetNextPoint(idx);
                float sqr = ((Vector2)e.transform.position - next).sqrMagnitude;

                if (idx < bestIndex || (idx == bestIndex && sqr > bestNextSqr))
                {
                    bestIndex = idx;
                    bestNextSqr = sqr;
                    best = e;
                }
            }
            return best;
        }
    }

    public sealed class StrongestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Сильнейший";
        public string Description => "Атакует врага с наибольшим уроном.";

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

    public sealed class WeakestTargeting : ITargetingStrategy
    {
        public string DisplayName => "Слабейший";
        public string Description => "Атакует врага с наименьшим уроном.";

        public EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPos)
        {
            EnemyRuntime best = null;
            float bestDmg = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive) continue;
                if (e.Damage < bestDmg) { bestDmg = e.Damage; best = e; }
            }
            return best;
        }
    }
}