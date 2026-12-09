using UnityEngine;

namespace EnemySystem.Auras
{
    [RequireComponent(typeof(EnemyAuraEmitter))]
    public class AuraVisual : MonoBehaviour
    {
        [Tooltip("Спрайт-кружок. Если пусто — берётся первый SpriteRenderer в детях.")]
        [SerializeField] private SpriteRenderer ringRenderer;

        [Tooltip("Цвет кольца с альфой. Для дебаффа возьми фиолетовый.")]
        [SerializeField] private Color ringColor = new(1f, 0.7f, 0.2f, 0.25f);

        [Tooltip("Если true — кольцо видно всегда. Если false — только через Show().")]
        [SerializeField] private bool showAlways = false;

        private void Awake()
        {
            if (ringRenderer == null)
                ringRenderer = GetComponentInChildren<SpriteRenderer>(true);

            if (ringRenderer != null)
            {
                ringRenderer.color = ringColor;
                ringRenderer.enabled = showAlways;
            }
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

        public void Show()
        {
            if (ringRenderer != null) ringRenderer.enabled = true;
        }

        public void Hide()
        {
            if (!showAlways && ringRenderer != null)
                ringRenderer.enabled = false;
        }
    }
}