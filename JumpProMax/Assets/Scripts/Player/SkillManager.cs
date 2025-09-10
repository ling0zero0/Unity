using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Player
{
    public class SkillManager : MonoBehaviour
    {
        
        [SerializeReference] private List<ScriptableObject> inspectorSkills = new List<ScriptableObject>();
        [SerializeField] private List<GameObject> monoSkillObjects = new List<GameObject>();
        
        private List<IPlayerSkill> skills = new List<IPlayerSkill>();
        private PlayerMovement playerMovement;

       public void InitializeWithPlayer(PlayerMovement player)
       {
           if (player == null)
           {
               Debug.LogError("SkillManager: PlayerMovement is null!");
               return;
           }
            
           playerMovement = player;
           //InitializeSkills();
           RegisterAllSkills();

       }
       private void RegisterAllSkills()
       {
           // 处理 ScriptableObject 类型的技能
           foreach (var skillAsset in inspectorSkills)
           {
               // 明确转换并检查是否实现接口
               if (skillAsset is IPlayerSkill skill)
               {
                   RegisterSkill(skill);
               }
               else
               {
                   Debug.LogError($"技能资产 {skillAsset.name} 未实现 IPlayerSkill 接口，无法注册");
               }
           }
           // 注册MonoBehaviour技能
           foreach (var obj in monoSkillObjects)
           {
               if (obj != null)
               {
                   // 获取对象上的所有IPlayerSkill组件
                   var monoSkills = obj.GetComponents<IPlayerSkill>();
                   foreach (var skill in monoSkills)
                   {
                       RegisterSkill(skill);
                   }
               }
           }
       }
       

        public void RegisterSkill(IPlayerSkill skill)
        {
            skill.Initialize(playerMovement);
            skills.Add(skill);
        }

        void Update()
        {
            foreach (var skill in skills)
            {
                if (skill.IsUnlocked)
                {
                    skill.Update();
                }
            }
        }

        void FixedUpdate()
        {
            foreach (var skill in skills)
            {
                if (skill.IsUnlocked)
                {
                    skill.FixedUpdate();
                }
            }
        }
        
        public void ActivateSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            if (skill != null)
            {
                skill.OnActivate();
                skill.IsActive = true;
            }
        }
        
        public void DeactivateSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            if (skill != null)
            {
                skill.OnDeactivate();
                skill.IsActive = false;
            }
        }
        
        public void UnlockSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            skill.Unlock();
        }

        public void LockSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            skill.Lock();

        }
        //技能激活状态
        public bool IsSkillActive(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            if (skill == null)
                return false;
            return skill.IsActive;
        }
        
        public bool IsSkillUnlock(string skillName)
        {
            //PrintAllSkills();
            var skill = skills.Find(s => s.Name == skillName);
            if (skill == null)
            {
                Debug.Log("技能 {skillName} 未找到");
                return false; // 或者根据需求返回其他默认值
            }
            return skill.IsUnlocked;
        }

        // 打印所有已注册技能的名称
        public void PrintAllSkills()
        {
            Debug.Log("当前注册的所有技能:");
        
            if (skills.Count == 0)
            {
                Debug.Log("技能列表为空");
                return;
            }
        
            foreach (var skill in skills)
            {
                Debug.Log($"  - {skill.Name} (解锁状态: {skill.IsUnlocked})");
            }
        }
    }
}