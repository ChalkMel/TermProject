using System;
using UnityEngine;

namespace Utils
{
    public class YSort : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private float multiplier = 100f;

        private void Awake()
        {
            if (sr == null)
                sr = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            if (sr == null) return;
            sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * multiplier);
        }
    }
}