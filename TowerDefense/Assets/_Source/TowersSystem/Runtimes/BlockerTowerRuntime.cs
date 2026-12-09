using EnemySystem;
using UI;
using UnityEngine;
using Utils;

namespace TowersSystem.Runtimes
{
    public class BlockerTowerRuntime : TowerRuntimeBase
    {
        [SerializeField] private float blockRadius = 0.65f;
        [SerializeField] private Vector3 healthBarOffset = new Vector3(0f, 0.5f, 0f);

        private float _maxHealth;
        private float _currentHealth;
        private EnemyHealthBar _healthBar;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth     => _maxHealth;
        public bool  IsAlive       => _currentHealth > 0f;

        protected override Color GizmoColor => Color.gray;

        protected override void OnInitialized()
        {
            _maxHealth     = Config.BlockerHealth;
            _currentHealth = _maxHealth;
            maxLevel       = 1;

            var trigger = gameObject.GetComponent<CircleCollider2D>();
            if (trigger == null) trigger = gameObject.AddComponent<CircleCollider2D>();
            trigger.radius    = blockRadius;
            trigger.isTrigger = true;

            // health bar
            if (Config.HealthBarPrefab != null)
            {
                _healthBar = Instantiate(Config.HealthBarPrefab, transform);
                _healthBar.transform.localPosition = healthBarOffset;
                _healthBar.SetValue(1f);
            }
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive || damage <= 0f) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - damage);
            _healthBar?.SetValue(_maxHealth > 0f ? _currentHealth / _maxHealth : 0f);

            Puncher.Punch(transform);
            FloatingTextSpawner.SpawnDamage(damage, transform.position + Vector3.up * 0.5f);

            if (_currentHealth <= 0f) DestroySelf();
        }

        private void DestroySelf()
        {
            _healthBar?.Hide();
            OnBeforeDestroy();
            Destroy(gameObject);
        }

        public override bool UpgradeTower() => false;
        public override int  GetUpgradeCost() => 0;

        public override string GetTooltipText() =>
            $"<b>{Config.Name}</b>\n" +
            $"ХП: {Mathf.CeilToInt(_currentHealth)} / {Mathf.CeilToInt(_maxHealth)}";
    }
}