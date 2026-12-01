using System;
using UnityEngine;

namespace EnemySystem
{
    public class EnemyTooltipController : MonoBehaviour
    {
        [SerializeField] private EnemyTooltip tooltip;
        [SerializeField] private Camera cam;
        [SerializeField] private LayerMask enemyLayer;

        private EnemyRuntime _current;

        private void Awake()
        {
            cam = Camera.main;
        }

        private void Update()
        {
            Vector2 world = cam.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.OverlapPoint(world, enemyLayer);
            EnemyRuntime enemy = hit != null ? hit.GetComponentInParent<EnemyRuntime>() : null;

            if (enemy == null || !enemy.IsAlive)
            {
                if (_current != null) { tooltip.Hide(); _current = null; }
                return;
            }

            if (enemy != _current)
            {
                _current = enemy;
                tooltip.Show(enemy, Input.mousePosition);
            }
        }
    }
}