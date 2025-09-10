using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoment : MonoBehaviour
{

    public float speed = 0.5f;
    public float  startWaitTime=2f;//启动等待时间
    public Transform[] partrolPoints;//巡逻点
    public Animator anim;
    
    private int i = 1;

    private SpriteRenderer sprite;
    private float timer;//计时器

    private Rigidbody2D rb;
    private CapsuleCollider2D cd;
    public HealthBar healthBar;

    void Start()
    {
        timer = startWaitTime; 
        sprite=GetComponent<SpriteRenderer>();
        rb= GetComponent<Rigidbody2D>();
        cd=GetComponent<CapsuleCollider2D>();
        
    }

    
    void Update()
    {        
        //让巡逻点Y值与当前位置保持一致
        partrolPoints[i].position=new Vector3(partrolPoints[i].position.x, transform.position.y,0);

        transform.position = Vector2.MoveTowards(transform.position,partrolPoints[i].position,speed*Time.deltaTime);

        if(Vector2.Distance(transform.position,partrolPoints[i].transform.position)<0.1f)
        {
            if(timer<=0)
            {
              //两点来回切换
                if(partrolPoints[i]!=partrolPoints[partrolPoints.Length-1])
                {
                    i++;
                }
                else
                {
                    i = 0;
                }
                timer=startWaitTime;
            }
            else
            {
                timer-=Time.deltaTime;
            }
        }

    }
    private void FixedUpdate()
    {
        CheckMove();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            healthBar.TakeDamage(10);
        }

        if (healthBar&&healthBar.CurrentHealth() <= 0)
        {
            Destroy(gameObject);
        }

    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        
    }

    private void CheckMove()//翻转
    {
        if(transform.position.x>partrolPoints[i].transform.position.x)
        {
            sprite.flipX=false;
            anim.SetBool("Idle",false);
        }
        else if (transform.position.x < partrolPoints[i].transform.position.x)
        {
            sprite.flipX=true;
            anim.SetBool("Idle", false);
        }
        else
        {
            anim.SetBool("Idle", true);
        }
    }


    

}
