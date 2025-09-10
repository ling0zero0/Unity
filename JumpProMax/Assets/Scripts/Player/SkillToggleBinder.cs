using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class SkillToggleBinder : MonoBehaviour
    {
        [SerializeField] private SkillManager skillManager;
        [SerializeField] private string skillName; // 要绑定的技能名称
        [SerializeField] private Toggle toggle;   // UI 中的 Toggle 控件

        private void Start()
        {
            // 初始化 Toggle 状态为技能的当前解锁状态
            //toggle.isOn = skillManager.IsSkillUnlock(skillName);
            
            // 注册 Toggle 事件
            toggle.onValueChanged.AddListener(OnToggleValueChanged);
        }

        private void OnToggleValueChanged(bool isOn)
        {
            // 根据 Toggle 状态更新技能解锁状态
            if (isOn)
            {
                skillManager.UnlockSkill(skillName);
            }
            else
            {
                skillManager.LockSkill(skillName);
            }
        }
    }
}