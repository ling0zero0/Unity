using UnityEngine;

namespace Player.GeneralComponrnt
{
    public interface IInputProvider
    {
        Vector2 MovementDirection();
        // 判断指定名称的动作是否触发
        bool HasAction(string actionName);
    }
}