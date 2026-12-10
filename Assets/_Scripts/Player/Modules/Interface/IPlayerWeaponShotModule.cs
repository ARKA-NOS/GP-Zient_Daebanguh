using _Scripts.Agent.WeaponSystem;
using UnityEngine;

namespace _Scripts.Player.Modules.Interface
{
    public interface IPlayerWeaponShotModule
    {
        void SetWeapon(Weapon weapon);
        void SetWeaponLookPos(Vector2 pos);
        void AttackKeyPressed(bool keyPressed);
    }
}