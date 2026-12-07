using System;
using System.Collections;
using System.Collections.Generic;
using Resources;
using BaseSystem;
using Core.Core;
using EnemySystem.WavesSystem.Config;
using LevelSystem;
using ResourceSystem;
using SoundSystem;
using TMPro;
using UnityEngine;

namespace EnemySystem
{
  public class EnemySpawner : MonoBehaviour, IGameplayPausable
  {
    private Credits _credits;
    private DifficultyConfig _difficulty;
    private Mana _mana;

    [SerializeField] private WaveGroups waveGroups;
    [SerializeField] private EnemyPath path;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Base baseRef;
    [SerializeField] private TextMeshProUGUI text;

    private int _currentWaveIndex;
    private bool _isSpawning;
    private Coroutine _currentWaveCoroutine;
    private bool _allWavesCompletedInvoked;
    private IAudioService _audio;

    private readonly List<EnemyRuntime> _aliveEnemies = new();
    private int _spawnedInWave;
    private int _killedInWave;
    private int _totalInWave;
    private bool _waveSpawnFinished;
    private bool _lastWaveResolved;

    public int KilledInWave => _killedInWave;
    public int TotalInWave => _totalInWave;
    public int AliveInWave => _aliveEnemies.Count;
    public int CurrentWaveIndex => _currentWaveIndex;

    public Action<int> OnWaveStarted;
    public Action<int> OnWaveCompleted;
    public Action OnAllWavesCompleted;
    public Action<int, int, int> OnWaveCountersChanged;
    private bool _lastWaveSpawned;
    public event Action OnLastWaveReached;

    public void Init(Credits credits,
      DifficultyConfig difficulty = null,
      WaveGroups overrideWaves = null,
      Mana mana = null,
      IAudioService audio = null)
    {
      _credits = credits;
      _difficulty = difficulty;
      _mana = mana;
      _audio = audio;
      if (overrideWaves != null) waveGroups = overrideWaves;
      StartSpawning();
    }

    private void StartSpawning()
    {
      if (waveGroups == null || waveGroups.WaveCount == 0) return;

      _currentWaveIndex = 0;
      _isSpawning = true;
      _allWavesCompletedInvoked = false;
      SpawnNextWave();
      OnWaveCountersChanged?.Invoke(_killedInWave, _totalInWave, _currentWaveIndex + 1);
    }

    public void StopSpawning()
    {
      _isSpawning = false;
      if (_currentWaveCoroutine != null)
      {
        StopCoroutine(_currentWaveCoroutine);
        _currentWaveCoroutine = null;
      }
    }

    private void SpawnNextWave()
    {
      if (!_isSpawning) return;

      text.text = "New Wave";

      if (_currentWaveIndex >= waveGroups.WaveCount)
      {
        CompleteAllWaves();
        return;
      }

      if (_currentWaveIndex == waveGroups.WaveCount - 1)
      {
        if (!_lastWaveResolved)
        {
          OnLastWaveReached?.Invoke();
          return;
        }

        if (_lastWaveSpawned) return;
        _lastWaveSpawned = true;
      }

      WaveConfig currentWave = waveGroups.GetWave(_currentWaveIndex);
      if (_currentWaveIndex == waveGroups.WaveCount - 1 && !_lastWaveResolved)
      {
        OnLastWaveReached?.Invoke();
        return;
      }

      _aliveEnemies.Clear();
      _spawnedInWave = 0;
      _killedInWave = 0;
      _waveSpawnFinished = false;

      _totalInWave = CountEnemiesInWave(currentWave);
      OnWaveCountersChanged?.Invoke(_killedInWave, _totalInWave, _currentWaveIndex + 1);
      OnWaveStarted?.Invoke(_currentWaveIndex);

      _currentWaveCoroutine = StartCoroutine(SpawnWaveRoutine(currentWave));
    }

    public void ResolveLastWave(bool skipLastWave)
    {
      if (_lastWaveResolved) return;
      _lastWaveResolved = true;

      if (skipLastWave)
      {
        _currentWaveIndex = waveGroups.WaveCount;
        CompleteAllWaves();
        return;
      }

      _isSpawning = true;
      SpawnNextWave();
    }

