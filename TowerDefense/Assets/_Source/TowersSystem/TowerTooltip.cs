using System;
using System.Text;
using Core.Effects;
using TMPro;
using TowersSystem.BuildSystem;
using TowersSystem.Runtimes;
using UnityEngine;
using UnityEngine.UI;

namespace TowersSystem
{
  public class TowerTooltip : MonoBehaviour
  {
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private TextMeshProUGUI upgradeCostText;
    [SerializeField] private TextMeshProUGUI sellPriceText;
    [SerializeField] private TextMeshProUGUI upgradePreviewText;
    [SerializeField] private TextMeshProUGUI effectsText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button sellButton;

    [Header("Positioning")]
    [Tooltip("Смещение панели относительно экранной точки башни (в пикселях UI).")]
    [SerializeField] private Vector2 screenOffset = new Vector2(-120f, 0f);
    [SerializeField] private float screenEdgePadding = 8f;

    private RectTransform _rect;
    private RectTransform _canvasRect;
    private Canvas _canvas;
    private Camera _uiCamera;
    private string _lastEffects = "";

    private TowerRuntimeBase _currentTower;
    private TowerPlacementController _builder;

    public Action OnHidden;
    public event Action<TowerRuntimeBase> OnShown;

    private void Awake()
    {
      _rect = transform as RectTransform;
      _canvas = GetComponentInParent<Canvas>();
      if (_canvas != null)
      {
        _canvasRect = _canvas.transform as RectTransform;
        if (_canvas.renderMode != RenderMode.ScreenSpaceOverlay)
          _uiCamera = _canvas.worldCamera;
      }

      upgradeButton.onClick.AddListener(OnUpgradeClicked);
      sellButton.onClick.AddListener(OnSellClicked);
      Hide();
    }

    public void SetBuilder(TowerPlacementController builder) => _builder = builder;

    private Vector2 _lastScreenPos; 
    private bool _hasLastScreenPos;
    
    public void Show(TowerRuntimeBase tower, Vector2 screenPosOfTower)
    {
        _currentTower = tower;
        gameObject.SetActive(true);

        infoText.text        = tower.GetTooltipText();
        upgradeCostText.text = tower.IsMaxLevel ? "МАКС" : $"Улучшить: {tower.GetUpgradeCost()}";
        sellPriceText.text   = $"Продать: {tower.GetSellPrice()}";

        upgradeButton.interactable = !tower.IsMaxLevel;

        HideUpgradePreview();
        _lastScreenPos = screenPosOfTower;
        _hasLastScreenPos = true;

        ApplyEffects(tower);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
        PositionNearScreenPoint(screenPosOfTower);
        OnShown?.Invoke(tower);
    }

public void ShowUpgradePreview()
{
    if (_currentTower == null) return;
    if (_currentTower.IsMaxLevel) return;
    if (upgradePreviewText == null) return;

    string preview = _currentTower.GetUpgradePreviewText();
    if (string.IsNullOrEmpty(preview))
    {
        upgradePreviewText.gameObject.SetActive(false);
        return;
    }

    upgradePreviewText.gameObject.SetActive(true);
    upgradePreviewText.text = "<i>СЛЕДУЮЩИЙ УРОВЕНЬ:</i>\n" + preview;
    
    LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
    if (_hasLastScreenPos) PositionNearScreenPoint(_lastScreenPos);
}

public void HideUpgradePreview()
{
    if (_rect == null)
    {
        _rect = transform as RectTransform;
        if (_rect == null) return;
    }
    if (upgradePreviewText == null) return;

    bool wasActive = upgradePreviewText.gameObject.activeSelf;
    if (wasActive) upgradePreviewText.gameObject.SetActive(false);

  
    if (wasActive)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
        if (_hasLastScreenPos) PositionNearScreenPoint(_lastScreenPos);
    }
}

public void Hide()
{
    bool wasVisible = gameObject.activeSelf;
    _currentTower = null;
    _hasLastScreenPos = false;
    _lastEffects = "";

    if (effectsText != null)
    {
        effectsText.text = "";
        effectsText.gameObject.SetActive(false);
    }

    HideUpgradePreview();
    gameObject.SetActive(false);
    if (wasVisible) OnHidden?.Invoke();
}

