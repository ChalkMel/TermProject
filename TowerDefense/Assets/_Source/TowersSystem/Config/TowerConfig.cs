using Core.Effects.Visuals;
using EnemySystem;
using SoundSystem;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace TowersSystem.Config
{
  public enum TowerType
  {
    Attacker = 0,
    Buffer = 1,
    Slowdown = 2,
    Stun = 3,
    Blocker = 4,
    Area = 5,
  }

  [CreateAssetMenu(fileName = "NewTowerConfig", menuName = "Towers/Tower Config")]
  public class TowerConfig : ScriptableObject
  {
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public TowerType Type { get; private set; }

    [field:Header("Attacker")]
    [field: SerializeField] public float Cooldown { get; private set; }
    [field: SerializeField] public float Damage { get; private set; }
    [field: SerializeField] public GameObject ProjectilePrefab { get; private set; }

    [field:Header("Buffer / Slowdown")]
    [field: SerializeField] public float Buff { get; private set; }
    [field: SerializeField] public StatusEffectVisualConfig BuffVisual { get; private set; }
    
    [field:Header("Stun")]
    [field: SerializeField] public float StunDuration { get; private set; } = 0.5f;
    
    [field:Header("Blocker")]
    [field: SerializeField] public float BlockerHealth { get; private set; } = 50f;
    [field: SerializeField] public EnemyHealthBar HealthBarPrefab { get; private set; }

    [field:Header("Area")] 
    [field:SerializeField] public float ExplosionRadius { get; private set; } = 1.5f;
    [field:SerializeField] public GameObject ExplosionVfxPrefab  { get; private set; }
    [field:SerializeField] public float ExplosionVfxLifetime { get; private set; } = 0.6f;
    
    [Header("Common")]
    [field: SerializeField] public int Cost { get; private set; }
    [field: SerializeField] public float Range { get; private set; }
    [field: SerializeField] public Tile Tile { get; private set; }
    [field: SerializeField] public GameObject Prefab { get; private set; }
    [field: SerializeField] public float ProjectileSpeed { get; private set; }
    [field: SerializeField] public ParticleSystem UpgradeFX {get; private set; }
    
    [field:Header("Sounds")]
    [field: SerializeField] public SoundType PlaceSound   { get; private set; }
    [field: SerializeField] public SoundType SellSound    { get; private set; }
    [field: SerializeField] public SoundType UpgradeSound { get; private set; }
  }
}