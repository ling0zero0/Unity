using UnityEngine;

public class SinglePlatform : MonoBehaviour
{

    [SerializeField] private float activeDuration = 1f;
    [SerializeField] private float recoveryDuration = 0.5f;

    private SpriteRenderer spriteRenderer;
    private PlatformEffector2D platformEffector;
    
    private float stateTimer;
    
    private enum PlatformState
    {
        Active,
        Recovering
    }
    private PlatformState currentState = PlatformState.Active;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformEffector = GetComponent<PlatformEffector2D>();
        ResetStateTimer();
    }

    void Update()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0) return;

        switch (currentState)
        {
            case PlatformState.Active:
                DeactivatePlatform();
                break;
            case PlatformState.Recovering:
                ActivatePlatform();
                break;
        }
    }

    private void ResetStateTimer()
    {
        stateTimer =
            currentState == PlatformState.Active ? activeDuration : recoveryDuration;
    }

    private void DeactivatePlatform()
    {
        // 禁用平台
        platformEffector.rotationalOffset = 180f;
        spriteRenderer.enabled = false;
        
        // 切换到恢复状态
        currentState = PlatformState.Recovering;
        ResetStateTimer();
    }

    private void ActivatePlatform()
    {
        // 启用平台
        platformEffector.rotationalOffset = 0f;
        spriteRenderer.enabled = true;
        
        // 切换回活动状态
        currentState = PlatformState.Active;
        ResetStateTimer();
    }
}