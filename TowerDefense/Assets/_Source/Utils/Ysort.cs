using UnityEngine;

namespace Utils
{
    public class YSort : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private float multiplier = 100f;
        
        
        private float _lastY = float.NaN;
        private int _lastOrder;

        private void Awake()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
        }
        

        private void LateUpdate()
        {
            if (sr == null) return;

            float y = transform.position.y;
            if (Mathf.Approximately(y, _lastY)) return;
            _lastY = y;

            int order = Mathf.RoundToInt(-y * multiplier);
            if (order == _lastOrder) return;
            _lastOrder = order;
            sr.sortingOrder = order;
        }
    }
}