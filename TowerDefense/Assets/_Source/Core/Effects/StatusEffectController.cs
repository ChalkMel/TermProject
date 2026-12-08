using System.Collections.Generic;

namespace Core.Effects
{
    public sealed class StatusEffectController
    {
        private readonly Dictionary<object, HashSet<IStatusEffect>>
            _effects = new();

        public int Count
        {
            get
            {
                int count = 0;

                foreach (var effects in _effects.Values)
                    count += effects.Count;

                return count;
            }
        }

        public void Apply(object source, IStatusEffect effect)
        {
            if (source == null || effect == null)
                return;

            if (!_effects.TryGetValue(source, out var effects))
            {
                effects = new HashSet<IStatusEffect>();
                _effects.Add(source, effects);
            }

            if (!effects.Add(effect))
                return;

            try
            {
                effect.Activate();
            }
            catch
            {
                effects.Remove(effect);

                if (effects.Count == 0)
                    _effects.Remove(source);

                throw;
            }
        }

        public void Remove(object source, IStatusEffect effect)
        {
            if (source == null || effect == null)
                return;

            if (!_effects.TryGetValue(source, out var effects))
                return;

            if (!effects.Remove(effect))
                return;

            try
            {
                effect.Deactivate();
            }
            finally
            {
                if (effects.Count == 0)
                    _effects.Remove(source);
            }
        }

        public void RemoveAll(object source)
        {
            if (source == null)
                return;

            if (!_effects.TryGetValue(source, out var effects))
                return;

            _effects.Remove(source);

            foreach (var effect in effects)
                effect.Deactivate();
        }

        public void Clear()
        {
            foreach (var effects in _effects.Values)
            {
                foreach (var effect in effects)
                    effect.Deactivate();
            }

            _effects.Clear();
        }

        public IEnumerable<IStatusEffect> GetAllEffects()
        {
            foreach (var effects in _effects.Values)
            foreach (var effect in effects)
                yield return effect;
        }
    }
}