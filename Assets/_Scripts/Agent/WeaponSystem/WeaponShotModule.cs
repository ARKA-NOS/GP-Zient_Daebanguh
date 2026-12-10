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
            
            Vector2 dir = pos - (Vector2)currentWeapon.transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            currentWeapon.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        
        public bool TryShot()
        {
            if (!currentWeapon.CanShot()) return false;
            currentWeapon.Shot();
            return true;
        }
        
    }
}