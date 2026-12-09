using UnityEngine;

/// <summary>
/// 只给背景预览场景用：方向键 / WASD 移动摄像机，模拟玩家在关卡里走动。
/// 不要放进正式关卡（正式关卡的摄像机由 CameraFollow 控制）。
/// </summary>
public class BackgroundPreviewPan : MonoBehaviour
{
    public float speed = 8f;
    public Vector2 min = new Vector2(-12f, -5f);
    public Vector2 max = new Vector2(63f, 9f);

    void Update()
    {
        Vector3 p = transform.position;
        p.x += Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime;
        p.y += Input.GetAxisRaw("Vertical") * speed * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, min.x, max.x);
        p.y = Mathf.Clamp(p.y, min.y, max.y);
        transform.position = p;
    }
}
