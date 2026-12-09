using UnityEngine;

namespace EnemySystem
{
    public class EnemyHealthBar : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Transform fill;
        [SerializeField] private SpriteRenderer fillRenderer;
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private GameObject healthBar;

        [Header("Behavior")]
        [SerializeField] private bool hideWhenFull  = true;
        [SerializeField] private bool hideWhenEmpty = true;

        [Header("Smoothing")]
        [SerializeField] private bool  smooth = true;
        [SerializeField] private float smoothSpeed = 8f;

        private Vector3 _fillInitialLocalScale;
        private Vector3 _fillInitialLocalPos;
        private float   _fillFullWidth;
        private float   _target;
        private float   _current;

        private void Awake()
        {
            if (fill == null || fillRenderer == null) return;

            _fillInitialLocalPos   = fill.localPosition;
            _fillInitialLocalScale = fill.localScale;
            
            float spriteWidth = fillRenderer.sprite != null
                ? fillRenderer.sprite.bounds.size.x
                : 1f;
            float parentScaleX = fill.parent != null ? fill.parent.lossyScale.x : 1f;
            float fillWorldScaleX = fillRenderer.transform.lossyScale.x;
            _fillFullWidth = fillRenderer.sprite != null
                ? spriteWidth * (fillWorldScaleX / Mathf.Max(0.0001f, parentScaleX))
                : 1f;

            _target = _current = 1f;
            Apply(1f, force: true);
        }

        public void SetValue(float normalized)
        {
            _target = Mathf.Clamp01(normalized);
            if (!smooth) { _current = _target; Apply(_current, force: true); }
            else          Apply(_current, force: false);
        }

        private void LateUpdate()
        {
            if (!smooth) return;
            if (Mathf.Approximately(_current, _target)) return;

            _current = Mathf.MoveTowards(_current, _target, smoothSpeed * Time.deltaTime);
            Apply(_current, force: false);
        }

        private void Apply(float normalized, bool force)
        {
            if (fill == null) return;
            
            Vector3 scale = _fillInitialLocalScale;
            scale.x = _fillInitialLocalScale.x * normalized;
            fill.localScale = scale;
            
            Vector3 pos = _fillInitialLocalPos;
            pos.x = _fillInitialLocalPos.x - _fillFullWidth * (1f - normalized) * 0.5f;
            fill.localPosition = pos;
            
            bool visible = true;
            if (hideWhenFull  && normalized >= 0.999f) visible = false;
            if (hideWhenEmpty && normalized <= 0.001f) visible = false;

            if (healthBar != null) healthBar.SetActive(visible);
            if (!visible) return;

            if (fillRenderer != null)       fillRenderer.enabled = true;
            if (backgroundRenderer != null) backgroundRenderer.enabled = true;
        }

        public void Hide()
        {
            if (healthBar != null) healthBar.SetActive(false);
        }
    }
}