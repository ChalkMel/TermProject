using Core;
using UnityEngine;

namespace MiniGames.WolfAndEggs
{
    [CreateAssetMenu(fileName = "WolfAndEggsSettings",
        menuName = "Minigames/Wolf and Eggs Settings")]
    public class WolfAndEggsSettings : MinigameSettingsBase
    {
        [Header("Rules")]
        [SerializeField] private int startingScore  = 0;
        [SerializeField] private int startingHealth = 3;
        [SerializeField] private int maxHealth      = 5;
        [Tooltip("Цель по очкам для победы.")]
        [SerializeField] private int targetScore    = 10;

        public int StartingScore  => startingScore;
        public int StartingHealth => startingHealth;
        public int MaxHealth      => maxHealth;
        public int TargetScore    => targetScore;
    }
}