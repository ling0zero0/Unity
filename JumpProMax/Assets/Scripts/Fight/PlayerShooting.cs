using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab; // 子弹预制体
    public Transform firePoint;     // 子弹生成位置
    public float fireForce = 10f;   // 发射力度
    public Animator anim;
    private Sprite sprite;
    private PlayerMovement playerMovement;
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        sprite = GetComponent<SpriteRenderer>().sprite;
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) // 检测F键按下
        {   
            anim.SetBool("dirF", true);
            //0.2秒后再调用shoot函数
            //Invoke("Shoot", 0.2f);
            Shoot();
        }
        else 
            anim.SetBool("dirF", false);
    }

    void Shoot()
    {
        AudioManager.Instance.PlaySound(SoundType.PlayerShoot);
        // 实例化子弹
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        // 获取子弹的Rigidbody2D并施加力
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            if(transform.localScale.x>0)
                rb.AddForce(firePoint.right * fireForce, ForceMode2D.Impulse);
            else
                rb.AddForce(-firePoint.right* fireForce, ForceMode2D.Impulse);
        }
    }
    
}
