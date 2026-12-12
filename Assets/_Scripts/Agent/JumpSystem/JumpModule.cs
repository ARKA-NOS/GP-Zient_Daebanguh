using _Scripts._Core._Debug;
using _Scripts.Agent.MoveSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.JumpSystem
{
    public class JumpModule : Module, IJumpModule
    {
        [SerializeField] private float jumpPower = 5f;
        
        private IMoveModule _moveModule;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _moveModule = owner.GetModule<IMoveModule>();
            FDebug.Assert(_moveModule != null, "[PlayerMoveModule] owner is not found Rigidbody2D", this);
        }


        public void TryJump()
        {
            if(CanJump())
                Jump();
        }

        private bool CanJump()
        {
            return true;
        }
        
        private void Jump()
        {
            _moveModule.SetVelocity(MoveDirType.Y, jumpPower);
        }
        
    }
}