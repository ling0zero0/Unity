// MiniMushroom.cs
using UnityEngine;

public class MiniMushroom : MonoBehaviour
{
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    void Start()
    {
        // 随机方向（360度）
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        // 随机速度
        float randomSpeed = Random.Range(minSpeed, maxSpeed);

        // 应用初速度
        GetComponent<Rigidbody2D>().linearVelocity = randomDirection * randomSpeed*2;
        // 5秒后自动销毁（防止场景中积累过多）
        Destroy(gameObject, 8f);
    }
}
