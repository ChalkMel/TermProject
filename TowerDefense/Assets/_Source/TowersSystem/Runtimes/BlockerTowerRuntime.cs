using UnityEngine;

namespace TowersSystem.Runtimes
{
    public class BlockerTowerRuntime : TowerRuntimeBase
    {
        [SerializeField] private float blockRadius = 0.65f;

        private float _maxHealth;
        private float _currentHealth;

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
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive || damage <= 0f) return;
            _currentHealth = Mathf.Max(0f, _currentHealth - damage);
            if (_currentHealth <= 0f) DestroySelf();
        }

        private void DestroySelf()
        {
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