    private static int CountEnemiesInWave(WaveConfig wave)
    {
      int total = 0;
      foreach (EnemyGroup g in wave.Groups)
        if (g.Enemy != null)
          total += g.Count;
      return total;
    }

    private IEnumerator SpawnWaveRoutine(WaveConfig currentWave)
    {
      float pacing = _difficulty?.WavePacingMultiplier ?? 1f;

      yield return new WaitForSeconds(currentWave.Delay * pacing);

      foreach (EnemyGroup group in currentWave.Groups)
      {
        if (group.Enemy == null) continue;

        for (int i = 0; i < group.Count; i++)
        {
          SpawnEnemy(group.Enemy);
          if (i < group.Count - 1)
            yield return new WaitForSeconds(group.Interval * pacing);
        }
      }

      _waveSpawnFinished = true;
      _currentWaveCoroutine = null;
    }

    private void Update()
    {
      if (!_isSpawning) return;

      if (_waveSpawnFinished && _aliveEnemies.Count == 0)
      {
        _waveSpawnFinished = false;
        OnWaveCompleted?.Invoke(_currentWaveIndex);
        _currentWaveIndex++;
        SpawnNextWave();
      }
    }

    private void CompleteAllWaves()
    {
      if (_allWavesCompletedInvoked) return;
      _allWavesCompletedInvoked = true;
      _isSpawning = false;
      OnAllWavesCompleted?.Invoke();
    }

    private void SpawnEnemy(EnemyConfig enemyConfig)
    {
      if (enemyConfig == null || enemyConfig.Prefab == null) return;
      if (spawnPoint == null) return;

      var enemyObj = Instantiate(enemyConfig.Prefab, spawnPoint.position, Quaternion.identity);
      EnemyRuntime enemyRuntime = enemyObj.GetComponent<EnemyRuntime>();
      if (enemyRuntime == null) return;

      enemyRuntime.Initialize(enemyConfig, path, _credits, baseRef, _difficulty, _mana, _audio);
      enemyRuntime.OnEnemyDied += HandleEnemyDied;
      enemyRuntime.OnEnemyReachedBase += HandleEnemyReachedBase;

      _aliveEnemies.Add(enemyRuntime);
      _spawnedInWave++;
    }

    private void HandleEnemyDied(EnemyRuntime enemy)
    {
      Unsubscribe(enemy);
      _killedInWave++;
      OnWaveCountersChanged?.Invoke(_killedInWave, _totalInWave, _currentWaveIndex + 1);
    }

    private void HandleEnemyReachedBase(EnemyRuntime enemy)
    {
      _killedInWave++;
      OnWaveCountersChanged?.Invoke(_killedInWave, _totalInWave, _currentWaveIndex + 1);
      Unsubscribe(enemy);
    }

    private void Unsubscribe(EnemyRuntime enemy)
    {
      if (enemy == null) return;
      enemy.OnEnemyDied -= HandleEnemyDied;
      enemy.OnEnemyReachedBase -= HandleEnemyReachedBase;
      _aliveEnemies.Remove(enemy);
    }

    public void PauseGameplay()
    {
      StopSpawning();
      foreach (var e in _aliveEnemies) e?.Pause();
    }

    public void ResumeGameplay()
    {
      foreach (var e in _aliveEnemies) e?.Resume();
    }
    
    public void InitForTutorial(Credits credits, DifficultyConfig difficulty, Mana mana)
    {
      _credits = credits; _difficulty = difficulty; _mana = mana;
    }

    public void StartWithWaves(WaveGroups waves)
    {
      if (waves == null) return;
      waveGroups = waves;
      _isSpawning = false;
      StartSpawning();
    }

    public EnemyRuntime SpawnTutorialEnemy(EnemyConfig config, Vector3 position)
    {
      if (config == null || config.Prefab == null) return null;
      var go = Instantiate(config.Prefab, position, Quaternion.identity);
      var e = go.GetComponent<EnemyRuntime>();
      if (e == null) { Destroy(go); return null; }
      e.Initialize(config, path, _credits, baseRef, _difficulty, _mana);
      return e;
    }
  }
}