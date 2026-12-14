using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CoralWashPreview
{
    const string ScenePath = "Assets/Art/Backgrounds/Level02/Level02_CoralWash_Playtest.unity";
    const string WidePath = "Assets/Art/Backgrounds/Level02/Level02_CoralWash_4x1_Playtest.unity";
    const string RevisedPath = "Assets/Art/Backgrounds/Level02/Level02_CoralWash_Revised_Playtest.unity";
    const string Pending = "CoralWash.OpenGameView";
    const string Next = "CoralWash.StartAfterStop";
    const string StartAt = "CoralWash.StartAt";
    const string Request = "Library/CoralWashRevised.request";

    [MenuItem("Tools/Level 02/Play Coral Wash")]
    public static void Play() => StartPreview(ScenePath);

    [MenuItem("Tools/Level 02/Play Coral Wash 4x1")]
    public static void PlayWide() => StartPreview(WidePath);

    [MenuItem("Tools/Level 02/Play Coral Wash Revised 3x1")]
    public static void PlayRevised() => StartPreview(RevisedPath);

    [MenuItem("Tools/Level 02/Play from Crab Reef")]
    public static void PlayCrabReef() => StartPreview(RevisedPath, "reef");

    [MenuItem("Tools/Level 02/Play from Jellyfish")]
    public static void PlayJellyfish() => StartPreview(RevisedPath, "jelly");

    static bool IsPreview(string path) => path == ScenePath || path == WidePath || path == RevisedPath;

    static void StartPreview(string path, string entry = "")
    {
        if (EditorApplication.isPlaying)
        {
            var active = SceneManager.GetActiveScene().path;
            if (!IsPreview(active)) return;
            SessionState.SetString(Next, path);
            SessionState.SetString(StartAt, entry);
            EditorApplication.ExitPlaymode();
            return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(path);
        SessionState.SetBool(Pending, true);
        SessionState.SetString(StartAt, entry);
        Debug.Log("[CoralWash] Loaded in editor: " + path);
        EditorApplication.delayCall += EditorApplication.EnterPlaymode;
    }

    [InitializeOnLoadMethod]
    static void Register()
    {
        EditorApplication.playModeStateChanged -= OnPlayState;
        EditorApplication.playModeStateChanged += OnPlayState;
        if (System.IO.File.Exists(Request))
        {
            string entry = System.IO.File.ReadAllText(Request).Trim();
            System.IO.File.Delete(Request);
            EditorApplication.delayCall += () => StartPreview(RevisedPath, entry);
        }
    }

    static void OnPlayState(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            var path = SessionState.GetString(Next, "");
            SessionState.EraseString(Next);
            var entry = SessionState.GetString(StartAt, "");
            SessionState.EraseString(StartAt);
            if (IsPreview(path))
                EditorApplication.delayCall += () => StartPreview(path, entry);
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
        SessionState.EraseBool(Pending);
        var current = SceneManager.GetActiveScene().path;
        if (!IsPreview(current)) return;
        EditorApplication.isPaused = false;
        EditorApplication.ExecuteMenuItem("Window/General/Game");
        EditorApplication.update += Verify;
    }

    static void Verify()
    {
        if (EditorApplication.isPlaying && Time.frameCount < 5) return;
        EditorApplication.update -= Verify;
        if (!EditorApplication.isPlaying) return;
        var bg = Object.FindObjectOfType<BackgroundParallax>();
        var camera = Camera.main;
        var target = camera.GetComponent<CameraFollow>().target;
        var sr = bg.GetComponent<SpriteRenderer>();
        if (SceneManager.GetActiveScene().path == RevisedPath)
        {
            var entry = SessionState.GetString(StartAt, "");
            SessionState.EraseString(StartAt);
            if (entry == "reef" || entry == "jelly")
            {
                var player = target.GetComponent<Rigidbody2D>();
                // Only reposition the running preview, after Awake has recorded patrol/rest origins.
                if (entry == "reef")
                {
                    var crab = Object.FindObjectOfType<Crab>().GetComponent<Rigidbody2D>();
                    crab.position = new Vector2(39.2f, crab.position.y);
                    player.position = crab.position + Vector2.up * 1.28f;
                    Debug.Log($"[CoralWash] Crab reef preview, player={player.position}, crab={crab.position}");
                }
                else
                {
                    var low = System.Array.Find(Object.FindObjectsOfType<Jellyfish>(),
                        j => j.name.StartsWith("Jellyfish_1 "));
                    if (!low) { Debug.LogWarning("[CoralWash] First jellyfish missing."); return; }
                    // Drop onto the bell, far enough right to clear the current.
                    var bounds = low.GetComponent<BoxCollider2D>().bounds;
                    player.position = new Vector2(bounds.center.x + .59f, bounds.max.y + 2.3f);
                    Debug.Log($"[CoralWash] Jellyfish preview, player={player.position}, bell={bounds.center}");
                }
                player.velocity = Vector2.zero;
                target.GetComponent<PlayerController>().ResetJumps();
                camera.transform.position = (Vector3)player.position + camera.GetComponent<CameraFollow>().offset;
            }
            var size = sr.bounds.size;
            Debug.Log($"[CoralWash] Imported {sr.sprite.texture.width}x{sr.sprite.texture.height}, world size {size}, view {camera.aspect}");
            if (System.IO.Directory.Exists("Builds") && !System.IO.File.Exists("Builds/CoralWash-Revised-Start.png"))
            {
                RenderView(camera, bg, "Crab", new Vector3(23f, 3.5f, -10f));
                RenderView(camera, bg, "Ascent", new Vector3(68f, 9f, -10f));
                ScreenCapture.CaptureScreenshot("Builds/CoralWash-Revised-Start.png");
            }
        }
        Debug.Log($"[CoralWash] Play active. Scene={SceneManager.GetActiveScene().name}, sprite={sr.sprite.name}, visible={sr.isVisible}, player={target.name}, camera={camera.pixelWidth}x{camera.pixelHeight}, order={sr.sortingOrder}");
    }

    // Render a single framing check without moving the player or advancing physics.
    static void RenderView(Camera camera, BackgroundParallax bg, string label, Vector3 position)
    {
        int w = camera.pixelWidth, h = camera.pixelHeight;
        var rt = RenderTexture.GetTemporary(w, h, 24);
        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;
        var previousCamera = camera.transform.position;
        var previousPosition = bg.transform.position;
        var previousScale = bg.transform.localScale;
        var pixels = new Texture2D(w, h, TextureFormat.RGB24, false);
        try
        {
            camera.transform.position = position;
            camera.targetTexture = rt;
            bg.SendMessage("LateUpdate");
            camera.Render();
            RenderTexture.active = rt;
            pixels.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            pixels.Apply();
            System.IO.File.WriteAllBytes("Builds/CoralWash-Revised-" + label + ".png", pixels.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = previousTarget;
            camera.transform.position = previousCamera;
            bg.transform.position = previousPosition;
            bg.transform.localScale = previousScale;
            RenderTexture.active = previousActive;
            RenderTexture.ReleaseTemporary(rt);
            Object.Destroy(pixels);
        }
    }
}
