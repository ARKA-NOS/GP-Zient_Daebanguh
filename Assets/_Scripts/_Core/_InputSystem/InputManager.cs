using _Scripts._Core._Debug;
using UnityEngine;

namespace _Scripts._Core._InputSystem
{
    public static class InputManager
    {
        private static Control controls;
        
        public static PlayerInput PlayerInput { get; private set; }
        public static PlayerUIInput PlayerUIInput { get; private set; }
        
        public static bool Active { get; private set; }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            controls = new Control();
            
            PlayerInput = new PlayerInput();
            controls.Player.SetCallbacks(PlayerInput);
            
            PlayerUIInput = new PlayerUIInput();
            controls.PlayerUI.SetCallbacks(PlayerUIInput);

            SetActive(InputType.Player, true);
            SetActive(InputType.PlayerUI, true);
            
            Active = true;
            
            Application.quitting += ApplicationQuitting;
        }

        private static void ApplicationQuitting()
        {
            Application.quitting -= ApplicationQuitting;
            
            SetActive(InputType.Player, false);
            SetActive(InputType.PlayerUI, false);
            
            controls = null;
            
            PlayerInput = null;
            PlayerUIInput = null;
            
            Active = false;
        }

        public static void SetActive(InputType type, bool active)
        {
            switch (type)
            {
                case InputType.Player:
                {
                    if(active)
                        controls.Player.Enable();
                    else
                        controls.Player.Disable();
                }
                    break;
                case InputType.PlayerUI:
                {
                    if(active)
                        controls.PlayerUI.Enable();
                    else
                        controls.PlayerUI.Disable();
                }
                    break;
                default:
                    FDebug.LogError("[InputManager] Unsupported InputType: " + type);
                    break;
            }
        }
        
    }
}