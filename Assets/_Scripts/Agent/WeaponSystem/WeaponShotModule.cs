using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.WeaponSystem
{
    public abstract class WeaponShotModule : Module
    {
        [SerializeField] protected Weapon currentWeapon;
        
        public void SetWeapon(Weapon weapon)
            => currentWeapon = weapon;

        public void SetWeaponLookPos(Vector2 pos)
        {
            if(currentWeapon == null) return;
            
            currentWeapon.transform.rotation = Quaternion.LookRotation(pos - (Vector2)transform.position);
        }
        
        public bool TryShot()
        {
            if (!currentWeapon.CanShot()) return false;
            currentWeapon.Shot();
            return true;
        }
        
    }
}