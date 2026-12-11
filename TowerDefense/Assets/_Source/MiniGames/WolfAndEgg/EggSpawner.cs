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
        public float XPosition = 0f;
        public float DelayBefore = 0.5f;
    }

    [Serializable]
    public class WeightedItem
    {
        public FallingItemConfig Config;
        [Min(0f)] public float Weight = 1f;
    }

    public class EggSpawner : MonoBehaviour
    {
        [Header("Auto Generation")]
        [SerializeField] private List<WeightedItem> autoPool = new();
        [SerializeField] private Vector2 autoDelayRange = new(0.4f, 1.2f);
        [SerializeField] private int autoTotalItems = 30;

        [Header("Spawn Point")]
        [SerializeField] private float spawnY = 7f;
        [SerializeField] private Transform parent;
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
            
            bool hasAuto = HasAnyValidWeight();

            if ( !hasAuto) return;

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
            yield return AutoSpawnRoutine();

            _running = false;
            _routine = null;
            TryComplete();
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