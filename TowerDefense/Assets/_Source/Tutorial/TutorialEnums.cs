namespace Tutorial
{
    public enum TutorialTargetType { None, Fullscreen, UI, World, LatestPlacedTower, End}

    public enum TutorialConditionType
    {
        ClickAnywhere,
        ClickOnTarget,
        Delay,
        TowerPlaced,
        TowerUpgraded,
        AcornPicked,
        EnemyDied,
        HeatMax,
        AbilityUsed,
        WaveCompleted,
    }

    public enum TutorialActionType { None, SpawnAcorns, SpawnSingleGoblin, SpawnWeakGoblins, EnableHeat, FreezeHeat, StartWave }
}