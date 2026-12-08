using System.Collections.Generic;
using UnityEngine;

namespace Core.Effects
{
    public abstract class StatusEffectHost : MonoBehaviour
    {
        private readonly StatusEffectController _effects = new();

        public void Apply(object source, IStatusEffect effect)
        {
            _effects.Apply(source, effect);
        }

        public void Remove(object source, IStatusEffect effect)
        {
            _effects.Remove(source, effect);
        }

        public void RemoveAll(object source)
        {
            _effects.RemoveAll(source);
        }

        public void ClearEffects()
        {
            _effects.Clear();
        }

        protected virtual void OnDestroy()
        {
            ClearEffects();
        }
        
        public IEnumerable<IStatusEffect> GetActiveEffects()
            => _effects.GetAllEffects();
    }
}