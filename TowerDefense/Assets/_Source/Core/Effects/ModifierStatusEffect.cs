using System;

namespace Core.Effects
{
    public class ModifierStatusEffect : IStatusEffect, IDescribableEffect
    {
        private readonly ModifierSet _modifiers;
        private readonly Func<float, string> _formatter;

        private float _value;
        private bool _isActive;

        public ModifierStatusEffect(
            ModifierSet modifiers,
            float value,
            Func<float, string> formatter = null)
        {
            _modifiers = modifiers
                         ?? throw new ArgumentNullException(nameof(modifiers));
            _value     = value;
            _formatter = formatter;
        }

        public virtual string GetDisplayText() => _formatter?.Invoke(_value);

        public virtual void Activate()
        {
            if (_isActive) return;
            _isActive = true;
            _modifiers.Set(this, _value);
        }

        public virtual void Deactivate()
        {
            if (!_isActive) return;
            _isActive = false;
            _modifiers.Remove(this);
        }

        public void SetValue(float value)
        {
            _value = value;
            if (_isActive) _modifiers.Set(this, _value);
        }
    }
}