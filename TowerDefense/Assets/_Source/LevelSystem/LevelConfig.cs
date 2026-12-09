using System.Collections.Generic;
using Abilities;
using Core.Core;
using EnemySystem.WavesSystem.Config;
using SoundSystem;
using TowersSystem.Config;
using UnityEngine;
using UnityEngine.Serialization;

namespace LevelSystem
{
    [CreateAssetMenu(fileName = "NewLevelConfig", menuName = "Game/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; } = "Level";
        [field: SerializeField] public int LevelNumber { get; private set; } = 1;
        [field: SerializeField] public string SceneName { get; private set; }

        [Header("Economy")]
        [field: SerializeField] public int StartingCredits { get; private set; } = 120;
        [field: SerializeField] public List<TowerConfig> Towers { get; private set; }

        [Header("Defense")]
        [field: SerializeField] public float BaseHealth { get; private set; } = 100f;
        
        [field: SerializeField] public WaveGroups WaveGroups { get; private set; }
        [field: SerializeField] public LevelConfig NextLevel { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public Sprite LevelIcon { get; private set; }
        
        [Header("Abilities")]
        [Tooltip("Способности, доступные на этом уровне")]
        [field:SerializeField] public List<AbilityConfig> Abilities { get; private set; }= new List<AbilityConfig>();
        
        [Header("Audio")]
        [field: SerializeField] public SoundType BackgroundMusic { get; private set; } = SoundType.MusicDay;
        [field: SerializeField] public bool IsTutorial { get; private set; }
        
        [Header("MiniGame")]
        [field: SerializeField] public MinigameConfig LastWaveMinigame { get; private set; }
        

    }
}