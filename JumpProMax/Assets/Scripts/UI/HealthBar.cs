using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public  class HealthBar : MonoBehaviour
{
    [Header("引用")]
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    [Header("数值")]
    public float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public float CurrentHealth()
    {
        return currentHealth;
    }
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Max(currentHealth - damage, 0);
        UpdateHealthBar();
    }

    public void AddHeal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        slider.value = currentHealth;
        // 根据当前血量百分比获取渐变颜色
        float normalizedHealth = currentHealth / maxHealth;
        fill.color = gradient.Evaluate(normalizedHealth);
    }
   

}