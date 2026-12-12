using _Scripts.Agent.WeaponSystem;
using _Scripts.Agent.WeaponSystem.Interface;
using UnityEngine;

namespace _Scripts.Player.Weapons
{
    public class TestAutoWeapon : Weapon, IAutoShot
    {
        
        protected override void OnShot()
        {
            Debug.Log("Shot");
        }
        
    }
}