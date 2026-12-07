using EnemySystem;
using SoundSystem;
using TowersSystem.Config;
using TowersSystem.Runtimes;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TowersSystem.BuildSystem
{
  public class TowerFactory
  {
    private readonly Tilemap _tilemap;
    private readonly IAudioService _audio;
    private readonly EnemyPath _path;

    public TowerFactory(Tilemap tilemap, IAudioService audio, EnemyPath path = null)
    {
      _tilemap = tilemap;
      _audio = audio;
      _path = path;
    }

    public TowerRuntimeBase Create(TowerConfig config, Vector3Int cell)
    {
      _tilemap.SetTile(cell, config.Tile);

      var go = new GameObject($"Tower_{config.Name}");
      go.transform.position = _tilemap.GetCellCenterWorld(cell);

      var rb = go.AddComponent<Rigidbody2D>();
      rb.bodyType = RigidbodyType2D.Kinematic;

      var runtime = AddTowerComponent(go, config.Type);
      runtime.Initialize(config, cell, _audio, _path);
      
      var facing = go.AddComponent<TowerFacing>();
      facing.Initialize(_path, _tilemap, cell);
      
      SetupRangeDetection(runtime);
      
      return runtime;
    }

    private static TowerRuntimeBase AddTowerComponent(GameObject go, TowerType type) =>
      type switch
      {
        TowerType.Attacker => go.AddComponent<AttackerTowerRuntime>(),
        TowerType.Buffer   => go.AddComponent<BufferTowerRuntime>(),
        TowerType.Slowdown => go.AddComponent<SlowdownTowerRuntime>(),
        TowerType.Stun     => go.AddComponent<StunTowerRuntime>(),
        _                  => go.AddComponent<AttackerTowerRuntime>()
      };

    private static void SetupRangeDetection(TowerRuntimeBase tower)
    {
      var trigger = tower.gameObject.AddComponent<CircleCollider2D>();
      trigger.radius = tower.Range;
      trigger.isTrigger = true;
      tower.gameObject.AddComponent<TowerRangeDetector>().Initialize(tower);
    }

    public void Remove(TowerRuntimeBase tower)
    {
      if (tower == null) return;

      _tilemap.SetTransformMatrix(tower.CellPosition, Matrix4x4.identity);
      _tilemap.SetTile(tower.CellPosition, null);
      tower.OnBeforeDestroy();
      Object.Destroy(tower.gameObject);
    }
  }
}