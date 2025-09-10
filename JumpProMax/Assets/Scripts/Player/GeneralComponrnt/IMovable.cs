using UnityEngine;

namespace Player.GeneralComponrnt
{
    
    //移动接口
    public interface IMovable
    {
        void Move(Vector2 direction);
        void SetFacingDirection(bool isFacingRight);
        bool IsMoving { get; }
    }
    
    
    // 新增：AI状态接口
    public interface IAIState
    {
        void EnterState();
        Vector2 GetMovementInput();
        void ExitState();
    }
}