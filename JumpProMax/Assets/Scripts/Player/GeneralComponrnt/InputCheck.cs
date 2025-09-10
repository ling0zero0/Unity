using UnityEngine;
namespace Player.GeneralComponrnt
{
    public class InputCheck : IInputProvider
    {
        
        public const string ACTION_MOVE = "Move";

        public Vector2 MovementDirection()
        {
            // 获取原始输入值（-1, 0, 1）
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            
            Vector2 direction = new Vector2(horizontal, vertical);
            
            // 归一化处理（防止对角线移动过快）
            if (direction.sqrMagnitude > 1)
            {
                direction.Normalize();
            }          
            
            return direction;
            
        }
        
        public bool HasAction(string actionName)
        {
            switch(actionName) 
            {
                case ACTION_MOVE:
                    return MovementDirection().sqrMagnitude > 0.01f;
                        
                default:
                    Debug.LogWarning($"未知动作名称: {actionName}");
                    return false;
            };
        }
        
        public bool JumpButtonDown()
        {
            return (Input.GetButtonDown("Jump"));
        }
    }

}