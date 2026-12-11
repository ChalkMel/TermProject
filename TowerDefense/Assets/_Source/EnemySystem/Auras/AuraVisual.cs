using Core.Input;
using UnityEngine;

namespace EnemySystem.Auras
{
    [RequireComponent(typeof(EnemyAuraEmitter))]
    public class AuraVisual : MonoBehaviour
    {
        [Tooltip("Спрайт-кружок")]
        [SerializeField] private SpriteRenderer ringRenderer;

        [Tooltip("Цвет кольца с альфой")]
        [SerializeField] private Color ringColor = new(1f, 0.7f, 0.2f, 0.25f);

        private EnemyRuntime _enemy;
        private bool _isHovered;
        private bool _forced;

        private void Awake()
        {
            if (ringRenderer == null)
                ringRenderer = GetComponentInChildren<SpriteRenderer>(true);

            if (ringRenderer != null)
            {
                ringRenderer.color = ringColor;

                var col = GetComponent<CircleCollider2D>();
                if (col != null)
                {
                    float diameter = col.radius * 2f;
                    var s = ringRenderer.transform.localScale;
                    s.x = diameter;
                    s.y = diameter;
                    ringRenderer.transform.localScale = s;
                }
            }

            _enemy = GetComponentInParent<EnemyRuntime>();
            RefreshVisibility();
        }

        private void Update()
        {
            var input = InputReader.Instance;
            var cam = Camera.main;
            if (input == null || cam == null || _enemy == null || ringRenderer == null) return;

            var body = _enemy.BodyCollider;
            if (body == null) return;

            Vector2 world = cam.ScreenToWorldPoint(input.Point);
            bool hovering = body.OverlapPoint(world);

            if (hovering == _isHovered) return;
            _isHovered = hovering;
            RefreshVisibility();
        }

        public void Show()
        {
            _forced = true;
            RefreshVisibility();
        }

        public void Hide()
        {
            _forced = false;
            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            if (ringRenderer != null)
                ringRenderer.enabled = _isHovered || _forced;
        }
    }
}