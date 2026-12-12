using _Scripts._Core._Debug;
using _Scripts._Core._InputSystem;
using _Scripts.Agent.JumpSystem;
using _Scripts.Agent.MoveSystem;
using _Scripts.Player.Modules.Interface;
using UnityEngine;


namespace _Scripts.Player
{
    public partial class PlayerController
    {
        private IPlayerWeaponShotModule _playerWeaponModule;
        private IMoveModule moveModule;
        private IJumpModule jumpModule;
        
        private void CacheModules()
        {
            Assert(TryGetModule(out _playerWeaponModule), "[PlayerController] IPlayerWeaponModule Module is not found");
            Assert(TryGetModule(out moveModule), "[PlayerController] IPlayerMoveModule Module is not found");
            Assert(TryGetModule(out jumpModule), "[PlayerController] IJumpModule Module is not found");
        }
        
        #region Input
        
        private void InputBind()
        {
            InputManager.PlayerInput.OnAttackKey += _playerWeaponModule.AttackKeyPressed;
            InputManager.PlayerInput.OnJumpKey += Jump;
        }
        
        private void InputUnbind()
        {
            InputManager.PlayerInput.OnAttackKey -= _playerWeaponModule.AttackKeyPressed;
            InputManager.PlayerInput.OnJumpKey -= Jump;
        }
        
        #endregion

        #region Weapon

        private void WeaponDirUpdate()
        {
            _playerWeaponModule.SetWeaponLookPos(GetMouseWorldPos());
        }

        #endregion

        #region Move

        private void MoveUpdate()
        {
            moveModule.SetVelocity(MoveDirType.X, InputManager.PlayerInput.MoveDir.x);
        }

        private void Jump(bool pressed)
        {
            if(pressed)
                jumpModule.TryJump();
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