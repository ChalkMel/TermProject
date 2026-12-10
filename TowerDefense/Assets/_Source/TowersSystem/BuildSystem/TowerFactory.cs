using EnemySystem;
using SoundSystem;
using TowersSystem.Config;
using TowersSystem.Runtimes;
using UI;
using UnityEngine;
using UnityEngine.Tilemaps;
using Utils;

namespace TowersSystem.BuildSystem
{
  public class TowerFactory
  {
    private readonly Tilemap _tilemap;
    private readonly Tilemap _roadTilemap;
    private readonly IAudioService _audio;
    private readonly EnemyPath _path;

    public TowerFactory(Tilemap tilemap, IAudioService audio, EnemyPath path = null, Tilemap roadTilemap = null)
    {
      _tilemap = tilemap;
      _audio = audio;
      _path = path;
      _roadTilemap = roadTilemap;
    }

    public TowerRuntimeBase Create(TowerConfig config, Vector3Int cell)
    {
      var go = new GameObject($"Tower_{config.Name}");
      go.transform.position = _tilemap.GetCellCenterWorld(cell);

      var rb = go.AddComponent<Rigidbody2D>();
      rb.bodyType = RigidbodyType2D.Kinematic;

      var runtime = AddTowerComponent(go, config.Type);

      if (config.Type == TowerType.Blocker)
        AddBlockerVisual(go, config);
      else
        _tilemap.SetTile(cell, config.Tile);

      if (!(runtime is BlockerTowerRuntime))
        AddVisualOverlay(go, cell);

      runtime.Initialize(config, cell, _audio, _path);

      if (!(runtime is BlockerTowerRuntime))
      {
        var facing = go.AddComponent<TowerFacing>();
        facing.Initialize(_path, _tilemap, cell, _roadTilemap);
      }
      SetupRangeDetection(runtime);
      return runtime;
    }

    private void AddVisualOverlay(GameObject towerGo, Vector3Int cell)
    {
      var overlayGO = new GameObject("VisualOverlay");
      overlayGO.transform.SetParent(towerGo.transform, false);

      overlayGO.AddComponent<SpriteRenderer>();
      overlayGO.AddComponent<YSort>();
      var overlay = overlayGO.AddComponent<TowerVisualOverlay>();
      overlay.Init(_tilemap, cell);
      Puncher.Punch(overlayGO.transform);
    }

    private void AddBlockerVisual(GameObject go, TowerConfig config)
    {
      if (config.Tile == null || config.Tile.sprite == null) return;

      var sr = go.AddComponent<SpriteRenderer>();
      sr.sprite        = config.Tile.sprite;
      sr.sortingOrder  = 1;

      var s = config.Tile.sprite.bounds.size;
      sr.transform.localScale = new Vector3(
        s.x > 0 ? _tilemap.cellSize.x / s.x : 1f,
        s.y > 0 ? _tilemap.cellSize.y / s.y : 1f,
        1f);
    }

    private static void SetupRangeDetection(TowerRuntimeBase tower)
    {
      if (tower is BlockerTowerRuntime) return;

      var trigger = tower.gameObject.AddComponent<CircleCollider2D>();
      trigger.radius    = tower.Range;
      trigger.isTrigger = true;
      tower.gameObject.AddComponent<TowerRangeDetector>().Initialize(tower);
    }

    public void Remove(TowerRuntimeBase tower)
    {
      if (tower == null) return;

      if (!(tower is BlockerTowerRuntime))
      {
        _tilemap.SetTransformMatrix(tower.CellPosition, Matrix4x4.identity);
        _tilemap.SetTile(tower.CellPosition, null);
      }

      tower.OnBeforeDestroy();
      Object.Destroy(tower.gameObject);
    }

    private static TowerRuntimeBase AddTowerComponent(GameObject go, TowerType type) =>
      type switch
      {
        TowerType.Attacker => go.AddComponent<AttackerTowerRuntime>(),
        TowerType.Buffer => go.AddComponent<BufferTowerRuntime>(),
        TowerType.Slowdown => go.AddComponent<SlowdownTowerRuntime>(),
        TowerType.Stun => go.AddComponent<StunTowerRuntime>(),
        TowerType.Blocker => go.AddComponent<BlockerTowerRuntime>(),
        TowerType.Area => go.AddComponent<AreaTowerRuntime>(),
        _ => go.AddComponent<AttackerTowerRuntime>()
      };
  }
}