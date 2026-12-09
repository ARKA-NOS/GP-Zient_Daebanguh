using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts._Core._InputSystem
{
    public class PlayerInput : Control.IPlayerActions
    {
        public Vector2 MoveDir { get; private set; }
        public Vector2 MousePos { get; private set; }
        
        public event Action OnAttackKeyPressed;
        public event Action OnAttackKeyReleased;
        
        public event Action OnJumpKeyPressed;
        public event Action OnJumpKeyReleased;
        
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
                OnAttackKeyPressed?.Invoke();
            if (context.canceled)
                OnAttackKeyReleased?.Invoke();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if(context.started)
                OnJumpKeyPressed?.Invoke();
            if (context.canceled)
                OnJumpKeyReleased?.Invoke();
        }
        
    }
}