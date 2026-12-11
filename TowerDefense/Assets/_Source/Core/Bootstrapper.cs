using Abilities;
using AcornSystem;
using BaseSystem;
using Core.Core;
using EnemySystem;
using LevelSystem;
using Resources;
using ResourceSystem;
using SoundSystem;
using TowersSystem;
using TowersSystem.BuildSystem;
using TowersSystem.Menu;
using UnityEngine;
using UnityEngine.Tilemaps;
using Utils;

namespace Core
{
  public class Bootstrapper : MonoBehaviour
  {
    [SerializeField] private TowerPlacementController placementController;
    [SerializeField] private TowerTooltip tooltip;
    [SerializeField] private CreditsView creditsView;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private AcornSpawner acornSpawner;
    [SerializeField] private AudioService audioService;
    [SerializeField] private GameFlowController gameFlow;
    [SerializeField] private MinigameHost minigameHost;
    [SerializeField] private EnemyPath enemyPath;
    [SerializeField] private Tutorial.TutorialController tutorial;
    [SerializeField] private TowerMenu towerMenu;

    [Header("Level / Difficulty")]
    [SerializeField] private Base baseRef;
    [SerializeField] private HeatSystem.HeatSystem heatSystem;
    
    [Header("Abilities")]
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private AbilityBar abilityBar;
    [SerializeField] private ManaView manaView;
    [SerializeField] private float maxMana = 100f;
 
    [SerializeField] private Tilemap towerTilemap;
    [SerializeField] private Tilemap roadTilemap;
    
    private Credits _credits;
    private Mana _mana;

    private PlacedTowerRegistry _registry;
    private TowerFactory _factory;
    private PlacementPreview _preview;
    private TowerInteractionController _interaction;
    private RangeIndicator _placementRange;
    

    private void Awake()
    {
      LevelConfig level = GameSession.CurrentLevel;
      DifficultyConfig difficulty = GameSession.CurrentDifficulty;

      SetupCredits(level, difficulty);
      SetupMusic(level);
      SetupMana(difficulty);
      
      if (level != null && level.IsTutorial)
      {
        enemySpawner.InitForTutorial(_credits, difficulty, _mana);
        _mana.Add(30);
        SetupTowerSystem(level);
        SetupBase(level, difficulty);
        SetupHeat(difficulty);
        SetupAbilities(level);

        tutorial.Init(_credits, enemySpawner, placementController,
          heatSystem, abilityController, Camera.main);
        tutorial.StartTutorial();
      }
      else
      {
        SetupEnemySystem(difficulty, level);
        SetupTowerSystem(level);
        SetupBase(level, difficulty);
        SetupHeat(difficulty);
        SetupAbilities(level);
        timeManager.Init(_credits, _mana);
        acornSpawner.Init(_credits, audioService, difficulty: difficulty);

        if (gameFlow != null)
        {
          gameFlow.Configure(level);
          gameFlow.RegisterPausable(heatSystem);
          gameFlow.RegisterPausable(abilityController);
          gameFlow.RegisterPausable(acornSpawner);
          gameFlow.RegisterPausable(placementController);
          gameFlow.RegisterPausable(enemySpawner);
        }
      }
    }

    private void SetupMusic(LevelConfig level)
    {
      if (audioService == null) return;
      var track = level != null ? level.BackgroundMusic : SoundType.MusicDay;
      audioService.PlayMusic(track);
    }
    
    private void SetupCredits(LevelConfig level, DifficultyConfig difficulty)
    {
      int starting = level != null ? level.StartingCredits : 120;
      float mult = difficulty?.StartingCreditsMultiplier ?? 1f;
      _credits = new Credits(Mathf.RoundToInt(starting * mult));
      creditsView.Init(_credits);
    }

    private void SetupMana(DifficultyConfig difficulty)
    {
      float manaMult = difficulty?.ManaGainMultiplier ?? 1f;
      _mana = new Mana(maxMana * manaMult);
      manaView?.Init(_mana);
    }
    
    private void SetupEnemySystem(DifficultyConfig difficulty, LevelConfig level)
    {
      enemySpawner.Init(_credits, difficulty, level?.WaveGroups, _mana, audioService);
    }

    private void SetupBase(LevelConfig level, DifficultyConfig difficulty)
    {
      if (baseRef == null) return;

      float health = (level != null && level.BaseHealth > 0f) ? level.BaseHealth : baseRef.MaxHealth;
      float mult = difficulty?.BaseHealthMultiplier ?? 1f;
      baseRef.ConfigureMaxHealth(health * mult);
    }

    private void SetupHeat(DifficultyConfig difficulty)
    {
      if (heatSystem == null) return;
      heatSystem.ApplyDifficulty(difficulty);
      heatSystem.SetAudio(audioService);
    }
    
    private void SetupAbilities(LevelConfig level)
    {
      if (abilityController == null) return;

      var levelAbilities = level != null ? level.Abilities : null;
      abilityController.Configure(_mana, baseRef, heatSystem, levelAbilities);

      abilityBar?.Init(abilityController, levelAbilities);
      if (levelAbilities is { Count: 0 })
      {
        if (abilityBar != null) 
          abilityBar.gameObject.SetActive(false);
        manaView.gameObject.SetActive(false);
      }
    }

    private void SetupTowerSystem(LevelConfig level)
    {
      _placementRange = new GameObject("PlacedRangeIndicator").AddComponent<RangeIndicator>();
      _placementRange.SetColor(new Color(1f, 1f, 0f, 0.6f));

      _registry = new PlacedTowerRegistry(towerTilemap);
      _factory  = new TowerFactory(towerTilemap, audioService, enemyPath, roadTilemap);
      _preview  = placementController.gameObject.AddComponent<PlacementPreview>();
      _interaction = new TowerInteractionController(_credits, tooltip, _placementRange, audioService);

      placementController.Initialize(_registry, _factory, _preview, _interaction, _credits, audioService);
      
      towerMenu.Init(level.Towers);
    }

    private void OnDestroy() => _interaction?.Dispose();
  }
}