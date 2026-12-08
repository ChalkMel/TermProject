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

    [Serializable]
    public class WeightedItem
    {
        public FallingItemConfig Config;
        [Tooltip("Относительный шанс. Чем больше — тем чаще падает. 0 или меньше — не спавнится.")]
        [Min(0f)] public float Weight = 1f;
    }

    public class EggSpawner : MonoBehaviour
    {
        [Header("Level Sequence (manual)")]
        [SerializeField] private List<SpawnEntry> sequence = new();
        [SerializeField] private bool loopSequence = false;
        [SerializeField] private float loopPause = 2f;

        [Header("Auto Generation")]
        [Tooltip("Если включено — sequence игнорируется, предметы спавнятся случайно по весам.")]
        [SerializeField] private bool useAutoGeneration = false;
        [SerializeField] private List<WeightedItem> autoPool = new();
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
            bool hasAuto   = useAutoGeneration && HasAnyValidWeight();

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
            for (int i = 0; i < autoTotalItems; i++)
            {
                float delay = UnityEngine.Random.Range(autoDelayRange.x, autoDelayRange.y);
                yield return new WaitForSeconds(delay);

                var config = PickWeighted();
                if (config == null) continue;

                SpawnAt(config);
            }
        }

        /// <summary>
        /// Выбирает конфиг с учётом весов. Возвращает null, если пул пустой/невалидный.
        /// </summary>
        private FallingItemConfig PickWeighted()
        {
            float totalWeight = 0f;
            for (int i = 0; i < autoPool.Count; i++)
            {
                var entry = autoPool[i];
                if (entry == null || entry.Config == null) continue;
                if (entry.Weight <= 0f) continue;
                totalWeight += entry.Weight;
            }

            if (totalWeight <= 0f) return null;

            float roll = UnityEngine.Random.value * totalWeight;
            float acc = 0f;

            for (int i = 0; i < autoPool.Count; i++)
            {
                var entry = autoPool[i];
                if (entry == null || entry.Config == null) continue;
                if (entry.Weight <= 0f) continue;

                acc += entry.Weight;
                if (roll <= acc) return entry.Config;
            }

            // Фоллбек из-за погрешностей float — вернуть первый валидный.
            for (int i = 0; i < autoPool.Count; i++)
            {
                var entry = autoPool[i];
                if (entry != null && entry.Config != null && entry.Weight > 0f)
                    return entry.Config;
            }

            return null;
        }

        private bool HasAnyValidWeight()
        {
            for (int i = 0; i < autoPool.Count; i++)
            {
                var entry = autoPool[i];
                if (entry != null && entry.Config != null && entry.Weight > 0f)
                    return true;
            }
            return false;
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