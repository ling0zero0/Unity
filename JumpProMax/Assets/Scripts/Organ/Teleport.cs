using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    private GameObject currentTeleporter;// 当前触发的传送门

     void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            if(currentTeleporter != null)
            {
                transform.position = currentTeleporter.GetComponent<DoorPortal>().GetDestionation().position;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    { 
        if (collision.CompareTag("Teleporter"))
        {

            currentTeleporter = collision.gameObject;

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if  (collision.CompareTag("Teleporter"))
        {
            if(currentTeleporter == collision.gameObject)
            currentTeleporter = null;
        }
    }
}
