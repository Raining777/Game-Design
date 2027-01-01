using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 5: last E, sunrise, R to restart, small HUD.
public class ProtoSkySandbox : MonoBehaviour
{
    public ProtoFlight flight;
    public ProtoFlower finalFlower;
    public SpriteRenderer sunrise;
    public bool Ended { get; private set; }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) TryGive();
        if (Input.GetKeyDown(KeyCode.R)) ProtoSwampSandbox.Reload(gameObject.scene.path);
        if (!Ended) return;
        Color c = sunrise.color;
        c.a = Mathf.MoveTowards(c.a, 0.6f, 0.2f * Time.deltaTime);
        sunrise.color = c;
    }

    public void TryGive()
    {
        if (Ended || !finalFlower.Circled) return;
        Ended = true;
        flight.GiveTailAway();
        flight.Say("全岛天亮。第五关灰盒结束，按 R 重来", 999f);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 45) };
        style.normal.textColor = new Color(0.1f, 0.12f, 0.2f);
        LevelProgress p = LevelProgress.Current;
        GUI.Label(new Rect(12, 8, Screen.width, 40),
            $"种子 {(p ? p.SeedCount : 0)}/3   尾巴 {flight.tail:0} 格   速度 {flight.Speed:0}   方向键/WASD 转向（下=俯冲） 空格 拍翅膀  R 重来", style);
        GUI.Label(new Rect(12, 44, Screen.width, 60), flight.Message, style);
    }
}
