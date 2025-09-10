using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(gameObject.tag=="Trap")
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
            //if (player != null)
                //player.Knockback(transform.position.x);
        }

    }

    
}
