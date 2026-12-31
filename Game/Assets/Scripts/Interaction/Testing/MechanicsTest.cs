using UnityEngine;

// Sandbox only: a list of stations to jump between, with a hint for each. H hides it.
public class MechanicsTest : MonoBehaviour
{
    [System.Serializable]
    public class Station
    {
        public string title;
        [TextArea] public string hint;
        public Vector2 spawn;
    }

    public Station[] stations;

    private PlayerRespawn player;
    private PlayerLight playerLight;
    private WaterLight water;
    private int current;
    private bool show = true;

    private void Start()
    {
        player = FindObjectOfType<PlayerRespawn>();
        playerLight = player.GetComponent<PlayerLight>();
        water = FindObjectOfType<WaterLight>();
        GoTo(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)) show = !show;
        if (water != null && Input.GetKeyDown(KeyCode.G)) water.Mode = (WaterLight.Shrinking)(((int)water.Mode + 1) % 3);
        if (Input.GetKeyDown(KeyCode.N)) GoTo((current + 1) % stations.Length);
        if (Input.GetKeyDown(KeyCode.B)) GoTo((current + stations.Length - 1) % stations.Length);
    }

    private void GoTo(int index)
    {
        current = index;
        player.respawnPoint = stations[index].spawn;
        player.Respawn();
    }

    private void OnGUI()
    {
        if (!show || stations == null || stations.Length == 0) return;
        GUILayout.BeginArea(new Rect(10, 10, 230, 460), GUI.skin.box);
        GUILayout.Label("N = next, B = back, H = hide");
        for (int i = 0; i < stations.Length; i++)
        {
            GUI.color = i == current ? Color.yellow : Color.white;
            if (GUILayout.Button(stations[i].title)) GoTo(i);
        }
        GUI.color = Color.white;
        GUILayout.Label("Light in hand: " + (playerLight.LightCount > 0 ? "yes" : "no"));
        if (water != null)
        {
            GUILayout.Label("Circle: " + LightCircle.Radius.ToString("0.0") + " tiles");
            GUILayout.Label("G = shrinking: " + water.Mode);
        }
        LevelProgress progress = LevelProgress.Current;
        if (progress != null)
        {
            GUILayout.Label("Seeds: " + progress.SeedCount + " / " + progress.RequiredSeeds);
            if (!progress.CanExit && GUILayout.Button("Skip: give all seeds"))
                while (!progress.CanExit) progress.CollectSeed();
        }
        GUILayout.EndArea();

        GUI.Box(new Rect(250, 10, Mathf.Max(200, Screen.width - 260), 44), stations[current].hint);
    }
}
