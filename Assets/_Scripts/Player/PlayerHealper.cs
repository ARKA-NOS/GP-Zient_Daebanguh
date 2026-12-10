using _Scripts._Core._Debug;
using _Scripts._Core._InputSystem;
using UnityEngine;

namespace _Scripts.Player
{
    public partial class PlayerController
    {
        
        private void CacheModules()
        {
            Assert(TryGetModule(out _playerWeaponModule), "[PlayerController] IPlayerWeaponModule Module is not found");
        }
        
        #region Input
        
        private void InputBind()
        {
            InputManager.PlayerInput.OnAttackKey += _playerWeaponModule.AttackKeyPressed;
        }
        
        private void InputUnbind()
        {
            if (InputManager.Active)
                InputManager.PlayerInput.OnAttackKey -= _playerWeaponModule.AttackKeyPressed;
        }

        #endregion

        #region Weapon

        private void WeaponDirUpdate()
        {
            _playerWeaponModule.SetWeaponLookPos(GetMouseWorldPos());
        }

        #endregion
        
        private Vector2 GetMoveDir()
            => InputManager.PlayerInput.MoveDir;
        
        private void Assert(bool value, object text)
            => FDebug.Assert(value, text, this);
        
        private Vector2 GetMouseWorldPos()
            => Camera.main.ScreenToWorldPoint(
                InputManager.PlayerInput.MousePos);
    }
}