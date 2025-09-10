using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;//引入场景管理

//死亡脚本
public class PlayerLife : MonoBehaviour
{
    private Rigidbody2D rb; 
    private Animator anim;//动画
    private PlayerMovement player;
    
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        player = GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("dieLine"))
        {
            AudioManager.Instance.PlaySound(SoundType.PlayerDeath);
            Invoke("RestartLevel", 0.5f);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if(player.isInvincible) return;
            
            AudioManager.Instance.PlaySound(SoundType.PlayerDeath);
            Die();
        }
    }

    private  void Die()
    {
        GetComponent<PlayerMovement>().enabled = false;//禁用移动
        GetComponent<Collider2D>().enabled = false; // 禁用碰撞

        rb.bodyType=RigidbodyType2D.Static;
        //碰撞体也清除
        //Destroy(playerPs, 0.05f);
        anim.SetTrigger("death");
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
