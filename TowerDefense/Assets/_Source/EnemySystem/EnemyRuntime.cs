using System.Collections;
using Resources;
using BaseSystem;
using EnemySystem.WavesSystem.Config;
using EnemySystem.Status;
using LevelSystem;
using Pool;
using ResourceSystem;
using SoundSystem;
using TowersSystem.Runtimes;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace EnemySystem
{
    public class EnemyRuntime : MonoBehaviour, IPoolableItem
    {
        [SerializeField] private EnemyConfig enemyType;
        [SerializeField] private EnemyHealthBar healthBar;
        [SerializeField] private float manaPerKill = 5f;

        [Header("Death")]
        [SerializeField] private ParticleSystem deathParticles;
        [SerializeField] private float deathDelay = 1f;
        [SerializeField] private bool autoDelayFromParticles = false;
        [SerializeField] private Collider2D bodyCollider;
        public Collider2D BodyCollider => bodyCollider;
        [SerializeField] private SpriteRenderer bodyRenderer;

        private EnemyPath _path;
        private Base _base;
        private int _currentPointIndex;
        private Credits _credits;
        private Mana _mana;
        private IAudioService _audio;
        private bool _paused;
        public void Pause()  => _paused = true;
        public void Resume() => _paused = false;

        private float _maxHealth;
        private float _speed;
        private float _damage;
        private int _reward;
        private float _currentHealth;

        private bool _reachedBase;
        private bool _isDying;
        public EnemyPath Path => _path;
        public int CurrentPointIndex => _currentPointIndex;

        public string DisplayName => enemyType != null && !string.IsNullOrEmpty(enemyType.DisplayName)
            ? enemyType.DisplayName
            : (enemyType != null ? enemyType.name : name);

        public float MaxHealth => _maxHealth;
        public float Speed     => _speed;
        public float Damage    => _damage;
        public int   Reward    => _reward;

        public EnemyStatusController Status { get; private set; }
        public EnemyConfig Config => enemyType;
        public float CurrentHealth => _currentHealth;
        public bool IsAlive => !_isDying && _currentHealth > 0f;
        public float SlowMultiplier => Status != null ? Status.MoveSpeedMultiplier : 1f;

        public System.Action<EnemyRuntime> OnEnemyDied;
        public System.Action<EnemyRuntime> OnEnemyReachedBase;

        [Header("Blocking")]
        [SerializeField] private float attackInterval = 1f;

        private BlockerTowerRuntime _blockingTower;
        private float _attackCooldown;

        private Vector3 _initialScale;
        private System.Action _returnCallback;
        private Coroutine _deathRoutine;

        // ── Pool ────────────────────────────────────────
        public void SetCallback(System.Action callback) => _returnCallback = callback;

        public void Activate()
        {
            StopAllCoroutines();
            _deathRoutine = null;
            _paused = false;
            _isDying = false;
            _reachedBase = false;
            _blockingTower = null;
            _attackCooldown = 0f;

            transform.localScale = _initialScale;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            StopAllCoroutines();
            _deathRoutine = null;
            _returnCallback = null;

            if (bodyCollider != null) bodyCollider.enabled = false;
            if (healthBar != null) healthBar.Hide();

            gameObject.SetActive(false);
        }

        // ── Lifecycle ───────────────────────────────────
        private void Awake()
        {
            _initialScale = transform.localScale;
            Status = GetComponent<EnemyStatusController>();
            if (Status == null) Status = gameObject.AddComponent<EnemyStatusController>();
        }

        public void Initialize(EnemyConfig config, EnemyPath path, Credits credits,
            Base baseRef, DifficultyConfig difficulty = null, Mana mana = null, IAudioService audio = null)
        {
            enemyType = config;
            _path = path;
            _credits = credits;
            _base = baseRef;
            _mana = mana;
            _audio = audio;

            float hpMult  = difficulty?.EnemyHealthMultiplier ?? 1f;
            float dmgMult = difficulty?.EnemyDamageMultiplier  ?? 1f;
            float spdMult = difficulty?.EnemySpeedMultiplier   ?? 1f;
            float rewMult = difficulty?.EnemyRewardMultiplier  ?? 1f;

            _maxHealth = config.MaxHealth * hpMult;
            _speed     = config.Speed      * spdMult;
            _damage    = config.Damage     * dmgMult;
            _reward    = Mathf.RoundToInt(config.Reward * rewMult);
            _currentHealth = _maxHealth;
            _currentPointIndex = 0;

            _reachedBase = false;
            _isDying = false;
            _blockingTower = null;
            _attackCooldown = 0f;

            Status?.ResetForPool();

            if (healthBar == null)    healthBar    = GetComponentInChildren<EnemyHealthBar>(true);
            if (bodyCollider == null) bodyCollider = GetComponent<Collider2D>();
            if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<SpriteRenderer>();

            if (healthBar != null)    healthBar.SetValue(1f);
            if (bodyCollider != null) bodyCollider.enabled = true;
            if (bodyRenderer != null) bodyRenderer.enabled = true;
        }
        
        private void OnMouseDown()
        {
            if (!IsAlive) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            if (bodyCollider == null) return;

            Vector2 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (!bodyCollider.OverlapPoint(world)) return;

            Puncher.Punch(transform, _initialScale);
            EnemyTooltip.Instance?.Toggle(this);
        }

        private void Update()
        {
            if (_paused) return;
            if (_isDying || !IsAlive) return;
            if (Status != null && Status.IsStunned) return;
            if (_blockingTower != null) { UpdateBlocking(); return; }
            Move();
        }

        private void UpdateBlocking()
        {
            if (_blockingTower == null || !_blockingTower.IsAlive)
            {
                _blockingTower = null;
                return;
            }

            _attackCooldown -= Time.deltaTime;
            if (_attackCooldown <= 0f)
            {
                _blockingTower.TakeDamage(_damage * Status.DamageMultiplier);
                _attackCooldown = attackInterval;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_blockingTower != null) return;
            var blocker = other.GetComponentInParent<BlockerTowerRuntime>();
            if (blocker != null && blocker.IsAlive)
            {
                _blockingTower = blocker;
                _attackCooldown = 0f;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_blockingTower == null) return;
            var blocker = other.GetComponentInParent<BlockerTowerRuntime>();
            if (blocker == _blockingTower) _blockingTower = null;
        }

        private void Move()
        {
            if (_path == null || _path.PointCount < 2) return;

            Vector2 targetPoint = _path.GetNextPoint(_currentPointIndex);
            Vector2 direction   = (targetPoint - (Vector2)transform.position).normalized;
            float moveSpeed     = _speed * Status.MoveSpeedMultiplier * Time.deltaTime;
            transform.position += (Vector3)(direction * moveSpeed);

            if (Vector2.Distance(transform.position, targetPoint) < 0.1f)
            {
                _currentPointIndex++;
                if (_currentPointIndex >= _path.PointCount - 1) ReachBase();
            }
        }

        private void ReachBase()
        {
            if (_isDying) return;
            _isDying = true;
            _reachedBase = true;
            _audio?.Play(SoundType.KettleAttacked);
            _base.GetDamage(_damage * Status.DamageMultiplier);
            OnEnemyReachedBase?.Invoke(this);
            _returnCallback?.Invoke();
        }

        public void TakeDamage(float damage)
        {
            if (_isDying) return;
            Puncher.Punch(transform, _initialScale);
            FloatingTextSpawner.SpawnDamage(damage, transform.position);
            _currentHealth -= damage;
            if (healthBar != null)
                healthBar.SetValue(_maxHealth > 0f ? _currentHealth / _maxHealth : 0f);
            if (_currentHealth <= 0f) Die();
        }

        private void Die()
        {
            if (_isDying) return;
            _isDying = true;

            Puncher.Punch(transform, _initialScale);
            OnEnemyDied?.Invoke(this);
            _audio?.Play(SoundType.EnemySatisfied);
            _credits.AddMoney(_reward);
            _mana?.Add(manaPerKill);

            if (bodyCollider != null) bodyCollider.enabled = false;
            if (healthBar != null) healthBar.Hide();

            float delay = deathDelay;
            if (deathParticles != null)
            {
                deathParticles.Play();
                if (autoDelayFromParticles)
                {
                    var main = deathParticles.main;
                    delay = main.duration + main.startLifetime.constantMax;
                }
            }

            _deathRoutine = StartCoroutine(DeathRoutine(delay));
        }

        private IEnumerator DeathRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            _deathRoutine = null;
            _returnCallback?.Invoke();
        }
    }
}