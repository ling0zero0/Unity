using UnityEngine;
namespace Player.GeneralComponrnt
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }
        private IInputProvider playerInput;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            
            DontDestroyOnLoad(gameObject);
            
            // 创建输入提供者实例
            playerInput = new InputCheck();
        }

        private void Update()
        {
            // 每帧更新输入
            playerInput.MovementDirection();
        }

        public IInputProvider GetPlayerInput()
        {
            return playerInput;
        }
    }
}