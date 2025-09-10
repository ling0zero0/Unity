using UnityEngine;

public class Rotate : MonoBehaviour
{
    [Header("旋转设置")]
    [SerializeField] private float speed = 2f; // 旋转速度
    [SerializeField] private RotationAxis axis = RotationAxis.Z; // 默认绕Z轴旋转
    [SerializeField] private bool rotateClockwise = false; // 是否顺时针旋转
    
    private Vector3 rotationVector;

    private void Start()
    {
        // 根据选择的轴设置旋转向量
        SetRotationVector();
    }

    private void Update()
    {
        // 应用旋转，考虑顺时针/逆时针方向
        float direction = rotateClockwise ? -1f : 1f;
        transform.Rotate(rotationVector * (360 * speed * direction * Time.deltaTime));
    }

    private void SetRotationVector()
    {
        switch (axis)
        {
            case RotationAxis.X:
                rotationVector = Vector3.right;
                break;
            case RotationAxis.Y:
                rotationVector = Vector3.up;
                break;
            case RotationAxis.Z:
                rotationVector = Vector3.forward;
                break;
        }
    }

    // 用于在Inspector中选择旋转轴的枚举
    private enum RotationAxis
    {
        X,
        Y,
        Z
    }
}