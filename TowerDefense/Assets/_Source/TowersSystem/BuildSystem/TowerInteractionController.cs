using DG.Tweening;
using Resources;
using SoundSystem;
using TowersSystem.Runtimes;
using UI;
using UnityEngine;
using UnityEngine.Tilemaps;
using Utils;
using Vector3 = UnityEngine.Vector3;

namespace TowersSystem.BuildSystem
{
  public class TowerInteractionController : System.IDisposable
  {
    private readonly Credits _credits;
    private readonly TowerTooltip _tooltip;
    private readonly RangeIndicator _range;
    private bool _disposed;
    private readonly IAudioService _audio;
    private Tween _punchTween;

    public TowerInteractionController(Credits credits, TowerTooltip tooltip, RangeIndicator range, IAudioService audio)
    {
      _credits = credits;
      _tooltip = tooltip;
      _range   = range;
      _audio   = audio;
      _tooltip.OnHidden += HandleTooltipHidden;
    }

    private void HandleTooltipHidden() => _range.Hide();

    public void Dispose()
    {
      if (_disposed) return;
      _disposed = true;
      _tooltip.OnHidden -= HandleTooltipHidden;
    }

    public void Show(TowerRuntimeBase tower, Vector3 screenPosOfTower)
    {
      _tooltip.Show(tower, screenPosOfTower);
      _range.Show(tower.transform.position, tower.Range);
      _audio?.Play(tower.Config.PlaceSound);
      PunchTower(tower);
    }

    public bool TryUpgrade(TowerRuntimeBase tower)
    {
      if (tower == null) return false;
      if (tower.IsMaxLevel) return false;
      if (!_credits.TrySpendMoney(tower.GetUpgradeCost())) return false;

      if (!tower.UpgradeTower())
      {
        _credits.AddMoney(tower.GetUpgradeCost());
        return false;
      }
      
      _tooltip.Show(tower, Camera.main.WorldToScreenPoint(tower.transform.position));
      _range.Show(tower.transform.position, tower.Range);
      _audio?.Play(tower.Config.UpgradeSound);
      PunchTower(tower);
      FloatingTextSpawner.SpawnDamage(tower.GetUpgradeCost(), tower.transform.position);
      return true;
    }

    public void Hide() => _tooltip.Hide();

    public void Sell(TowerRuntimeBase tower)
    {
      if (tower == null) return;
      PunchTower(tower);
      _credits.AddMoney(tower.GetSellPrice());
      _tooltip.Hide();
    }
    
    private void PunchTower(TowerRuntimeBase tower)
    {
      if (tower == null) return;

      Transform target = null;

      var overlay = tower.GetComponentInChildren<TowerVisualOverlay>();
      if (overlay != null) target = overlay.transform;
      else if (tower.GetComponent<SpriteRenderer>() != null) target = tower.transform;
      else return;

      target.DOKill();
      target.localScale = Vector3.one;
      Puncher.Punch(target.transform);
    }
    
    public void ShowRangeOnly(TowerRuntimeBase tower)
    {
      if (tower == null) return;
      if (_tooltip != null && _tooltip.gameObject.activeSelf) return;
      _range.Show(tower.transform.position, tower.Range);
    }

    public void HideRange()
    {
      if (_tooltip != null && _tooltip.gameObject.activeSelf) return;
      _range.Hide();
    }
  }
}