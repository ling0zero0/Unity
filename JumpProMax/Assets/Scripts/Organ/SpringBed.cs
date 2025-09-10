using Player;
using UnityEngine;

namespace Organ
{
    public class SpringBed : MonoBehaviour
    {
        public float jumpForce = 55f;
        Animator anim;

        void Start()
        {
            anim = GetComponent<Animator>();
        }

        private void OnTriggerEnter2D(Collider2D collision) 
        {
            //触发的标签是Player
            if(collision.CompareTag("Player"))
            {
                anim.SetTrigger("jump");
                
                PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
                if (playerMovement!= null)
                {
                    playerMovement.frameVelocity = new Vector2(playerMovement.frameVelocity.x, jumpForce);
                }
            }
        }
    }

}





