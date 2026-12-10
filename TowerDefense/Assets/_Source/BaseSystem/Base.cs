using System;
using UnityEngine;
using Utils;

namespace BaseSystem
{
    public class Base : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private HeatSystem.HeatSystem heat;

        private float _currentHealth;
        private Vector3 _scale;

        public float Health => _currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsAlive => _currentHealth > 0f;

        public System.Action<float, float> OnHealthChanged;
        public System.Action OnBaseDestroyed;
        public event Action OnBaseClicked;

        public void ConfigureMaxHealth(float value)
        {
            if (value <= 0f) return;
            maxHealth = value;
            _currentHealth = value;
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
            _scale = transform.localScale;
        }

        private void OnMouseDown()
        {
            OnBaseClicked.Invoke();
        }

        public void GetDamage(float damage)
        {
            if (!IsAlive || damage <= 0f) return;

            _currentHealth -= damage;
            if (_currentHealth < 0f) _currentHealth = 0f;

            OnHealthChanged?.Invoke(_currentHealth, maxHealth);

            if (_currentHealth <= 0f) OnBaseDestroyed?.Invoke();
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;

            _currentHealth += amount;
            if (_currentHealth > maxHealth) _currentHealth = maxHealth;

            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }
    }
}