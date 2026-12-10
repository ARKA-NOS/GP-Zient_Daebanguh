using _Scripts.DevLib.ReadOnlySystem.Attributes;
using UnityEngine;

namespace _Scripts.Agent.WeaponSystem
{
    public abstract class Weapon : MonoBehaviour
    {
        [SerializeField] public float shotDelay = 1f;
        
        [Header("Bullet Setting")]
        [SerializeField, InspectorReadOnly] protected int currentBullet = 10;
        [SerializeField] public int maxBullet = 10;
        
        public abstract void CanShot();
        
        public abstract void Shot();
        
        
    }
}