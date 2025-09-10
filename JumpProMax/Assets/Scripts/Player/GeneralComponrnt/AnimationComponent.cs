using System.Collections.Generic;
using UnityEngine;

public class AnimationComponent : MonoBehaviour
{
    [Header("Animator 引用")]
    [SerializeField] private Animator animator;

    [Header("动画参数配置")]
    [SerializeField] private List<AnimationParameter> animationParameters = new List<AnimationParameter>();

    // 动画参数数据结构
    [System.Serializable]
    public class AnimationParameter
    {
        public string name;
        public ParameterType type;
        public float floatValue;
        public bool boolValue;
    }

    // 参数类型枚举
    public enum ParameterType
    {
        Trigger,
        Float,
        Bool
    }

    private Dictionary<string, AnimationParameter> parameterMap = new Dictionary<string, AnimationParameter>();

    void Start()
    {
        if (animator == null)
        {
            Debug.LogError("未指定Animator组件!");
            return;
        }

        InitializeAnimationParameters();
    }
    

    // 初始化动画参数
    private void InitializeAnimationParameters()
    {
        //parameterMap.Clear();

        foreach (var param in animationParameters)
        {
            if (string.IsNullOrEmpty(param.name))
            {
                Debug.LogWarning("动画参数名称为空，跳过: " + param.name);
                continue;
            }

            parameterMap[param.name] = param;

            switch (param.type)
            {
                case ParameterType.Trigger:
                    break;
                case ParameterType.Float:
                    animator.SetFloat(param.name, param.floatValue);
                    break;
                case ParameterType.Bool:
                    animator.SetBool(param.name, param.boolValue);
                    break;
            }
        }
    }

    // 更新动画参数（可选）
    private void UpdateAnimationParameters()
    {
        if (animator == null) return;

        foreach (var param in parameterMap.Values)
        {
            if (param.type == ParameterType.Float)
            {
                animator.SetFloat(param.name, param.floatValue);
            }
            else if (param.type == ParameterType.Bool)
            {
                animator.SetBool(param.name, param.boolValue);
            }
        }
    }

    // 公共方法：设置触发器
    public void SetTrigger(string triggerName)
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator 未初始化，无法设置触发器: " + triggerName);
            return;
        }

        animator.SetTrigger(triggerName);
    }

    // 公共方法：设置浮点参数
    public void SetFloat(string paramName, float value)
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator 未初始化，无法设置浮点参数: " + paramName);
            return;
        }

        if (parameterMap.TryGetValue(paramName, out var param) && param.type == ParameterType.Float)
        {
            param.floatValue = value;
        }
        else
        {
            Debug.LogWarning($"未找到名为 {paramName} 的浮点型参数");
        }
    }

    // 公共方法：设置布尔参数
    public void SetBool(string paramName, bool value)
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator 未初始化，无法设置布尔参数: " + paramName);
            return;
        }

        if (parameterMap.TryGetValue(paramName, out var param) && param.type == ParameterType.Bool)
        {
            param.boolValue = value;
        }
        else
        {
            Debug.LogWarning($"未找到名为 {paramName} 的布尔型参数");
        }
    }
}