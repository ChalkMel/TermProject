using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MiniGames.WolfAndEggs
{
    [Serializable]
    public class SpawnEntry
    {
        public FallingItemConfig Config;
        [Tooltip("Позиция X в мире, откуда упадёт предмет.")]
        public float XPosition = 0f;
        [Tooltip("Пауза перед спавном (от предыдущего предмета).")]
        public float DelayBefore = 0.5f;
    }

    public class EggSpawner : MonoBehaviour
    {
        [Header("Level Sequence (manual)")]
        [SerializeField] private List<SpawnEntry> sequence = new();
        [SerializeField] private bool loopSequence = false;
        [SerializeField] private float loopPause = 2f;

        [Header("Auto Generation")]
        [Tooltip("Если включено — sequence игнорируется, предметы спавнятся случайно.")]
        [SerializeField] private bool useAutoGeneration = false;
        [SerializeField] private List<FallingItemConfig> autoPool = new();
        [SerializeField] private Vector2 autoDelayRange = new(0.4f, 1.2f);
        [Tooltip("Сколько всего предметов сгенерировать за игру.")]
        [SerializeField] private int autoTotalItems = 30;

        [Header("Spawn Point")]
        [SerializeField] private float spawnY = 7f;
        [SerializeField] private Transform parent;
        [Tooltip("Рамки спавна по x")]
        [SerializeField] private Vector2 range;

        private Coroutine _routine;
        private bool _running;
        private int _activeItems;

        public event Action<FallingItem> OnItemCaught;
        public event Action<FallingItem> OnItemMissed;
        public event Action OnSequenceCompleted;

        private void Awake()
        {
            if (parent == null) parent = transform;
        }

        public void StartSpawning()
        {
            if (_running) return;

            bool hasManual = sequence.Count > 0;
            bool hasAuto   = useAutoGeneration && autoPool.Count > 0;

            if (!hasManual && !hasAuto) return;

            _running = true;
            _activeItems = 0;
            _routine = StartCoroutine(SpawnRoutine());
        }

        public void StopSpawning()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = null;
            _running = false;
        }

        private IEnumerator SpawnRoutine()
        {
            if (useAutoGeneration)
                yield return AutoSpawnRoutine();
            else
                yield return FixedSequenceRoutine();

            _running = false;
            _routine = null;
            TryComplete();
        }

        private IEnumerator FixedSequenceRoutine()
        {
            do
            {
                foreach (var entry in sequence)
                {
                    if (entry.Config == null) continue;
                    yield return new WaitForSeconds(entry.DelayBefore);
                    SpawnAt(entry.Config);
                }

                if (!loopSequence) break;
                yield return new WaitForSeconds(loopPause);
            } while (loopSequence);
        }

        private IEnumerator AutoSpawnRoutine()
        {
            if (autoPool.Count == 0) yield break;

            for (int i = 0; i < autoTotalItems; i++)
            {
                float delay = UnityEngine.Random.Range(autoDelayRange.x, autoDelayRange.y);
                yield return new WaitForSeconds(delay);

                var config = autoPool[UnityEngine.Random.Range(0, autoPool.Count)];
                if (config == null) continue;

                SpawnAt(config);
            }
        }

        private void SpawnAt(FallingItemConfig config)
        {
            var rand = UnityEngine.Random.Range(range.x, range.y);
            Vector3 pos = new Vector3(rand, spawnY, 0f);
            var go = Instantiate(config.Prefab, pos, Quaternion.identity, parent);

            var item = go.GetComponent<FallingItem>();
            if (item == null) { Destroy(go); return; }

            item.Initialize(config);
            item.OnCaught += HandleCaught;
            item.OnMissed += HandleMissed;

            _activeItems++;
        }

        private void HandleCaught(FallingItem item)
        {
            if (item != null) item.OnCaught -= HandleCaught;
            _activeItems--;
            OnItemCaught?.Invoke(item);
            TryComplete();
        }

        private void HandleMissed(FallingItem item)
        {
            if (item != null) item.OnMissed -= HandleMissed;
            _activeItems--;
            OnItemMissed?.Invoke(item);
            TryComplete();
        }

        private void TryComplete()
        {
            if (_running) return;
            if (_activeItems > 0) return;
            OnSequenceCompleted?.Invoke();
        }
    }
}