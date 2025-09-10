using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class StickPlatform : MonoBehaviour
{

    // 当玩家呆在平台时触发
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Player")
        {// 将玩家的父对象设置为当前平台的 Transform
            collision.gameObject.transform.SetParent(transform);   
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag =="Player")
        {
            collision.gameObject.transform.SetParent(null);
        }
    }
}
