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

        IEnumerator ReviewWeb()
        {
            var white=FindObjectsOfType<BoxCollider2D>().Where(c=>c.name.StartsWith("Thread_") && !c.GetComponent<BreakableSilk>()).ToArray();
            var gold=FindObjectsOfType<BreakableSilk>().Where(w=>w.name.StartsWith("Thread_")).ToArray();
            Check(white.Length==354 && white.All(c=>c.enabled && !c.isTrigger),"solid white web");
            Check(gold.Length==46 && gold.Count(w=>w.name.Contains("on the way to the heart"))==21,"21 main and 25 side threads");
            var checkpoint=GameObject.Find("Checkpoint_5");
            Place(checkpoint.transform.position);
            for(int t=0;t<42;t++)yield return step;
            Check(player.HasSupport() && feet.IsTouching(white.First(w=>w.name.StartsWith("Thread_Spoke3_08"))),"web checkpoint support");
            // Approach each actual collider from its normal. This checks every break,
            // separately from traversal, without calling Snap or suppressing other walls.
            player.enabled=false;
            var gravity=body.gravityScale;
            body.gravityScale=0;
            foreach(var w in gold.OrderBy(x=>x.name))
            {
                var wall=w.GetComponent<BoxCollider2D>();
                if(!wall){Check(false,w.name+" missing collider");continue;}
                for(int side=1;side>=-1 && !w.IsBroken;side-=2){
                    Vector2 normal=w.transform.up*side;
                    var extent=feet.bounds.extents;
                    var reach=Mathf.Abs(normal.x)*extent.x+Mathf.Abs(normal.y)*extent.y+
                        .5f*wall.size.y*Mathf.Abs(w.transform.lossyScale.y);
                    Vector2 offset=(Vector2)feet.bounds.center-body.position;
                    Place((Vector2)wall.bounds.center+normal*(reach+.07f)-offset);
                    body.velocity=-normal*7;
                    for(int t=0;t<12&&!w.IsBroken;t++)yield return step;
                }
                Check(w.IsBroken&&!wall.enabled,w.name+" opens");
            }
            body.gravityScale=gravity;
            player.enabled=true;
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
                var character=FindObjectOfType<FireflyMotion>();
                var start=body.position;
                foreach(int dir in new[]{-1,1})
                {
                    var scale=player.transform.localScale;
                    scale.x=Mathf.Abs(scale.x)*dir;
                    player.transform.localScale=scale;
                    body.velocity=Vector2.right*dir*player.moveSpeed;
                    yield return null;
                    yield return null;
                    Check(character.transform.lossyScale.x*dir>0,"facing "+chapter+" "+dir);
                }
                Place(start);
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
                    var growing = bridge.GetComponentInChildren<LivingVineBridge>();
                    if (growing) yield return new WaitForSeconds(growing.growSeconds);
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
                    var session=FindObjectOfType<LevelSessionAdapter>();
                    var lantern=player.GetComponent<PlayerLight>();
                    var chimes=FindObjectsOfType<WindChime>();
                    var scenery=FindObjectOfType<ChapterScenery>();
                    var rock=scenery.transform.Find("Level01Cave").GetComponent<SpriteRenderer>();
                    var forest=FindObjectsOfType<SpriteRenderer>().First(s=>s.name=="BG_Level01_Forest");
                    var oldType=body.bodyType;
                    body.bodyType=RigidbodyType2D.Kinematic;
                    foreach(var point in new[]{new Vector2(68,-2.35f),new Vector2(86,-5),new Vector2(100,4.8f),new Vector2(-5,.51f)})
                    {
                        Place(point);
                        yield return null;
                        yield return null;
                        yield return new WaitForSeconds(.4f);
                        bool inside=point.x>0;
                        Check(rock.enabled==inside && forest.forceRenderingOff==inside,"background "+point);
                    }
                    bool badTip=false;
                    session.Notice+=note=>badTip|=note.ToLowerInvariant().Contains("take your light back");
                    foreach(var bell in chimes.Where(c=>c.UsesPlayerLight && c.CanTakeBack))
                    {
                        var point=bell.GetComponentsInChildren<Transform>().First(x=>x.name=="Bell").position;
                        Place(point);
                        yield return new WaitForSeconds(.2f);
                        Check(session.Snapshot.interaction.Contains("E"),bell.name+" give hint");
                        lantern.SendMessage("TryInteract");
                        yield return new WaitForSeconds(.8f);
                        Check(bell.IsAwake && lantern.LightCount==0 && !badTip &&
                              string.IsNullOrEmpty(session.Snapshot.interaction),bell.name+" no reclaim hint");
                        lantern.SendMessage("TryInteract");
                        yield return new WaitForSeconds(.8f);
                        Check(!bell.IsAwake && lantern.LightCount==1,bell.name+" manual reclaim");
                        lantern.ResetAllLight();
                        Place(point);
                        lantern.SendMessage("TryInteract");
                        yield return new WaitForSeconds(.8f);
                        Check(bell.IsAwake && lantern.LightCount==0,bell.name+" lend again");
                        Place(new Vector2(-5,.51f));
                        yield return new WaitForSeconds(1f);
                        Check(!bell.IsAwake && lantern.LightCount==1,bell.name+" automatic return");
                        lantern.ResetAllLight();
                        body.bodyType=RigidbodyType2D.Kinematic;
                    }
                    body.bodyType=oldType;
                    Place(new Vector2(-5,.51f));
                    foreach(var chime in chimes)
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
                        // A retracting root crosses the trunk vent. Isolate each lift test.
                        root.ResetToSleep();
                        Check(!root.transform.Find("Platform").GetComponent<Collider2D>().enabled,root.name+" reset");
                    }
                    foreach(var leaf in FindObjectsOfType<DryLeaf>())
                        yield return Stand(leaf.GetComponent<Collider2D>());
                    var winds=FindObjectsOfType<WindColumn>();
                    Check(winds.Length==2,"both wind columns present");
                    foreach(var column in winds)
                    {
                        var center=column.GetComponent<Collider2D>().bounds.center;
                        Place(center);
                        for(int k=0;k<6;k++)yield return step;
                        Check(body.velocity.y>0 && body.position.y>center.y,column.name+" lift");
                    }
                    var branches=FindObjectsOfType<BendingBranch>();
                    Check(branches.Length==2,"two branch controllers");
                    foreach(var branch in branches)
                    {
                        var deck=branch.GetComponentInChildren<Collider2D>();
                        yield return Stand(deck,.65f);
                        for(int t=0;t<58;t++) yield return step;
                        Check(feet.IsTouching(deck) && Mathf.Abs(Mathf.DeltaAngle(0,branch.transform.eulerAngles.z))>3f,
                              branch.name+" bent under rider");
                        body.velocity=Vector2.up*player.jumpForce;
                        for(int t=0;t<3;t++) yield return step;
                        Check(body.velocity.y>player.jumpForce,branch.name+" spring");
                    }
                    yield return ReviewWeb();
                }
            }
            Debug.Log($"CONTACT_RESULT {total-failed}/{total}");
            EditorApplication.Exit(failed==0?0:1);
        }
    }
}
#endif
