using System;
using _Scripts._Core._InputSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.WeaponSystem
{
    public class WeaponShotModule : ModuleOwner
    {
        [SerializeField] private Weapon currentWeapon;

        protected override void Awake()
        {
            base.Awake();
            InputManager.PlayerInput.OnAttackKeyPressed += PlayerInputOnOnAttackKeyPressed;
            InputManager.PlayerInput.OnAttackKeyPressed += PlayerInputOnOnAttackKeyPressed;
        }

        private void PlayerInputOnOnAttackKeyPressed()
        {
            
            
        }

        private void Update()
        {
            
            
        }
        
        public void SetWeapon(Weapon weapon)
            => currentWeapon = weapon;
        
    }
}