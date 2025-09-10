using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SkillIcon : MonoBehaviour 
{
    private Image skillImage;
    [SerializeField] private float cooldownDuration = 1f; // 冷却时间，单位为秒
    [SerializeField] private Color normalColor = Color.white; // 正常状态颜色
    [SerializeField] private Color coolingDownColor = Color.gray; // 冷却状态颜色

    private bool isCoolingDown = false;

    void Awake() 
    {
        skillImage = GetComponent<Image>();
        skillImage.fillAmount = 0;
        skillImage.color = normalColor;
    }

    private void Update()
    {
        // 按下鼠标右键且技能不在冷却中
        if (Input.GetMouseButtonDown(1) && !isCoolingDown)
        {
            StartCoroutine(SkillCooldown());
        }
    }

    IEnumerator SkillCooldown() 
    {
        isCoolingDown = true;
        skillImage.color = coolingDownColor; // 变暗
        
        float elapsedTime = 0;
        
        // 填充动画（0到1）
        while (elapsedTime < cooldownDuration)
        {
            skillImage.fillAmount = Mathf.Lerp(0, 1, elapsedTime / cooldownDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        skillImage.fillAmount = 1; // 确保填充完整
        
        // 等待玩家点击
        while (!Input.GetMouseButtonDown(1))
        {
            yield return null;
        }
        
        // 恢复过程（1到0）
        elapsedTime = 0;
        while (elapsedTime < cooldownDuration * 0.5f) 
        {
            skillImage.fillAmount = Mathf.Lerp(1, 0, elapsedTime / (cooldownDuration * 0.5f));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        skillImage.fillAmount = 0; // 确保恢复完整
        skillImage.color = normalColor; // 变亮
        isCoolingDown = false;
    }
}