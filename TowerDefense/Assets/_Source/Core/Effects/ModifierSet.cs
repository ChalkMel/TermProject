using System.Collections.Generic;

namespace Core.Effects
{
    public sealed class ModifierSet
    {
        private readonly Dictionary<object, float> _values = new();
        private readonly Combine _mode;
        
        public enum Combine
        {
            Max,
            Product,
            Sum
        }

        public ModifierSet(Combine mode)
        {
            _mode = mode;
        }

        public int Count => _values.Count;
        public bool IsEmpty => _values.Count == 0;

        public void Set(object source, float value)
        {
            if (source == null)
                return;

            _values[source] = value;
        }

        public bool Remove(object source)
        {
            return source != null && _values.Remove(source);
        }

        public void Clear()
        {
            _values.Clear();
        }

        public float Resolve()
        {
            if (IsEmpty)
                return Default;

            switch (_mode)
            {
                case Combine.Max:
                {
                    float result = float.MinValue;

                    foreach (float value in _values.Values)
                        result = System.Math.Max(result, value);

                    return result;
                }

                case Combine.Product:
                {
                    float result = 1f;

                    foreach (float value in _values.Values)
                        result *= value;

                    return result;
                }

                case Combine.Sum:
                {
                    float result = 0f;

                    foreach (float value in _values.Values)
                        result += value;

                    return result;
                }

                default:
                    return Default;
            }
        }

        private float Default =>
            _mode == Combine.Product ? 1f : 0f;
    }
}