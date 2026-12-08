using EnemySystem;
using EnemySystem.Status;
using UnityEngine;

namespace Core.Effects.Visuals
{
    [RequireComponent(typeof(EnemyStatusController))]
    public class EnemyStunVisual : MonoBehaviour
    {
        [SerializeField] private StatusEffectVisualConfig stunVisual;

        private EnemyStatusController _status;
        private PooledParticle _particle;

        private void Awake()
        {
            _status = GetComponent<EnemyStatusController>();
        }

        private void OnEnable()
        {
            if (_status == null) return;
            _status.OnStunStarted += HandleStunStarted;
            _status.OnStunEnded   += HandleStunEnded;
        }

        private void OnDisable()
        {
            if (_status == null) return;
            _status.OnStunStarted -= HandleStunStarted;
            _status.OnStunEnded   -= HandleStunEnded;
            ReturnParticle();
        }

        private void HandleStunStarted()
        {
            if (_particle != null) return;
            if (stunVisual == null || stunVisual.ParticlePrefab == null) return;

            var pool = StatusEffectVisualPool.Instance;
            if (pool == null) return;

            _particle = pool.Spawn(stunVisual.ParticlePrefab, transform);
            if (_particle == null) return;

            _particle.transform.localPosition = stunVisual.Offset;
            _particle.transform.localScale    = Vector3.one * stunVisual.Scale;
            _particle.Play();
        }

        private void HandleStunEnded() => ReturnParticle();

        private void ReturnParticle()
        {
            if (_particle == null) return;
            _particle.StopAndReturn();
            _particle = null;
        }
    }
}