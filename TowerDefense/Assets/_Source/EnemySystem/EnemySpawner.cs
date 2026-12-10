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
using Random = UnityEngine.Random;

namespace EnemySystem
{
    [Serializable]
    public class SpawnLocation
    {
        public Transform Point;
        public EnemyPath OverridePath;
    }

    public class EnemySpawner : MonoBehaviour, IGameplayPausable
    {
        private Credits _credits;
        private DifficultyConfig _difficulty;
        private Mana _mana;
        private IAudioService _audio;

        [Header("Waves")]
        [SerializeField] private WaveGroups waveGroups;

        [Header("Spawn Locations")]
        [SerializeField] private List<SpawnLocation> spawnLocations = new();

        [Header("Base")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private EnemyPath path;

        [Header("Refs")]
        [SerializeField] private Base baseRef;
        [SerializeField] private TextMeshProUGUI text;

        private int _currentWaveIndex;
        private bool _isSpawning;
        private Coroutine _currentWaveCoroutine;
        private bool _allWavesCompletedInvoked;
        private readonly Dictionary<EnemyConfig, ObjectPool<EnemyRuntime>> _enemyPools = new();

        private readonly List<EnemyRuntime> _aliveEnemies = new();
        private int _spawnedInWave;
        private int _killedInWave;
        private int _totalInWave;
        private bool _waveSpawnFinished;
        private bool _lastWaveResolved;
        private bool _lastWaveSpawned;

        public int KilledInWave => _killedInWave;
        public int TotalInWave  => _totalInWave;
        public int AliveInWave  => _aliveEnemies.Count;
        public int CurrentWaveIndex => _currentWaveIndex;

        public Action<int> OnWaveStarted;
        public Action<int> OnWaveCompleted;
        public Action OnAllWavesCompleted;
        public Action<int, int, int> OnWaveCountersChanged;
        public event Action OnLastWaveReached;

        public void Init(Credits credits,
            DifficultyConfig difficulty = null,
            WaveGroups overrideWaves = null,
            Mana mana = null,
            IAudioService audio = null)
        {
            _credits    = credits;
            _difficulty = difficulty;
            _mana       = mana;
            _audio      = audio;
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
            if (text != null) text.text = "Новая волна";

            if (_currentWaveIndex >= waveGroups.WaveCount)
            {
                CompleteAllWaves();
                return;
            }
            
            if (_currentWaveIndex == waveGroups.WaveCount - 1 && !_lastWaveResolved)
            {
                OnLastWaveReached?.Invoke();
                return;
            }
            
            if (_currentWaveIndex == waveGroups.WaveCount - 1 && _lastWaveSpawned) return;
            if (_currentWaveIndex == waveGroups.WaveCount - 1) _lastWaveSpawned = true;

            WaveConfig currentWave = waveGroups.GetWave(_currentWaveIndex);
            if (currentWave == null)
            {
                _currentWaveIndex++;
                SpawnNextWave();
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
                if (g.Enemy != null) total += g.Count;
            return total;
        }

        private IEnumerator SpawnWaveRoutine(WaveConfig currentWave)
        {
            float pacing = _difficulty?.WavePacingMultiplier ?? 1f;
            yield return new WaitForSeconds(currentWave.Delay * pacing);

            foreach (EnemyGroup group in currentWave.Groups)
            {
                if (group.Enemy == null) continue;
                
                if (!PickLocation(Random.Range(0, spawnLocations.Count +1), out Transform point, out EnemyPath groupPath))
                    continue;

                for (int i = 0; i < group.Count; i++)
                {
                    SpawnEnemyAt(group.Enemy, point.position, groupPath);
                    if (i < group.Count - 1)
                        yield return new WaitForSeconds(group.Interval * pacing);
                }
            }

            _waveSpawnFinished = true;
            _currentWaveCoroutine = null;
        }
        
        private bool PickLocation(int index, out Transform point, out EnemyPath outPath)
        {
            spawnLocations.RemoveAll(l => l == null || l.Point == null);

            if (spawnLocations.Count > 0)
            {
                var loc = (index >= 0 && index < spawnLocations.Count)
                    ? spawnLocations[index]
                    : spawnLocations[UnityEngine.Random.Range(0, spawnLocations.Count)];

                point   = loc.Point;
                outPath = loc.OverridePath != null ? loc.OverridePath : path;
                return point != null;
            }

            point   = spawnPoint;
            outPath = path;
            return point != null;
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
        
        private EnemyRuntime GetFromPool(EnemyConfig cfg)
        {
            if (cfg == null || cfg.Prefab == null) return null;

            if (!_enemyPools.TryGetValue(cfg, out var pool))
            {
                var prefabComp = cfg.Prefab.GetComponent<EnemyRuntime>();
                if (prefabComp == null) return null;

                var factory = new Factory<EnemyRuntime>(prefabComp);
                pool = new ObjectPool<EnemyRuntime>(factory, maxPoolSize: 32, startPoolSize: 4);
                _enemyPools[cfg] = pool;
            }

            return pool.TryGet(out var enemy) ? enemy : null;
        }

        private void SpawnEnemyAt(EnemyConfig enemyConfig, Vector3 position, EnemyPath enemyPath)
        {
            var enemyRuntime = GetFromPool(enemyConfig);
            if (enemyRuntime == null) return;

            enemyRuntime.transform.position = position;
            enemyRuntime.transform.rotation = Quaternion.identity;

            enemyRuntime.Initialize(enemyConfig, enemyPath, _credits, baseRef, _difficulty, _mana, _audio);
            enemyRuntime.OnEnemyDied        += HandleEnemyDied;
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
            enemy.OnEnemyDied        -= HandleEnemyDied;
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
            _credits    = credits;
            _difficulty = difficulty;
            _mana       = mana;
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
            e.Initialize(config, path, _credits, baseRef, _difficulty, _mana, _audio);
            return e;
        }
    }
}