using System;
using System.Collections.Generic;
using Abilities;
using EnemySystem;
using EnemySystem.WavesSystem.Config;
using HeatSystem;
using Resources;
using SoundSystem;
using TowersSystem.BuildSystem;
using TowersSystem.Runtimes;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Tutorial
{
    public class TutorialController : MonoBehaviour
    {
        [Header("Steps")] [SerializeField] private List<TutorialStep> steps = new();

        [Header("UI")] [SerializeField] private TutorialMask mask;
        [SerializeField] private TutorialDialogView dialog;

        [Header("Prefabs for actions")] [SerializeField]
        private AcornSystem.Acorn acornPrefab;

        [SerializeField] private EnemyConfig goblinConfig;
        [SerializeField] private EnemyConfig weakGoblinConfig;

        [Header("Spawn points")] [SerializeField]
        private Transform acornSpawnRoot;

        [SerializeField] private Transform enemySpawnRoot;
        [SerializeField] private Transform tile;

        [Header("Tutorial wave")] [SerializeField]
        private WaveGroups tutorialWave;

        [SerializeField] private IAudioService audioService;

        private Credits _credits;
        private EnemySpawner _enemySpawner;
        private TowerPlacementController _towerPlacement;
        private HeatSystem.HeatSystem _heat;
        private AbilityController _abilities;
        private Camera _cam;

        private int _towerPlaced, _towerUpgraded, _acornPicked, _enemyDied, _abilityUsed, _waveCompleted;

        private int _baselinePlaced, _baselineUpgraded, _baselineAcorn, _baselineDied, _baselineAbility, _baselineWave;
        private bool _baselineHeatMax;
        private float _stepTime;
        private TowerRuntimeBase _lastPlacedTower;

        private int _stepIndex = -1;
        private bool _running;

        public void Init(Credits credits, EnemySpawner enemySpawner,
            TowerPlacementController towerPlacement, HeatSystem.HeatSystem heat,
            AbilityController abilities, Camera cam)
        {

            _credits = credits;
            _enemySpawner = enemySpawner;
            _towerPlacement = towerPlacement;
            _heat = heat;
            _abilities = abilities;
            _cam = cam;

            _towerPlacement.OnPlacementCancelled += HandlePlacementCancelled;
            _towerPlacement.OnTooltipClosed += HandleTooltipClosed;
        }


        private void Awake()
        {
            dialog.OnContinueRequested += Advance;
            Time.timeScale = 8f;

            _towerPlacement.OnTowerPlaced += t =>
            {
                _towerPlaced++;
                _lastPlacedTower = t;
            };
            _towerPlacement.OnTowerUpgraded += _ => _towerUpgraded++;
            _abilities.OnAbilityActivated += _ => _abilityUsed++;

            _heat.OnHeatChanged += (h, m) =>
            {
                if (h >= m - 0.01f) _baselineHeatMax = true;
            };

            mask.OnMaskClicked += () =>
            {
                if (_stepIndex < 0 || _stepIndex >= steps.Count) return;
                var c = steps[_stepIndex].Condition;
                if (c == TutorialConditionType.ClickAnywhere || c == TutorialConditionType.ClickOnTarget)
                    Advance();
            };
            _towerPlacement.OnTowerChosenFromMenu += _ =>
            {
                if (_stepIndex < 0 || _stepIndex >= steps.Count) return;
                var step = steps[_stepIndex];
                if (step.Condition == TutorialConditionType.TowerPlaced)
                    mask.ShowWorld(tile, 10);
            };
        }

        private void HandleTooltipShown(TowerRuntimeBase tower)
        {
            if (_stepIndex < 0 || _stepIndex >= steps.Count) return;
            var step = steps[_stepIndex];

            if (step.Condition == TutorialConditionType.TowerUpgraded)
                mask.Hide();
        }

        public void StartTutorial()
        {
            if (steps.Count == 0) return;
            _running = true;
            _towerPlacement.SetSellingEnabled(false);
            _heat.enabled = false;
            _stepIndex = -1;
            Advance();
        }

        private void Advance()
        {
            if (!_running) return;

            ExitCurrentStep();
            _stepIndex++;
            if (_stepIndex >= steps.Count)
            {
                Finish();
                return;
            }

            EnterStep(steps[_stepIndex]);
        }

        private void EnterStep(TutorialStep step)
        {
            if (step.Condition == TutorialConditionType.TowerUpgraded && _lastPlacedTower != null)
            {
                var screenPos = Camera.main.WorldToScreenPoint(_lastPlacedTower.transform.position);
                _towerPlacement.OpenTooltipFor(_lastPlacedTower, screenPos);
            }

            _baselinePlaced = _towerPlaced;
            _baselineUpgraded = _towerUpgraded;
            _baselineAcorn = _acornPicked;
            _baselineDied = _enemyDied;
            _baselineAbility = _abilityUsed;
            _baselineWave = _waveCompleted;
            _baselineHeatMax = false;
            _stepTime = 0f;

            if (step.PauseTime) Time.timeScale = 0f;

            ApplyAction(step);
            ApplyTarget(step);

            bool showButton = step.Condition == TutorialConditionType.ClickAnywhere
                              || step.Condition == TutorialConditionType.ClickOnTarget;

            dialog.Show(step.Message, showButton);

            if (step.Condition == TutorialConditionType.ClickOnTarget)
                mask.SetClickBlocker(true);
            else if (step.Condition == TutorialConditionType.ClickAnywhere)
                mask.SetClickBlocker(true);
            else
                mask.SetClickBlocker(false);
        }

        private void ExitCurrentStep()
        {
            if (_stepIndex < 0 || _stepIndex >= steps.Count) return;
            var step = steps[_stepIndex];
            if (step.PauseTime) Time.timeScale = 1f;
            dialog.Hide();
            mask.Hide();
        }

        private void Finish()
        {
            _running = false;
            Time.timeScale = 1f;
            _towerPlacement.SetSellingEnabled(true);
            mask.Hide();
            dialog.Hide();
        }

        private void ApplyTarget(TutorialStep step)
        {
            Debug.Log($"[Tutorial] TargetType={step.TargetType}, " +
                      $"lastTower={(_lastPlacedTower != null ? _lastPlacedTower.name : "NULL")}, " +
                      $"camMain={(Camera.main != null ? "OK" : "NULL")}, " +
                      $"worldTarget={(step.WorldTarget != null ? step.WorldTarget.name : "NULL")}");
            switch (step.TargetType)
            {
                case TutorialTargetType.Fullscreen: mask.ShowFullscreen(); break;
                case TutorialTargetType.UI: mask.ShowUI(step.UiTarget, step.Padding); break;
                case TutorialTargetType.World: mask.ShowWorld(step.WorldTarget, step.Padding); break;

                case TutorialTargetType.LatestPlacedTower:
                    if (_lastPlacedTower != null)
                        mask.ShowWorld(_lastPlacedTower.transform, step.Padding);
                    else
                        mask.ShowFullscreen();
                    break;

                case TutorialTargetType.End:
                    mask.HideOverlay();
                    dialog.Hide();
                    break;
                default: mask.ShowFullscreen(); break;

            }
        }

        private void ApplyAction(TutorialStep step)
        {
            switch (step.OnEnter)
            {
                case TutorialActionType.SpawnAcorns: SpawnAcorns(step.ActionParam); break;
                case TutorialActionType.SpawnSingleGoblin: SpawnGoblin(goblinConfig, false); break;
                case TutorialActionType.SpawnWeakGoblins: SpawnWeakGoblins(step.ActionParam); break;
                case TutorialActionType.EnableHeat: EnableHeat(step.ActionParam); break;
                case TutorialActionType.StartWave: StartTutorialWave(); break;
            }
        }

        private void SpawnAcorns(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = (acornSpawnRoot != null ? acornSpawnRoot.position : Vector3.zero)
                              + new Vector3(i * 1.5f, 0f, 0f);
                var a = Instantiate(acornPrefab, pos, Quaternion.identity);
                a.Initialize(null, _credits, 10, audioService);
                a.SetCallback(() => Destroy(a.gameObject));
                a.OnPickedUp += _ => _acornPicked++;
            }
        }

        private void SpawnGoblin(EnemyConfig cfg, bool weak)
        {
            if (cfg == null) return;
            Vector3 pos = enemySpawnRoot != null ? enemySpawnRoot.position : Vector3.zero;
            var e = _enemySpawner.SpawnTutorialEnemy(cfg, pos);
            if (e == null) return;
            e.OnEnemyDied += _ => _enemyDied++;
        }

        private void SpawnWeakGoblins(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = (enemySpawnRoot != null ? enemySpawnRoot.position : Vector3.zero)
                              + new Vector3(i * 1.2f, 0f, 0f);
                var e = _enemySpawner.SpawnTutorialEnemy(weakGoblinConfig ?? goblinConfig, pos);
                if (e == null) continue;
                e.OnEnemyDied += _ => _enemyDied++;
            }

            _enemySpawner.StartWithWaves(tutorialWave);
        }

        private void Update()
        {
            if (!_running || _stepIndex < 0 || _stepIndex >= steps.Count) return;
            var step = steps[_stepIndex];
            _stepTime += Time.unscaledDeltaTime;

            switch (step.Condition)
            {
                case TutorialConditionType.ClickAnywhere:
                case TutorialConditionType.ClickOnTarget:
                    return;

                case TutorialConditionType.Delay:
                    if (_stepTime >= step.Delay) Advance();
                    return;

                case TutorialConditionType.TowerPlaced:
                    if (_towerPlaced > _baselinePlaced) Advance();
                    return;

                case TutorialConditionType.TowerUpgraded:
                    if (_towerUpgraded > _baselineUpgraded) Advance();
                    return;

                case TutorialConditionType.AcornPicked:
                    if (_acornPicked > _baselineAcorn) Advance();
                    return;

                case TutorialConditionType.EnemyDied:
                    if (_enemyDied > _baselineDied) Advance();
                    return;

                case TutorialConditionType.HeatMax:
                    if (_heat.Heat >= _heat.MaxHeat - 0.01f) Advance();
                    return;

                case TutorialConditionType.AbilityUsed:
                    if (_abilityUsed > _baselineAbility) Advance();
                    return;

                case TutorialConditionType.WaveCompleted:
                    if (_waveCompleted > _baselineWave) Advance();
                    return;
            }
        }

        public void StartTutorialWave()
        {
            if (tutorialWave == null || _enemySpawner == null) return;
            _enemySpawner.OnWaveCompleted += _ => _waveCompleted++;
            _enemySpawner.StartWithWaves(tutorialWave);
        }

        public void EnableHeat(float decay)
        {
            if (_heat == null) return;
            _heat.enabled = true;
            _heat.SetDecay(decay);
        }

        public void FreezeHeat()
        {
            if (_heat == null) return;
            _heat.SetDecay(0f);
        }

        private void HandlePlacementCancelled()
        {
            if (!_running) return;
            if (_stepIndex < 0 || _stepIndex >= steps.Count) return;

            if (steps[_stepIndex].Condition != TutorialConditionType.TowerPlaced)
                return;

            ReturnToPreviousStep();
        }

        private void HandleTooltipClosed()
        {
            if (!_running) return;
            if (_stepIndex < 0 || _stepIndex >= steps.Count) return;

            if (steps[_stepIndex].Condition != TutorialConditionType.TowerUpgraded)
                return;

            ReturnToPreviousStep();
        }

        private void ReturnToPreviousStep()
        {
            if (!_running || steps.Count == 0)
                return;

            ExitCurrentStep();

            _stepIndex = Mathf.Max(0, _stepIndex - 1);

            EnterStep(steps[_stepIndex]);
        }

        private void OnDestroy()
        {
            if (dialog != null)
                dialog.OnContinueRequested -= Advance;

            if (_towerPlacement != null)
            {
                _towerPlacement.OnPlacementCancelled -= HandlePlacementCancelled;
                _towerPlacement.OnTooltipClosed -= HandleTooltipClosed;
            }
        }
    }
}