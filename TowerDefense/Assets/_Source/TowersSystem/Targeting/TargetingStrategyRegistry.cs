using System.Collections.Generic;

namespace TowersSystem.Targeting
{
    public static class TargetingStrategyRegistry
    {
        public static readonly IReadOnlyList<ITargetingStrategy> All = new ITargetingStrategy[]
        {
            new ClosestTargeting(),
            new FarthestTargeting(),
            new HighestHealthTargeting(),
            new LowestHealthTargeting(),
            new FirstInPathTargeting(),
            new LastInPathTargeting(),
            new StrongestTargeting(),
            new WeakestTargeting(),
        };
    }
}