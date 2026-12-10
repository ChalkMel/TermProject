using UnityEngine;

namespace Utils
{
    public class YSort : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private float multiplier = 100f;
        [Tooltip("Если true — рассчитывается один раз и компонент отключается.")]
        [SerializeField] private bool staticSorting = true;

        private float _lastY = float.NaN;
        private int _lastOrder;

        private void Awake()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            if (staticSorting) ApplyOnce();
        }

        private void LateUpdate()
        {
            if (sr == null) return;

            float y = transform.position.y;
            if (y == _lastY) return;
            _lastY = y;

            int order = Mathf.RoundToInt(-y * multiplier);
            if (order == _lastOrder) return;
            _lastOrder = order;
            sr.sortingOrder = order;
        }
        
        public void MakeStatic()
        {
            ApplyOnce();
            enabled = false;
        }

        private void ApplyOnce()
        {
            if (sr == null) return;
            float y = transform.position.y;
            _lastY = y;
            _lastOrder = Mathf.RoundToInt(-y * multiplier);
            sr.sortingOrder = _lastOrder;
        }
    }
}