#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System.Collections;
using System.Linq;

namespace PassingLight
{
    // No input injection. Move to each approach, then let the live physics engine resolve contact.
    public sealed class ContactReview : MonoBehaviour
    {
        public static void Run()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Level01.unity");
            SessionState.SetBool("CheckContacts",true);
            EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }

        [RuntimeInitializeOnLoadMethod]
        static void Boot()
        {
            if (!SessionState.GetBool("CheckContacts",false)) return;
            SessionState.EraseBool("CheckContacts");
            new GameObject("Contact review").AddComponent<ContactReview>();
        }

        PlayerController player;
        Rigidbody2D body;
        Collider2D feet;
        int total,failed;
        readonly WaitForFixedUpdate step=new WaitForFixedUpdate();

        void Check(bool ok,string label)
        {
            total++;
            if(!ok) failed++;
            Debug.Log((ok?"CONTACT_OK ":"CONTACT_FAIL ")+label+" at "+body.position.ToString("F2"));
        }

        void Place(Vector2 point, float vy=0)
        {
            body.position=point;
            body.transform.position=point;
            body.velocity=Vector2.up*vy;
            Physics2D.SyncTransforms();
            body.WakeUp();
        }

        IEnumerator Stand(Collider2D surface,float dx=0)
        {
            var b=surface.bounds;
            Place(new Vector2(b.center.x+dx,b.max.y+.86f),-12);
            for(int i=0;i<5;i++) yield return step;
            Check(feet.IsTouching(surface) && player.HasSupport(),surface.name+" support "+dx);
        }

        IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);
            for(int chapter=1;chapter<=3;chapter++)
            {
                if(chapter>1) yield return SceneManager.LoadSceneAsync("Level0"+chapter);
                yield return new WaitForSecondsRealtime(.5f);
                PassingLightGame.Active.EnterPlay();
                yield return new WaitForSecondsRealtime(1f);
                player=FindObjectOfType<PlayerController>();
                body=player.GetComponent<Rigidbody2D>();
                feet=player.GetComponent<Collider2D>();
                Check(player.HasSupport(),"spawn "+chapter);
                foreach(var flower in FindObjectsOfType<BounceFlower>())
                {
                    flower.Wake();
                    var hit=flower.GetComponent<Collider2D>();
                    int bounces=0;
                    flower.Bounced+=_=>bounces++;
                    foreach(float offset in new[]{0f, .88f})
                    {
                        int before=bounces;
                        var b=hit.bounds;
                        Place(new Vector2(b.center.x+b.extents.x*offset,b.max.y+.98f),-17);
                        for(int t=0;t<6;t++)yield return step;
                        Check(bounces==before+1 && body.velocity.y>0,flower.name+" bounce "+offset);
                        Place(new Vector2(b.center.x,b.max.y+2));
                        yield return step;
                    }
                    flower.Sleep();
                }
                foreach(var bridge in FindObjectsOfType<VineBridge>())
                {
                    var hit=bridge.transform.Find("Platform").GetComponent<Collider2D>();
                    bridge.Wake();
                    yield return step;
                    yield return Stand(hit);
                    bridge.Sleep();
                    yield return step;
                    Check(!hit.enabled,bridge.name+" retract");
                }
                if(chapter==1)
                {
                    var flower=FindObjectsOfType<BounceFlower>().First(f=>f.name.StartsWith("BounceFlower_1"));
                    var b=flower.GetComponent<Collider2D>().bounds;
                    bool bounced=false;
                    flower.Bounced+=_=>bounced=true;
                    Place(new Vector2(b.min.x-feet.bounds.extents.x+.02f,b.min.y+.6f));
                    yield return step;
                    yield return step;
                    Check(!bounced,"flower side stays quiet");
                    foreach(var chime in FindObjectsOfType<WindChime>())
                    {
                        chime.Wake();
                        var bell=chime.GetComponentsInChildren<Transform>().First(x=>x.name=="Bell");
                        Place(bell.position);
                        for(int k=0;k<5;k++)yield return step;
                        Check(chime.IsHolding,chime.name+" grab");
                        chime.ResetToSleep();
                    }
                }
                if(chapter==2)
                {
                    var anemone=FindObjectOfType<Anemone>();
                    anemone.ResetToSleep();
                    bool grabbed=false;
                    anemone.PlayerGrabbed+=_=>grabbed=true;
                    anemone.PlayerReleased+=(_,escaped)=>grabbed=false;
                    var tips=anemone.transform.Find("Tentacles").GetComponent<Collider2D>();
                    for(int i=0;i<35;i++) yield return step;
                    var centerTips=(Vector2)tips.bounds.center;
                    Place(centerTips+Vector2.right*(tips.bounds.extents.x+feet.bounds.extents.x+.12f));
                    for(int i=0;i<3;i++)yield return step;
                    Check(!grabbed,"clear of tentacles");
                    Place(centerTips);
                    for(int i=0;i<3;i++)yield return step;
                    Check(grabbed,"tentacle grab");
                    anemone.Wake();
                    for(int i=0;i<3;i++)yield return step;
                    Check(!grabbed,"tentacle release");
                    var crab=FindObjectOfType<Crab>();
                    crab.Wake();
                    yield return Stand(crab.GetComponent<Collider2D>());
                    float relative=body.position.x-crab.transform.position.x;
                    for(int k=0;k<12;k++)yield return step;
                    Check(Mathf.Abs(body.position.x-crab.transform.position.x-relative)<.13f,"crab carry");
                    var vent=FindObjectOfType<UnderwaterVent>().GetComponent<Collider2D>();
                    Place(vent.bounds.center);
                    for(int k=0;k<5;k++)yield return step;
                    Check(body.velocity.y>0 || body.position.y>vent.bounds.center.y,"vent lift");
                    foreach(var current in FindObjectsOfType<WaterCurrent>())
                    {
                        var center=current.GetComponent<Collider2D>().bounds.center;
                        Place(center);
                        for(int k=0;k<5;k++)yield return step;
                        Check(body.position.x<center.x,current.name+" drift");
                    }
                }
                if(chapter==3)
                {
                    foreach(var root in FindObjectsOfType<GrowingRoot>())
                    {
                        root.Wake();
                        for(int i=0;i<250 && !root.IsFullyGrown;i++)yield return step;
                        yield return Stand(root.transform.Find("Platform").GetComponent<Collider2D>());
                        root.Sleep();
                    }
                    yield return Stand(FindObjectOfType<DryLeaf>().GetComponent<Collider2D>());
                    var wind=FindObjectOfType<WindColumn>().GetComponent<Collider2D>();
                    Place(wind.bounds.center);
                    for(int k=0;k<6;k++)yield return step;
                    Check(body.velocity.y>0,"wind lift");
                    yield return Stand(FindObjectOfType<BendingBranch>().GetComponentInChildren<Collider2D>());
                    foreach(var surface in FindObjectsOfType<BoxCollider2D>())
                        if(surface.name.StartsWith("WebSilk_W") && surface.bounds.size.x>1)
                            yield return Stand(surface);
                }
            }
            Debug.Log($"CONTACT_RESULT {total-failed}/{total}");
            EditorApplication.Exit(failed==0?0:1);
        }
    }
}
#endif
