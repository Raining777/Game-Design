using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 4: winged reflection of the player, ending, R to retry, small HUD.
public class ProtoSwampSandbox : MonoBehaviour
{
    public ProtoReflectionLight water;
    public TreeHeart root;
    public Transform reflection;
    public SpriteRenderer glow;
    public SpriteRenderer[] fog;
    public SpriteRenderer[] rootThorns;

    Transform player;
    PlayerLight playerLight;
    PlayerRespawn respawn;
    SpriteRenderer reflected, source;
    float endTime = -1f;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        playerLight = player.GetComponent<PlayerLight>();
        respawn = player.GetComponent<PlayerRespawn>();
        source = player.GetComponent<SpriteRenderer>();
        reflected = reflection.GetComponent<SpriteRenderer>();
        root.FinalLightGiven += OnRoot;
    }

    void OnDestroy() { if (root != null) root.FinalLightGiven -= OnRoot; }

    void OnRoot(TreeHeart heart)
    {
        endTime = Time.time;
        water.WakeEverything(root.LightPoint);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.R)) return;
        if (endTime < 0f) respawn.Respawn();
        else Reload(gameObject.scene.path);
    }

    public static void Reload(string path)
    {
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,
            new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#endif
    }

    void LateUpdate()
    {
        bool overWater = water.TryPool(player.position.x, out float y) && player.position.y > y;
        reflection.gameObject.SetActive(overWater);
        if (overWater)
        {
            reflection.position = new Vector3(player.position.x, 2f * y - player.position.y, 0f);
            Vector3 s = player.localScale;
            reflection.localScale = new Vector3(s.x, -s.y, 1f);
            reflected.sprite = source.sprite;
        }
        float a = playerLight.LightCount > 0 ? 0.55f : 0.08f;
        Color c = glow.color;
        c.a = Mathf.MoveTowards(c.a, a, 2f * Time.deltaTime);
        glow.color = c;
        glow.transform.position = player.position;

        if (endTime < 0f) return;
        float t = Mathf.Clamp01((Time.time - endTime) / 4f);
        foreach (SpriteRenderer f in fog) { Color k = f.color; k.a = Mathf.Min(k.a, 1f - t); f.color = k; }
        foreach (SpriteRenderer r in rootThorns) r.color = Color.Lerp(r.color, new Color(1f, 0.6f, 0.8f), t);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 45) };
        LevelProgress p = LevelProgress.Current;
        string light = playerLight == null || playerLight.LightCount > 0 ? "光：在身上" : "光：在水里";
        GUI.Label(new Rect(12, 8, Screen.width, 40), $"种子 {(p ? p.SeedCount : 0)}/3   {light}   ←→/AD 走  空格 跳(可二段)  E 放光/收光  R 回检查点", style);
        if (endTime > 0f)
            GUI.Label(new Rect(12, 44, Screen.width, 60), "断根醒了，整片沼泽变回从前。第四关灰盒结束，按 R 重来。", style);
    }
}
