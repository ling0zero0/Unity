using Player.GeneralComponrnt;
using UnityEngine;


public class BaseMove : MonoBehaviour
{
    [Header("移动参数")]
    [SerializeField]private float moveSpeed = 10f;
    
    private Vector2 moveInput;
    private Transform cachedTransform;
    
    private IInputProvider inputProvider;
    
    void Awake()
    {
        cachedTransform=transform;
        inputProvider = InputManager.Instance.GetPlayerInput();
        // 确保存在输入提供者
        if (inputProvider == null)
        {
            Debug.Log("未找到 IInputProvider 组件！");
            return;
        }
    }

    
    void Update()
    {
        if (inputProvider != null)
        {
            moveInput = inputProvider.MovementDirection();
            HorizontalMove();

            
            
            
        }

    }
    
    private void HorizontalMove()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, moveInput.y, 0).normalized;
        float speedDelta = moveSpeed * Time.deltaTime;
        cachedTransform.position += moveDirection * speedDelta;
    }

    
}
