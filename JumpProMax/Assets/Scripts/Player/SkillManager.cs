using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class SkillManager : MonoBehaviour
    {
        
        [SerializeReference] private List<ScriptableObject> inspectorSkills = new List<ScriptableObject>();
        [SerializeField] private List<GameObject> monoSkillObjects = new List<GameObject>();
        
        private readonly List<IPlayerSkill> skills = new List<IPlayerSkill>();
        private readonly List<ScriptableObject> runtimeSkillAssets = new List<ScriptableObject>();
        private PlayerMovement playerMovement;
        public bool IsInitialized { get; private set; }

        public void InitializeWithPlayer(PlayerMovement player)
        {
            if (player == null)
            {
                Debug.LogError("SkillManager: PlayerMovement is null!", this);
                return;
            }

            if (IsInitialized && playerMovement == player) return;

            playerMovement = player;
            skills.Clear();
            DestroyRuntimeSkillAssets();
            RegisterAllSkills();
            IsInitialized = true;
        }

        private void RegisterAllSkills()
        {
            foreach (var skillAsset in inspectorSkills)
            {
                if (skillAsset == null)
                {
                    Debug.LogError("SkillManager contains a missing skill asset.", this);
                    continue;
                }

                var runtimeAsset = Instantiate(skillAsset);
                runtimeSkillAssets.Add(runtimeAsset);
                if (runtimeAsset is IPlayerSkill skill)
                {
                    RegisterSkill(skill);
                }
                else
                {
                    Debug.LogError($"技能资产 {skillAsset.name} 未实现 IPlayerSkill 接口，无法注册");
                    Destroy(runtimeAsset);
                }
            }

            foreach (var obj in monoSkillObjects)
            {
                if (obj == null)
                {
                    Debug.LogWarning("SkillManager contains a missing skill GameObject.", this);
                    continue;
                }

                foreach (var skill in obj.GetComponents<IPlayerSkill>())
                {
                    RegisterSkill(skill);
                }
            }
        }

        private void OnDestroy()
        {
            DestroyRuntimeSkillAssets();
        }

        private void DestroyRuntimeSkillAssets()
        {
            foreach (var runtimeAsset in runtimeSkillAssets)
            {
                if (runtimeAsset != null) Destroy(runtimeAsset);
            }
            runtimeSkillAssets.Clear();
        }

        public void RegisterSkill(IPlayerSkill skill)
        {
            if (skill == null)
            {
                Debug.LogError("Cannot register a null skill.", this);
                return;
            }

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
        
        public bool UnlockSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            if (skill == null)
            {
                Debug.LogWarning($"技能 {skillName} 未找到", this);
                return false;
            }

            skill.Unlock();
            return true;
        }

        public bool LockSkill(string skillName)
        {
            var skill = skills.Find(s => s.Name == skillName);
            if (skill == null)
            {
                Debug.LogWarning($"技能 {skillName} 未找到", this);
                return false;
            }

            skill.Lock();
            return true;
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
                Debug.LogWarning($"技能 {skillName} 未找到", this);
                return false;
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
