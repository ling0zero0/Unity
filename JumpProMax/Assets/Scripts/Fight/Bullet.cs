using System;
using Player;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 40f; // 子弹速度
    public float lifetime = 1f; // 自动销毁时间
    public GameObject blood;//血液粒子特效

    private float lifeTimeCounter = 0f;
    private Rigidbody2D rb;

    public void Initialize(Vector2 direction)
    {
        if(rb==null)
            rb= GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * speed;
        lifeTimeCounter = lifetime;
        gameObject.SetActive(true);
    }
    
    void Update()
    {

        lifeTimeCounter -= Time.deltaTime;
        if (lifeTimeCounter <= 0)
        {
            ReturnBulletPool();
        }
        
    }

    private void ReturnBulletPool()
    {
        BulletPool.Instance.ReturnPool(gameObject);
    }
    
    // 碰撞检测
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player")||other.isTrigger) return;
        
        if (other.gameObject.CompareTag("Enemy")) 
        {
            if (blood != null)
            {
                GameObject effect = Instantiate(blood, other.transform.position, Quaternion.identity);
                Destroy(effect, 2f);  // 自动销毁特效
            }
            

            AudioManager.Instance.PlaySound(SoundType.EmenyDeath);
        }
        
        ReturnBulletPool();
    }

   
}
