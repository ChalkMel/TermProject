using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public static class Puncher
    {
        private const float PUNCH_STRENGTH = 0.15f;
        private const float PUNCH_DURATION = 0.2f;

        public static void Punch(Transform transform)
            => Punch(transform, Vector3.one);

        public static void Punch(Transform transform, Vector3 baseScale)
        {
            if (transform == null) return;
            if (baseScale == Vector3.zero) baseScale = Vector3.one;

            transform.DOKill();
            
            transform.localScale = baseScale;

            transform.DOPunchScale(baseScale * PUNCH_STRENGTH, PUNCH_DURATION, 4, 0.6f)
                .SetEase(Ease.OutQuad)
                .SetLink(transform.gameObject);
        }

        public static void PunchPrecise(Transform transform, float punchScale = 0.15f, float duration = 0.3f)
        {
            if (transform == null) return;

            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DOPunchScale(Vector3.one * punchScale, duration, 4, 0.6f)
                .SetEase(Ease.OutQuad)
                .SetLink(transform.gameObject);
        }
    }
}
