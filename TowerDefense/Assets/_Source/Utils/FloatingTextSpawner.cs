using Pool;
using UnityEngine;

namespace UI
{
    public class FloatingTextSpawner : MonoBehaviour
    {
        [SerializeField] private FloatingText prefab;
        [SerializeField] private bool randomizeXOffset = true;
        [SerializeField] private float xOffsetRange = 0.3f;

        [Header("Pool")]
        [SerializeField] private int maxPoolSize  = 30;
        [SerializeField] private int startPoolSize = 8;

        private static FloatingTextSpawner _instance;
        private ObjectPool<FloatingText> _pool;

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;

            if (prefab != null)
            {
                var factory = new Factory<FloatingText>(prefab);
                _pool = new ObjectPool<FloatingText>(factory, maxPoolSize, startPoolSize);
            }
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public static void Spawn(string text, Vector3 worldPos, Color color)
        {
            if (_instance == null || _instance._pool == null) return;
            if (!_instance._pool.TryGet(out var floatingText)) return;

            Vector3 offset = Vector3.zero;
            if (_instance.randomizeXOffset)
                offset.x = Random.Range(-_instance.xOffsetRange, _instance.xOffsetRange);

            floatingText.transform.SetParent(_instance.transform, worldPositionStays: false);
            floatingText.transform.position = worldPos + offset + Vector3.up * 0.2f;
            floatingText.Play(text, color);
        }

        public static void SpawnDamage(float damage, Vector3 worldPos)
            => Spawn($"-{Mathf.RoundToInt(damage)}", worldPos, Color.red);

        public static void SpawnGain(int amount, Vector3 worldPos)
            => Spawn($"+{amount}", worldPos, Color.green);
    }
}