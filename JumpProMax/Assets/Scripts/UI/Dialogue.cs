using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public GameObject  dialogueBox;//  对话框
    public Text dialogueText;     
    public string npcText;

   // private bool playerNpc=false;//触犯判断
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {   
            dialogueText.text = npcText;
            dialogueBox.SetActive(true);
            //playerNpc = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            dialogueBox.SetActive(false);
           // playerNpc = false;
        }
    }
}
