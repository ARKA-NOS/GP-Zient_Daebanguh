using _Scripts.Player.Modules;
using UnityEngine;

namespace _Scripts.Agent.MoveSystem
{
    public interface IMoveModule
    {
        void SetVelocity(MoveDirType x, float dir);
        void SetVelocity(Vector2 dir);
        void SetLock(bool x, bool y);
    }
}