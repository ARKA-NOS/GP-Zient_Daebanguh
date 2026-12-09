using _Scripts._Core._InputSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Player
{
    public partial class PlayerController : ModuleOwner
    {

        private void InputBind()
        {
            
        }
        
        private Vector2 GetMoveDir()
            => InputManager.PlayerInput.MoveDir;
        
        
    }
}