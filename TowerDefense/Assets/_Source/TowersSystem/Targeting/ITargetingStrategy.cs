using System.Collections.Generic;
using EnemySystem;
using UnityEngine;

namespace TowersSystem.Targeting
{
    public interface ITargetingStrategy
    {
        string DisplayName { get; }
        string Description { get; }
        
        EnemyRuntime SelectTarget(IReadOnlyList<EnemyRuntime> enemies, Vector2 towerPosition);
    }
}