using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts._Core._InputSystem
{
    public class PlayerInput : Control.IPlayerActions
    {
        public Vector2 MoveDir { get; private set; }
        public Vector2 MousePos { get; private set; }
        
        public event Action<bool> OnAttackKey;
        public event Action<bool> OnJumpKey;
        
        
        public void OnMove(InputAction.CallbackContext context)
        {
            MoveDir = context.ReadValue<Vector2>();
        }
        
        public void OnMousePos(InputAction.CallbackContext context)
        {
            MousePos = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(context.started)
                OnAttackKey?.Invoke(true);
            if (context.canceled)
                OnAttackKey?.Invoke(false);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if(context.started)
                OnJumpKey?.Invoke(true);
            if (context.canceled)
                OnJumpKey?.Invoke(false);
        }
        
    }
}