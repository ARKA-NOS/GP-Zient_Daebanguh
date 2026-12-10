using _Scripts.Agent.WeaponSystem;
using _Scripts.Agent.WeaponSystem.Interface;

namespace _Scripts.Player.Weapons
{
    public class TestAutoWeapon : Weapon, IAutoShot
    {
        public override bool CanShot()
        {
            return true;
        }

        public override void Shot()
        {
            
        }
    }
}