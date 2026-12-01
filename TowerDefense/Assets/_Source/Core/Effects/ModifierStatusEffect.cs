namespace Core.Effects
{
    public class ModifierStatusEffect : IStatusEffect
    {
        private readonly ModifierSet _modifiers;

        private float _value;
        private bool _isActive;

        public ModifierStatusEffect(
            ModifierSet modifiers,
            float value)
        {
            _modifiers = modifiers
                         ?? throw new System.ArgumentNullException(nameof(modifiers));

            _value = value;
        }

        public virtual void Activate()
        {
            if (_isActive)
                return;

            _isActive = true;
            _modifiers.Set(this, _value);
        }

        public virtual void Deactivate()
        {
            if (!_isActive)
                return;

            _isActive = false;
            _modifiers.Remove(this);
        }

        public void SetValue(float value)
        {
            _value = value;

            if (_isActive)
                _modifiers.Set(this, _value);
        }
    }
}