using _Scripts.DevLib.ReadOnlySystem.Attributes;
using UnityEngine;

namespace _Scripts.Agent.WeaponSystem
{
    public abstract class Weapon : MonoBehaviour
    {
        [field:SerializeField] protected float ShotDelay { get; private set; }= 1f;
        
        [Header("Bullet Setting")]
        [field:SerializeField, InspectorReadOnly] public int CurrentBullet { get; protected set; } = 10;
        [field:SerializeField] public int MaxBullet { get; private set; } = 10;
        
        
        public abstract bool CanShot();
        
        public abstract void Shot();
        
    }
}