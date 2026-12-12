using _Scripts.DevLib.ModuleSystem;

namespace _Scripts.Player
{
    public partial class PlayerController : ModuleOwner
    {
        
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
            MoveUpdate();
            WeaponDirUpdate();
        }
        
        private void FixedUpdate()
        {
            
            
        }
        
        
    }
}