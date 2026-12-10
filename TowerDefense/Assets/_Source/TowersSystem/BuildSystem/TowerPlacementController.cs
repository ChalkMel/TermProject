using System;
using Core.Core;
using Resources;
using SoundSystem;
using TowersSystem.Config;
using TowersSystem.Menu;
using TowersSystem.Runtimes;
using UI;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using Utils;

namespace TowersSystem.BuildSystem
{
    public class TowerPlacementController : MonoBehaviour, IGameplayPausable
    {
        [Header("Scene refs")]
        [SerializeField] private TowerMenu menu;
        [SerializeField] private Camera cam;
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private Tilemap roadTilemap; 
        private Credits _credits;

        [Header("Tooltip")]
        [SerializeField] private TowerTooltip tooltip;
        [SerializeField] private Vector3 tooltipScreenOffset = new Vector3(-100f, 0f, 0f);

        private PlacedTowerRegistry _registry;
        private TowerFactory _factory;
        private PlacementPreview _preview;
        private TowerInteractionController _interaction;
        private IAudioService _audio;
        private TowerRuntimeBase _hoveredTower;
        
        private TowerConfig _selectedConfig;
        private bool _canSellTowers = true;

        public void SetSellingEnabled(bool enabled)
        {
            _canSellTowers = enabled;
        }
        
        public event Action<TowerRuntimeBase> OnTowerPlaced;
        public event Action<TowerRuntimeBase> OnTowerUpgraded;
        public event Action<TowerRuntimeBase> OnTowerSold;
        public event Action<TowerConfig> OnTowerChosenFromMenu;
        public event Action OnPlacementCancelled;
        public event Action OnTooltipClosed;

        public void Initialize(
            PlacedTowerRegistry registry,
            TowerFactory factory,
            PlacementPreview preview,
            TowerInteractionController interaction,
            Credits credits,
            IAudioService audio)
        {
            _registry = registry;
            _factory = factory;
            _preview = preview;
            _interaction = interaction;
            _credits = credits;
            _audio = audio;
        }

        private void Awake()
        {
            menu.TowerChosen += OnTowerChosen;

            if (tooltip != null)
            {
                tooltip.SetBuilder(this);
                tooltip.Hide();
            }
        }

        private void OnDestroy()
        {
            menu.TowerChosen -= OnTowerChosen;
        }

        private void Update()
        {
            if (_selectedConfig != null) HandlePlacementUpdate();
            else HandleTooltipUpdate();
        }

        private void HandlePlacementUpdate()
        {
            Vector3Int cell = GetCellUnderMouse();
            Vector3 worldPos = tilemap.GetCellCenterWorld(cell);
            bool valid = CanPlace(cell);

            _preview.Show(_selectedConfig, worldPos, tilemap.cellSize, valid);

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (!valid) return;

                PlaceTower(_selectedConfig, cell);
            }
        }

        private void HandleTooltipUpdate()
        {
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                if (tooltip != null && tooltip.gameObject.activeSelf)
                {
                    _interaction.Hide();
                    OnTooltipClosed?.Invoke();
                }
                _hoveredTower = null;
                return;
            }
            
            TowerRuntimeBase hovered = null;
            if (_registry.TryGet(GetCellUnderMouse(), out var t) && t != null)
                hovered = t;

            if (hovered != _hoveredTower)
            {
                _hoveredTower = hovered;

                if (hovered != null) _interaction.ShowRangeOnly(hovered);
                else                 _interaction.HideRange();
            }
            
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (tooltip != null && tooltip.gameObject.activeSelf) _interaction.Hide();

                if (_registry.TryGet(GetCellUnderMouse(), out TowerRuntimeBase existing) && existing != null)
                    _interaction.Show(existing, GetTooltipScreenPos(existing.CellPosition));
            }
        }

        private bool CanPlace(Vector3Int cell)
        {
            if (_registry.Contains(cell)) return false;
            if (_credits.GetMoney() < _selectedConfig.Cost) return false;

            bool onRoad     = roadTilemap != null && roadTilemap.HasTile(cell);
            bool onObstacle = tilemap     != null && tilemap.HasTile(cell);

            bool isBlocker = _selectedConfig.Type == TowerType.Blocker;

            return isBlocker
                ? onRoad
                : (!onRoad && !onObstacle);
        }

        private void PlaceTower(TowerConfig config, Vector3Int cell)
        {
            if(config == null) return;
            if (_registry.Contains(cell)) return;
            if (!_credits.TrySpendMoney(config.Cost)) return;

            TowerRuntimeBase tower = _factory.Create(config, cell);
            if (tower == null) return;
            _registry.TryAdd(cell, tower);
            _audio?.Play(config.PlaceSound);
            OnTowerPlaced?.Invoke(tower);
            FloatingTextSpawner.SpawnDamage(config.Cost, tower.transform.position);
        }

        private void OnTowerChosen(TowerConfig config)
        {
            if (config == null) { CancelPlacement(); return; }

            _selectedConfig = config;
            if (tooltip != null && tooltip.gameObject.activeSelf) _interaction.Hide();
            OnTowerChosenFromMenu?.Invoke(config);
        }

        private void CancelPlacement()
        {
            if (_selectedConfig == null) return;

            _selectedConfig = null;
            _preview.Hide();
            menu.ClearSelection();
            OnPlacementCancelled?.Invoke();
        }

        private Vector3Int GetCellUnderMouse()
        {
            Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0f;
            return tilemap.WorldToCell(worldPos);
        }

        public bool UpgradeTower(TowerRuntimeBase tower)
        {
            if (!_interaction.TryUpgrade(tower)) return false;
            OnTowerUpgraded?.Invoke(tower);
            return true;
        }

        public void SellTower(TowerRuntimeBase tower)
        {
            if (!_canSellTowers) return;
            if (tower == null) return;

            _interaction.Sell(tower);
            _audio?.Play(tower.Config.SellSound);
            _registry.Remove(tower.CellPosition);
            _factory.Remove(tower);
            OnTowerSold?.Invoke(tower);
        }

        private Vector3 GetTooltipScreenPos(Vector3Int cell)
        {
            Vector3 worldPos = tilemap.GetCellCenterWorld(cell);
            return cam.WorldToScreenPoint(worldPos);
        }
        
        public void PauseGameplay()
        {
            enabled = false;
            foreach (var tower in _registry.All) tower.PauseGameplay();
        }

        public void ResumeGameplay()
        {
            enabled = true;
            foreach (var tower in _registry.All) tower.ResumeGameplay();
        }
        
        public void OpenTooltipFor(TowerRuntimeBase tower, Vector3 screenPos)
        {
            _interaction.Show(tower, screenPos);
        }
    }
}