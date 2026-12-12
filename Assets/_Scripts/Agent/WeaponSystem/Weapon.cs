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
        
        private float _lastShotTime = float.NegativeInfinity;

        public float RemainingShotDelay => _lastShotTime + ShotDelay - Time.time;

        public bool CanShot()
        {
            bool canShotTime = RemainingShotDelay <= 0;
            bool canShotBullet = CurrentBullet > 0;
            return canShotTime && canShotBullet && OnCanShot();
        }
        
        protected virtual bool OnCanShot() => true;
        
        public void Shot()
        {
            _lastShotTime = Time.time;
            CurrentBullet--;
            OnShot();
        }

        protected abstract void OnShot();
        
    }
}