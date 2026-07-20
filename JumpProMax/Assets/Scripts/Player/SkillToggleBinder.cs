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
            if (toggle == null || skillManager == null || string.IsNullOrWhiteSpace(skillName))
            {
                Debug.LogError("Skill toggle is missing its manager, name, or Toggle reference.", this);
                enabled = false;
                return;
            }

            if (!skillManager.IsInitialized)
            {
                Debug.LogError($"SkillManager is not initialized for {skillName}.", this);
                enabled = false;
                return;
            }

            toggle.SetIsOnWithoutNotify(skillManager.IsSkillUnlock(skillName));
            toggle.onValueChanged.AddListener(OnToggleValueChanged);
        }

        private void OnDestroy()
        {
            if (toggle != null) toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
        }

        private void OnToggleValueChanged(bool isOn)
        {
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
