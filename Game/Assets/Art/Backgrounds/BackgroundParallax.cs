using UnityEngine;

/// <summary>
/// 关卡背景视差（E 负责）。
/// 背景是一张不能无缝平铺的整图，所以不用固定的视差系数，
/// 而是根据“摄像机在关卡里能走到的范围”把整张图刚好铺满：
/// 摄像机在最左边时，图的左边缘贴住屏幕左边；在最右边时，图的右边缘贴住屏幕右边。
/// 这样无论关卡多长，屏幕永远被背景盖满，不会露出底色。
/// 上下方向同理。图越大（Cover Height 越大），背景相对摄像机移动得越明显。
/// </summary>
[DefaultExecutionOrder(100)] // 在 CameraFollow 的 LateUpdate 之后执行，避免背景抖动
[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundParallax : MonoBehaviour
{
    [Tooltip("要跟随的摄像机。留空则用 Main Camera。")]
    public Camera targetCamera;

    [Header("摄像机活动范围（世界坐标，摄像机中心点）")]
    [Tooltip("摄像机中心最左/最下能到的位置")]
    public Vector2 cameraMin = new Vector2(-9f, -3f);
    [Tooltip("摄像机中心最右/最上能到的位置")]
    public Vector2 cameraMax = new Vector2(60f, 7f);

    [Header("大小")]
    [Tooltip("背景高度 = 屏幕高度 × 这个倍数。必须大于 1；越大，上下移动越明显，但画面也越放大。")]
    [Min(1.01f)] public float coverHeight = 1.15f;
    [Tooltip("背景宽度至少 = 屏幕宽度 × 这个倍数（防止超宽屏露边）。")]
    [Min(1.01f)] public float minCoverWidth = 1.05f;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (targetCamera == null) targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (targetCamera == null || sr == null || sr.sprite == null) return;

        float viewH = targetCamera.orthographicSize * 2f;
        float viewW = viewH * targetCamera.aspect;
        Vector2 spriteSize = sr.sprite.bounds.size;

        // 等比缩放，让图同时盖住屏幕高度和宽度
        float scale = Mathf.Max(viewH * coverHeight / spriteSize.y,
                                viewW * minCoverWidth / spriteSize.x);
        transform.localScale = new Vector3(scale, scale, 1f);

        float slackX = spriteSize.x * scale - viewW; // 图比屏幕多出来的宽度
        float slackY = spriteSize.y * scale - viewH;

        Vector3 cam = targetCamera.transform.position;
        float tx = InverseLerpSafe(cameraMin.x, cameraMax.x, cam.x);
        float ty = InverseLerpSafe(cameraMin.y, cameraMax.y, cam.y);

        Vector3 pos = transform.position;
        pos.x = cam.x + Mathf.Lerp(slackX * 0.5f, -slackX * 0.5f, tx);
        pos.y = cam.y + Mathf.Lerp(slackY * 0.5f, -slackY * 0.5f, ty);
        transform.position = pos; // z 不变
    }

    static float InverseLerpSafe(float a, float b, float v)
    {
        return Mathf.Approximately(a, b) ? 0.5f : Mathf.InverseLerp(a, b, v);
    }

    void OnDrawGizmosSelected()
    {
        // 黄框：摄像机中心的活动范围
        Gizmos.color = Color.yellow;
        Vector3 c = new Vector3((cameraMin.x + cameraMax.x) * 0.5f, (cameraMin.y + cameraMax.y) * 0.5f, 0f);
        Vector3 s = new Vector3(Mathf.Abs(cameraMax.x - cameraMin.x), Mathf.Abs(cameraMax.y - cameraMin.y), 0f);
        Gizmos.DrawWireCube(c, s);
    }
}
