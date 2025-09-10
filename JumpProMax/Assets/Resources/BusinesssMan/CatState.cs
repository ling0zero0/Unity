using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatState : MonoBehaviour
{
    private Collider2D catCollider;

    private Animator anim;
    // 用于标记是否处于第一个动画状态，可选，辅助判断触发条件
    private bool isInBussManState = true; 
    private void Awake()
    {
        catCollider = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        OnAnimatorStateEnter(anim, anim.GetCurrentAnimatorStateInfo(2), 2);
    }

    private void OnAnimatorStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        if (stateInfo.IsName("BussMan")) 
        {
            isInBussManState = true;
        }

        else if (stateInfo.IsName("appear")) 
        {
            isInBussManState = false;

        }

        else if (stateInfo.IsName("disappear")) 
        {

            StartCoroutine(WaitAndTransition(2f, "stone")); 
        }

        else if (stateInfo.IsName("stone")) 
        {

        }
    }


    private IEnumerator WaitAndTransition(float waitTime, string targetState)
    {
        yield return new WaitForSeconds(waitTime);

        anim.SetTrigger(targetState); 

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            if (isInBussManState) 
            {
                anim.SetTrigger("StartSequence");
            }
        }
    }
}
