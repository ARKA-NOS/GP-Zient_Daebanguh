using _Scripts.Agent.WeaponSystem;
using _Scripts.Agent.WeaponSystem.Interface;
using _Scripts.Player.Modules.Interface;

namespace _Scripts.Player.Modules
{
    public class PlayerWeaponShotModule : WeaponShotModule, IPlayerWeaponShotModule
    {
        private bool _isClicked;
        private bool IsAutoShot => currentWeapon is IAutoShot;

        public void AttackKeyPressed(bool keyPressed)
        {
            _isClicked = keyPressed;
            
            if(keyPressed) 
                TryShot();
        }

        #region Update

        private void Update()
        {
            AutoShotUpdate();
        }

        private void AutoShotUpdate()
        {
            if (_isClicked && IsAutoShot)
                TryShot();
        }

        #endregion
        
    }
}