    private void PositionNearScreenPoint(Vector2 screenPosOfTower)
    {
      if (_rect == null || _canvasRect == null) return;
      
      RectTransformUtility.ScreenPointToLocalPointInRectangle(
        _canvasRect, screenPosOfTower, _uiCamera, out Vector2 localPoint);
      
      Vector2 desired = localPoint + screenOffset;
      
      Vector2 canvasSize  = _canvasRect.rect.size;
      Vector2 canvasPivot = _canvasRect.pivot;
      float minX = -canvasSize.x * canvasPivot.x + screenEdgePadding;
      float maxX =  canvasSize.x * (1f - canvasPivot.x) - screenEdgePadding;
      float minY = -canvasSize.y * canvasPivot.y + screenEdgePadding;
      float maxY =  canvasSize.y * (1f - canvasPivot.y) - screenEdgePadding;
      
      Vector2 panelSize = _rect.rect.size;
      Vector2 panelPivot = _rect.pivot;

      float px = Mathf.Clamp(desired.x,
                             minX + panelSize.x * panelPivot.x,
                             maxX - panelSize.x * (1f - panelPivot.x));
      float py = Mathf.Clamp(desired.y,
                             minY + panelSize.y * panelPivot.y,
                             maxY - panelSize.y * (1f - panelPivot.y));
      
      _rect.anchoredPosition = new Vector2(px, py);
    }
    
    private void DrawUpgradePreview(TowerRuntimeBase tower)
    {
        if (upgradePreviewText == null) return;

        if (tower.IsMaxLevel)
        {
          upgradePreviewText.gameObject.SetActive(true);
          upgradePreviewText.text = "Максимальный уровень";
          return;
        }

        string preview = tower.GetUpgradePreviewText();
        if (string.IsNullOrEmpty(preview))
        {
          upgradePreviewText.gameObject.SetActive(false);
          return;
        }

        upgradePreviewText.gameObject.SetActive(true);
        upgradePreviewText.text = "Следующий уровень:\n" + preview;
      }

    private void OnUpgradeClicked()
    {
      if (_currentTower != null && _builder != null)
        _builder.UpgradeTower(_currentTower);
    }

    private void OnSellClicked()
    {
      if (_currentTower != null && _builder != null)
      {
        _builder.SellTower(_currentTower);
        Hide();
      }
    }
    
    private void LateUpdate()
    {
        if (_currentTower == null || _rect == null) return;
        if (_currentTower.Status == null) return;

        string newEffects = BuildEffectsBlock(_currentTower);
        if (newEffects == _lastEffects) return;
        _lastEffects = newEffects;

        if (infoText != null) infoText.text = _currentTower.GetTooltipText();
        ApplyEffectsText(newEffects);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
        if (_hasLastScreenPos) PositionNearScreenPoint(_lastScreenPos);
    }
    
    private void ApplyEffects(TowerRuntimeBase tower)
    {
        _lastEffects = BuildEffectsBlock(tower);
        ApplyEffectsText(_lastEffects);
    }

    private void ApplyEffectsText(string text)
    {
        if (effectsText == null) return;

        bool has = !string.IsNullOrEmpty(text);
        effectsText.gameObject.SetActive(has);
        if (has) effectsText.text = text;
    }
    
    private static string BuildEffectsBlock(TowerRuntimeBase tower)
    {
        if (tower == null || tower.Status == null) return "";

        var sb = new StringBuilder(128);
        foreach (var effect in tower.Status.GetActiveEffects())
        {
            if (effect is not IDescribableEffect d) continue;
            string text = d.GetDisplayText();
            if (string.IsNullOrEmpty(text)) continue;

            if (sb.Length == 0) sb.AppendLine().AppendLine("<b>Эффекты:</b>");
            sb.AppendLine($"- {text}");
        }
        return sb.ToString().TrimEnd();
    }

  }
}