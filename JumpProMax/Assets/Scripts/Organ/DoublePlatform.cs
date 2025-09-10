using UnityEngine;

public class DoublePlatform : MonoBehaviour
{
    [Header("平台配置")]
    [SerializeField] private float disableTime = 0.5f;  // 平台禁用时间
    [SerializeField] private KeyCode dropKey = KeyCode.X;  // 掉落按键
   
   
    private Collider2D platformCollider;        // 记录当前接触的平台碰撞体
    private bool isDown = false;
    void Start()
    {
        platformCollider=GetComponent<Collider2D>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(dropKey))
        {
            isDown = true;
        }
        
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        
        if (other.gameObject.CompareTag("Player") && isDown)
        {
            platformCollider.enabled = false;
            Invoke("Recory", disableTime);
        }
    }

    private void Recory()
    {
        platformCollider.enabled = true;
        isDown = false;
    }
}
