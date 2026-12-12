using UnityEngine;

namespace _Scripts.Extensions
{
    public static class FloatExtension
    {
        public static float Normalize(this float value)
            => Mathf.Approximately(value, 0) ? 0f : value > 0 ? 1f : -1f;
        
        
    }
}