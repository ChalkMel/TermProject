using System.Collections.Generic;
using UnityEngine;

namespace Core.Effects.Visuals
{
    public class StatusEffectVisualPool : MonoBehaviour
    {
        public static StatusEffectVisualPool Instance { get; private set; }

        private readonly Dictionary<GameObject, Queue<PooledParticle>> _pools = new();
        private Transform _root;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _root = new GameObject("PooledParticles").transform;
            _root.SetParent(transform, false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public PooledParticle Spawn(GameObject prefab, Transform parent)
        {
            if (prefab == null || parent == null) return null;

            if (!_pools.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<PooledParticle>();
                _pools[prefab] = queue;
            }

            PooledParticle particle = queue.Count > 0 ? queue.Dequeue() : CreateNew(prefab);
            if (particle == null) return null;

            particle.transform.SetParent(parent, false);
            particle.transform.localPosition = Vector3.zero;
            particle.transform.localRotation = Quaternion.identity;
            particle.transform.localScale    = Vector3.one;
            return particle;
        }

        public void Return(PooledParticle particle)
        {
            if (particle == null) return;

            particle.transform.SetParent(_root, false);
            particle.gameObject.SetActive(false);

            var prefab = particle.Prefab;
            if (prefab == null) { Destroy(particle.gameObject); return; }

            if (!_pools.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<PooledParticle>();
                _pools[prefab] = queue;
            }
            queue.Enqueue(particle);
        }

        private PooledParticle CreateNew(GameObject prefab)
        {
            var go = Instantiate(prefab, _root);
            var particle = go.GetComponent<PooledParticle>();
            if (particle == null) particle = go.AddComponent<PooledParticle>();
            particle.SetPrefab(prefab);
            particle.OnFinished += Return;
            go.SetActive(false);
            return particle;
        }
    }
}