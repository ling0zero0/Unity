using UnityEngine;

public class SingleDoor : MonoBehaviour
{
    PlatformEffector2D pe2d;
    void Start()
    {
        pe2d =GetComponent<PlatformEffector2D>();
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if (Input.GetKey(KeyCode.F))
            {
                pe2d.rotationalOffset = 180f;

            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            pe2d.rotationalOffset = 0f;

        }
    }
}
