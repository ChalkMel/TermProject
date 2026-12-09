using UnityEngine;

namespace UI
{
    public class FloatingTextSpawner : MonoBehaviour
    {
        [SerializeField] private FloatingText prefab;
        [SerializeField] private bool randomizeXOffset = true;
        [SerializeField] private float xOffsetRange = 0.3f;

        private static FloatingTextSpawner _instance;

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public static void Spawn(string text, Vector3 worldPos, Color color)
        {
            if (_instance == null || _instance.prefab == null) return;

            Vector3 offset = Vector3.zero;
            if (_instance.randomizeXOffset)
                offset.x = Random.Range(-_instance.xOffsetRange, _instance.xOffsetRange);

            var go = Instantiate(_instance.prefab, worldPos + offset + Vector3.up * 0.2f, Quaternion.identity, _instance.transform);
            go.Play(text, color);
        }

        public static void SpawnDamage(float damage, Vector3 worldPos)
            => Spawn($"-{Mathf.RoundToInt(damage)}", worldPos, Color.red);

        public static void SpawnGain(int amount, Vector3 worldPos)
            => Spawn($"+{amount}", worldPos, Color.green);
    }
}