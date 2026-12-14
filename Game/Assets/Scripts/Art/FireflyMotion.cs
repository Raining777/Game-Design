using UnityEngine;
using System.Linq;

[RequireComponent(typeof(Animator))]
public class FireflyMotion : MonoBehaviour
{
    Animator anim;
    PlayerController player;
    Rigidbody2D body;
    WindChime[] vines;
    float lastX, timer, lastVy;
    bool hanging, airborne;
    Vector3 feet;
    string pose;

    void Start()
    {
        feet = transform.localPosition;
        anim = GetComponent<Animator>();
        player = FindObjectOfType<PlayerController>();
        body = player.GetComponent<Rigidbody2D>();
        vines = FindObjectsOfType<WindChime>();
        lastX = body.position.x;
    }

    void Pose(string state, bool paused = false)
    {
        anim.speed = paused ? 0 : 1;
        if (pose == state && !paused) return;
        if (pose != state || anim.GetCurrentAnimatorStateInfo(0).normalizedTime > .12f)
            anim.Play(state, 0, 0);
        pose = state;
    }

    void LateUpdate()
    {
        if (!body || Time.deltaTime <= 0) return;
        float vx = (body.position.x - lastX) / Time.deltaTime;
        lastX = body.position.x;
        float vy = body.velocity.y;
        var grip = vines.FirstOrDefault(v => v && v.IsHolding);
        bool held = grip != null;
        transform.localPosition = feet + (held && grip.name == "Willow" ? Vector3.down * .4f : Vector3.zero);
        timer -= Time.deltaTime;
        if (held)
        {
            if (!hanging) timer = .16f;
            if (timer > 0) Pose("FireflyGrab");
            else if (Mathf.Abs(vx) < .6f) Pose("FireflyHang");
            else Pose(vx * transform.lossyScale.x > 0 ? "FireflySwingFwd" : "FireflySwingBack");
            airborne = true;
        }
        else
        {
            bool grounded = Physics2D.OverlapCircle(player.groundCheck.position, player.groundRadius, player.groundLayer);
            if (hanging || vy > .4f || (!grounded && vy < -.1f))
            {
                if (vy > 0 && lastVy <= 0) pose = null;
                airborne = true;
                Pose(vy < 0 ? "FireflyFall" : "FireflyJump");
            }
            else if (grounded)
            {
                if (airborne) timer = .12f;
                airborne = false;
                if (timer > 0) Pose("FireflyLand");
                else Pose("RightWalk", Mathf.Abs(body.velocity.x) < .08f);
            }
        }
        hanging = held;
        lastVy = vy;
    }
}
