using DG.Tweening;
using TMPro;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(TextMeshPro))]
    public class FloatingText : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private float riseDistance   = 1.2f;
        [SerializeField] private float duration       = 0.9f;
        [SerializeField] private float popScale       = 1.25f;
        [SerializeField] private float popDuration    = 0.15f;
        [SerializeField] private AnimationCurve riseCurve  = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve alphaCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        private TextMeshPro _tmp;

        private void Awake()
        {
            _tmp = GetComponent<TextMeshPro>();
        }

        public void Play(string value, Color color)
        {
            if (_tmp == null) _tmp = GetComponent<TextMeshPro>();

            _tmp.text  = value;
            _tmp.color = color;

            transform.localScale = Vector3.one * popScale;

            Vector3 startPos = transform.position;
            Vector3 endPos   = startPos + Vector3.up * riseDistance;

            var seq = DOTween.Sequence();

            // лёгкий pop при появлении
            seq.Append(transform.DOScale(Vector3.one, popDuration).SetEase(Ease.OutBack));

            // подъём и затухание
            seq.Join(transform.DOMove(endPos, duration).SetEase(riseCurve));
            seq.Join(DOTween.To(
                () => _tmp.color,
                c  => _tmp.color = c,
                new Color(color.r, color.g, color.b, 0f),
                duration).SetEase(alphaCurve));

            seq.OnComplete(() => Destroy(gameObject));
        }
    }
}