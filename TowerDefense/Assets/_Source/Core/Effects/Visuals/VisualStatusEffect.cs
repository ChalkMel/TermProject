using System;
using UnityEngine;

namespace Core.Effects.Visuals
{
    public class VisualStatusEffect : IStatusEffect, IDescribableEffect
    {
        private readonly IStatusEffect _inner;
        private readonly StatusEffectHost _host;
        private readonly StatusEffectVisualConfig _config;

        private PooledParticle _particle;
        private bool _active;

        public IStatusEffect Inner => _inner;

        public VisualStatusEffect(IStatusEffect inner, StatusEffectHost host,
            StatusEffectVisualConfig config)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _config = config;
        }

        public void Activate()
        {
            if (_active) return;
            _inner.Activate();
            _active = true;

            if (_config == null || _config.ParticlePrefab == null) return;
            var pool = StatusEffectVisualPool.Instance;
            if (pool == null) return;

            _particle = pool.Spawn(_config.ParticlePrefab, _host.transform);
            if (_particle == null) return;

            _particle.transform.localPosition = _config.Offset;
            _particle.transform.localScale = Vector3.one * _config.Scale;
            _particle.Play();
        }

        public void Deactivate()
        {
            if (!_active) return;
            _active = false;

            _inner.Deactivate();

            if (_particle != null)
            {
                _particle.StopAndReturn();
                _particle = null;
            }
        }

        public string GetDisplayText()
        {
            if (_inner is IDescribableEffect d)
                return d.GetDisplayText();
            return null;
        }

        public bool TrySetValue(float value)
        {
            if (_inner is ModifierStatusEffect mod)
            {
                mod.SetValue(value);
                return true;
            }

            return false;
        }
    }
}