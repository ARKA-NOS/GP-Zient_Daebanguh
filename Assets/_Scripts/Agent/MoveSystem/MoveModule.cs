using _Scripts._Core._Debug;
using _Scripts.DevLib.ModuleSystem;
using _Scripts.Extensions;
using UnityEngine;

namespace _Scripts.Agent.MoveSystem
{
    public enum MoveDirType
    {
        X,
        Y
    }
    public class MoveModule : Module, IMoveModule
    {
        [SerializeField] private float moveSpeed = 5f;
        
        private Rigidbody2D _rb;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _rb = owner.GetComponent<Rigidbody2D>();
            FDebug.Assert(_rb != null, "[PlayerMoveModule] owner is not found Rigidbody2D", this);
        }
        
        public void SetVelocity(MoveDirType x, float dir)
        {
            float normalDir = dir.Normalize();
            
            switch (x)
            {
                case MoveDirType.X:
                    _rb.linearVelocityX = normalDir * moveSpeed;
                    break;
                case MoveDirType.Y:
                    _rb.linearVelocityY = normalDir * moveSpeed;
                    break;
            }
        }

        public void SetVelocity(Vector2 dir)
        {
            dir.Normalize();
            SetVelocity(MoveDirType.X, dir.x);
            SetVelocity(MoveDirType.Y, dir.y);
        }

        public void SetLock(bool x, bool y)
        {
            if(x) SetVelocity(MoveDirType.X, 0);
            if(y) SetVelocity(MoveDirType.Y, 0);
        }
        
    }
}