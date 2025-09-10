using UnityEngine;

public class TestCollider : MonoBehaviour
{
    [Header("碰撞检测大小")]
    [SerializeField] float widh;
    [SerializeField] float height;
    [SerializeField] Color color;
    
    private void OnDrawGizmos() 
    {//在游戏中也显示

        Gizmos.color = color;
        Gizmos.DrawCube(transform.position, new Vector3(widh, height, 0f));
    }
}
