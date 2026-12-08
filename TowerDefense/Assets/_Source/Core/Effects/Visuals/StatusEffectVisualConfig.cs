using UnityEngine;

namespace Core.Effects.Visuals
{
    [CreateAssetMenu(fileName = "NewEffectVisual", menuName = "Effects/Status Effect Visual")]
    public class StatusEffectVisualConfig : ScriptableObject
    {
        [field: SerializeField] public GameObject ParticlePrefab { get; private set; }
        [field: SerializeField] public Vector3 Offset { get; private set; } = Vector3.zero;
        [field: SerializeField] public float Scale { get; private set; } = 1f;
        
        [field: SerializeField] public bool IsPositive { get; private set; } = true;
    }
}