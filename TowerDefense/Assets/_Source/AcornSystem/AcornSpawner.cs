using System.Collections;
using System.Collections.Generic;
using Core.Core;
using LevelSystem;
using Resources;
using SoundSystem;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace AcornSystem
{
  public class AcornSpawner : MonoBehaviour, IGameplayPausable
  {
    [Header("Refs")]
    [SerializeField] private Tilemap spawnTilemap;
    [SerializeField] private Acorn acornPrefab;
    [SerializeField] private TileBase spawnMarkerTile;
    private Credits _credits;
    private DifficultyConfig _difficulty;

    [Header("Settings")]
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private int reward = 25;
    [SerializeField] private int maxAcorns = 3;

    private readonly List<Vector3Int> _spawnCells = new();
    private readonly List<Acorn> _activeAcorns = new();
    private IAudioService _audio;
    private bool _paused;

    public void PauseGameplay()  => _paused = true;
    public void ResumeGameplay() => _paused = false;

    public void Init(Credits credits, IAudioService audio, DifficultyConfig difficulty = null)
    {
      _credits = credits;
      _difficulty = difficulty;
      _audio = audio;
      CacheSpawnCells();

      if (_spawnCells.Count == 0) return;
      StartCoroutine(SpawnLoop());
    }

    private void CacheSpawnCells()
    {
      _spawnCells.Clear();
      if (spawnTilemap == null) return;

      spawnTilemap.CompressBounds();

      foreach (var pos in spawnTilemap.cellBounds.allPositionsWithin)
      {
        var tile = spawnTilemap.GetTile(pos);
        if (tile == null) continue;
        if (spawnMarkerTile != null && tile != spawnMarkerTile) continue;

        _spawnCells.Add(pos);
      }

      Debug.Log($"[AcornSpawner] Маркерных клеток: {_spawnCells.Count}");
    }

    private IEnumerator SpawnLoop()
    {
      float intervalMult = _difficulty?.AcornSpawnIntervalMultiplier ?? 1f;

      while (true)
      {
        yield return new WaitForSeconds(spawnInterval * intervalMult);
        while (_paused) yield return null;

        _activeAcorns.RemoveAll(a => a == null);

        if (_activeAcorns.Count < maxAcorns)
          SpawnAcorn();
      }
    }

    private void SpawnAcorn()
    {
      if (_spawnCells.Count == 0 || acornPrefab == null) return;

      Vector3Int cell = PickFreeCell();
      Vector3 worldPos = spawnTilemap.GetCellCenterWorld(cell);

      bool hasTile = spawnTilemap.HasTile(cell);
      var tile = spawnTilemap.GetTile(cell);
      Debug.Log($"[Acorn] cell={cell} hasTile={hasTile} tile={tile} world={worldPos}");

      if (!hasTile || tile == null)
        Debug.LogError("[Acorn] Спавн в клетке без видимого тайла! Чистить spawnTilemap или менять кэш.");
      

      var acorn = Instantiate(acornPrefab, worldPos, Quaternion.identity);

      float rewMult = _difficulty?.AcornRewardMultiplier ?? 1f;
      int scaledReward = Mathf.RoundToInt(reward * rewMult);

      acorn.Initialize(this, _credits, scaledReward, _audio);
      acorn.OnPickedUp += HandleAcornPickedUp;
      _activeAcorns.Add(acorn);
    }

    private Vector3Int PickFreeCell()
    {
      const int maxTries = 16;
      for (int i = 0; i < maxTries; i++)
      {
        var candidate = _spawnCells[Random.Range(0, _spawnCells.Count)];
        bool occupied = false;

        foreach (var a in _activeAcorns)
        {
          if (a == null) continue;
          if (spawnTilemap.WorldToCell(a.transform.position) == candidate)
          {
            occupied = true;
            break;
          }
        }

        if (!occupied) return candidate;
      }

      return _spawnCells[Random.Range(0, _spawnCells.Count)];
    }

    private void HandleAcornPickedUp(Acorn acorn)
    {
      if (acorn != null) acorn.OnPickedUp -= HandleAcornPickedUp;
      _activeAcorns.Remove(acorn);
    }
  }
}