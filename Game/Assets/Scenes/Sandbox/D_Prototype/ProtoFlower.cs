using System.Collections.Generic;
using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 5: a sleeping flower, woken by a loop around it.
public class ProtoFlower : MonoBehaviour
{
    public float loopDiameter = 3f;
    public float tailGain = 4f;
    public Vector2 launch = new Vector2(0f, 15f);
    [Tooltip("Not zero: launch towards this point, keeping the speed above")]
    public Vector2 launchAt;
    public GameObject seed;          // Appears when the flower opens
    public ProtoThorn[] thorns;      // These bloom together with the flower
    public SpriteRenderer[] petals;
    public SpriteRenderer heart;
    public bool isFinal;

    public static readonly List<ProtoFlower> All = new List<ProtoFlower>();
    public float TailNeeded => Mathf.PI * loopDiameter;
    public bool Circled { get; private set; }
    public bool CanCircle => !isFinal || (LevelProgress.Current != null && LevelProgress.Current.CanExit);

    float bloom;

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }
    void Start() { if (seed != null) seed.SetActive(false); }

    public void Circle(ProtoFlight flight)
    {
        Circled = true;
        if (seed != null) seed.SetActive(true);
        foreach (ProtoThorn t in thorns) t.Bloom();
        flight.Bloomed(isFinal ? Vector2.zero : Launch(flight), tailGain);
        flight.Say(isFinal ? "按 E，把整条尾巴送出去" : "花醒了，尾巴 +" + tailGain.ToString("0") + " 格", isFinal ? 999f : 1.5f);
    }

    Vector2 Launch(ProtoFlight flight)
    {
        if (launchAt == Vector2.zero) return launch;
        return (launchAt - (Vector2)flight.transform.position).normalized * launch.magnitude;
    }

    void Update()
    {
        if (!Circled || bloom >= 1f) return;
        bloom = Mathf.Min(1f, bloom + Time.deltaTime * 2f);
        Color open = isFinal ? new Color(0.98f, 0.62f, 0.2f) : new Color(0.78f, 0.33f, 0.55f);
        foreach (SpriteRenderer p in petals) p.color = Color.Lerp(p.color, open, bloom);
        heart.color = Color.Lerp(heart.color, new Color(1f, 0.85f, 0.3f), bloom);
        transform.localScale = Vector3.one * (1f + 0.15f * Mathf.Sin(bloom * Mathf.PI));
    }
}
