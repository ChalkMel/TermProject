using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public static class Puncher
    {
        private const float PUNCH_STRENGTH = 0.15f;
        private const float PUNCH_DURATION = 0.2f;
        static void PunchPrecise(Transform transform, float punchScale = 0.15f, float duration = 0.3f)
        {
            transform.DOKill();
            transform.DOPunchScale(Vector3.one * punchScale, duration, 4, 0.6f)
                .SetEase(Ease.OutQuad);
        }

        public static void Punch(Transform transform)
        {
            transform.DOKill();
            transform.DOPunchScale(Vector3.one * PUNCH_STRENGTH, PUNCH_DURATION, 4, 0.6f)
                .SetEase(Ease.OutQuad);
        }
    }
}