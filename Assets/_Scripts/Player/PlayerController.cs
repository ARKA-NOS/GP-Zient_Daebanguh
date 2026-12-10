using _Scripts.DevLib.ModuleSystem;
using _Scripts.Player.Modules.Interface;

namespace _Scripts.Player
{
    public partial class PlayerController : ModuleOwner
    {
        private IPlayerWeaponShotModule _playerWeaponModule;
        
        protected override void Awake()
        {
            base.Awake();
            CacheModules();
            InputBind();
        }
        
        private void OnDestroy()
        {
            InputUnbind();
        }
        
        private void Update()
        {
            WeaponDirUpdate();
        }
        
        private void FixedUpdate()
        {
            
            
        }
        
        
    }
}