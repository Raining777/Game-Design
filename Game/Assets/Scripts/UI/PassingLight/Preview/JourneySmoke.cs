#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System.Linq;
using View = PassingLight.PassingLightGame.View;

namespace PassingLight
{
    // Exercises real scene transitions and trigger colliders. Traversal between
    // landmarks is simulated, so platforming still needs a human playthrough.
    public sealed class JourneySmoke : MonoBehaviour
    {
        int checks;
        float deadline;
        PassingLightGame Flow => PassingLightGame.Active;
        void Check(bool ok,string detail)
        {
            Debug.Log((ok?"JOURNEY_PASS ":"JOURNEY_FAIL ")+detail);
            if(!ok) { EditorApplication.Exit(1); throw new System.InvalidOperationException(detail); }
            checks++;
        }
        void Update()
        {
            if(Time.realtimeSinceStartup>deadline) Check(false,"Timeout in "+SceneManager.GetActiveScene().name);
        }
        IEnumerator AwaitView(string scene,View view)
        {
            float end=Time.realtimeSinceStartup+10;
            while(Time.realtimeSinceStartup<end && (!Flow || Flow.gameObject.scene.name!=scene || Flow.Current!=view))
                yield return null;
            Check(Flow && Flow.gameObject.scene.name==scene && Flow.Current==view,scene+" "+view);
        }
        IEnumerator MoveTo(Transform player,Vector3 point)
        {
            var rb=player.GetComponent<Rigidbody2D>();
            rb.velocity=Vector2.zero;
            rb.position=point;
            player.position=point;
            Physics2D.SyncTransforms();
            yield return new WaitForSecondsRealtime(.12f);
        }
        void CheckPainting(GameObject panel, string asset)
        {
            var layers=panel.GetComponentsInChildren<UnityEngine.UI.RawImage>(true);
            Check(layers.Any(i=>i.texture && i.texture.name==asset && i.texture.width>=900),
                panel.name+" illustration "+asset);
        }
        IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);
            deadline=Time.realtimeSinceStartup+150;
            yield return null;
            yield return AwaitView("MainMenu",View.Menu);
            yield return new WaitForSecondsRealtime(.45f);
            var music=Flow.GetComponent<JourneySound>();
            Check(music.CurrentTrack=="Cover" && music.AudibleSource,"cover music");
            Flow.ui.chapters.onClick.Invoke();
            Check(Flow.ui.MapOpen && Flow.ui.routes[0].interactable,"chapter index");
            Flow.ui.mapBack.onClick.Invoke();
            Check(!Flow.ui.MapOpen,"chapter index back");
            CheckPainting(Flow.ui.menu,"Cover");
            CheckPainting(Flow.ui.controls,"Valley");
            CheckPainting(Flow.ui.options,"Crossing");
            Flow.ui.menuOptions.onClick.Invoke();
            yield return AwaitView("MainMenu",View.Options);
            Check(Flow.ui.volume.gameObject.activeInHierarchy,"volume control visible");
            Flow.ui.backOptions.onClick.Invoke();
            Flow.ui.howButton.onClick.Invoke();
            yield return AwaitView("MainMenu",View.Controls);
            Flow.ui.controlsBack.onClick.Invoke();
            Flow.ui.quitButton.onClick.Invoke();
            yield return AwaitView("MainMenu",View.Confirm);
            Flow.ui.cancelButton.onClick.Invoke();
            yield return AwaitView("MainMenu",View.Menu);
            Flow.ui.startButton.onClick.Invoke();
            if(Flow.Current==View.Confirm)Flow.Accept();
            yield return AwaitView("MainMenu",View.Story);
            for(int i=0;i<4;i++) {
                if(i>0)Flow.ui.storyNext.onClick.Invoke();
                yield return new WaitForSecondsRealtime(.52f);
                var painting=Flow.ui.prologue.GetComponentsInChildren<UnityEngine.UI.RawImage>()
                    .FirstOrDefault(img=>img.enabled && img.texture && img.texture.name=="Page"+i);
                Check(painting && Flow.ui.storyNumber.text==(i+1)+" / 4" && Flow.ui.storyText.color.a>.95f,"Illustrated page "+(i+1));
            }
            Flow.ui.storySkip.onClick.Invoke();
            Check(Object.FindObjectOfType<LanternCurtain>()!=null,"Loading curtain");
            for(int chapter=1;chapter<=3;chapter++)
            {
                string scene="Level0"+chapter;
                yield return AwaitView(scene,View.Title);
                Check(Flow.ui.titleChapter.text==new[]{"","CHAPTER ONE","CHAPTER TWO","CHAPTER THREE"}[chapter],scene+" chapter label");
                string plate=new[]{"","Valley","Coast","Redwood"}[chapter];
                var entrance=Camera.main;
                Check(entrance && entrance.enabled && Flow.ui.title.activeInHierarchy &&
                    !Flow.ui.title.GetComponentsInChildren<UnityEngine.UI.RawImage>().Any(i=>i.texture && i.texture.name==plate),
                    scene+" live chapter entrance");
                CheckPainting(Flow.ui.pause,plate);
                CheckPainting(Flow.ui.confirm,plate);
                CheckPainting(Flow.ui.options,plate);
                Flow.ui.titleEnter.onClick.Invoke();
                yield return AwaitView(scene,View.Playing);
                Check(entrance && entrance==Camera.main,scene+" continuous camera");
                if(chapter>1)
                {
                    LevelProgress.Current.CollectSeed();
                    Flow.Pause();
                    Flow.AskRestart();
                    Flow.Accept();
                    yield return AwaitView(scene,View.Title);
                    Flow.EnterPlay();
                    yield return AwaitView(scene,View.Playing);
                    Check(PassingLightGame.JourneySeeds==(chapter-1)*3,scene+" restart keeps previous chapters");
                }
                var player=FindObjectOfType<PlayerController>().transform;
                yield return new WaitForSeconds(.35f);
                var motion=FindObjectOfType<FireflyMotion>().GetComponent<Animator>();
                Check(motion.runtimeAnimatorController.animationClips.Length==8,scene+" all eight player clips");
                Check(FindObjectsOfType<SeedPickupEffect>().Count(e=>e.effect && e.GetComponentInChildren<Animator>())==3,scene+" pickup effects");
                var rb=player.GetComponent<Rigidbody2D>();
                rb.velocity=Vector2.up*6;
                yield return new WaitForSeconds(.07f);
                Check(motion.GetCurrentAnimatorStateInfo(0).IsName("FireflyJump"),scene+" jump animation");
                yield return new WaitForSeconds(.65f);
                music=Flow.GetComponent<JourneySound>();
                Check(music.CurrentTrack==new[]{"","Valley","Reef","Tree"}[chapter] && music.AudibleSource,scene+" score");
                Check(new[]{"Grass2","Grass6","Grass8"}.All(key=>Resources.Load<AudioClip>("Foley/"+key)),
                    scene+" movement recordings loaded");
                var movement = player.GetComponent<PlayerController>();
                Check(movement.InWater == (chapter == 2), scene+" water state");
                if (chapter == 2)
                    Check(Mathf.Approximately(player.GetComponent<Rigidbody2D>().gravityScale, movement.waterGravityScale), "underwater gravity");
                var renderers=FindObjectsOfType<SpriteRenderer>();
                string backdrop=chapter==1 ? "Glade" : chapter==2 ? "Reef" : "Level03NightGrove";
                Check(renderers.Any(r=>r.sprite && r.sprite.name==backdrop && r.enabled && !r.forceRenderingOff),scene+" visible "+backdrop);
                if(chapter==1)
                {
                    Check(FindObjectsOfType<MeshRenderer>().Count(r=>r.name=="Willow limb" && r.enabled && !r.forceRenderingOff)==16,
                        "three chime boughs and two forked seed branches");
                    Check(!renderers.Any(r=>r.name.StartsWith("BellBranch_") && !r.forceRenderingOff),"no detached branch art");
                    foreach(var ledge in FindObjectsOfType<BoxCollider2D>().Where(c=>c.name.StartsWith("HighLedge_Seed")))
                        Check(renderers.Any(r=>r.sprite && (r.sprite.name=="Object_16" || r.sprite.name=="Object_19") &&
                            r.bounds.min.y<0 && r.bounds.Contains(ledge.bounds.center) && !r.forceRenderingOff),ledge.name+" grounded tree");
                    Check(FindObjectsOfType<WindChime>().Count(w=>w.UsesPlayerLight)==3,"three active light chimes");
                    Check(FindObjectOfType<ExitFlower>().GetComponentInChildren<Animator>(),"gate animation");
                }
                if(chapter==2)
                {
                    Check(renderers.Count(r=>r.sprite && r.sprite.name=="Jellyfish" && r.sortingOrder==-4 &&
                        r.enabled && !r.forceRenderingOff)==30,"decorative jellyfish");
                    Check(!renderers.Any(r=>r.sprite && r.sprite.name=="fish_blue" && !r.forceRenderingOff),"no replacement fish");
                    var path=FindObjectsOfType<MeshRenderer>().First(r=>r.sharedMaterial && r.sharedMaterial.shader.name=="Passing Light/Seabed Pebbles");
                    var props=new MaterialPropertyBlock();
                    path.GetPropertyBlock(props);
                    Check(props.GetTexture("_MainTex")==Resources.Load<Texture2D>("Grove/Shore"),"shore texture");
                    Check(FindObjectsOfType<Jellyfish>().Count(j=>j.GetComponentInChildren<Animator>())==4,"jellyfish controllers");
                    Check(FindObjectOfType<BackgroundParallax>() && FindObjectOfType<CrabVisualFacing>(),"coral and crab");
                    var crab=FindObjectOfType<Crab>();
                    crab.Wake();
                    yield return new WaitForSeconds(.12f);
                    Check(crab.GetComponentInChildren<Animator>().GetBool("Awake"),"crab animated wake");
                    crab.Sleep();
                }
                if(chapter==3)
                {
                    Check(FindObjectsOfType<FallingLeaf>().Length>0,"falling leaf stream");
                    Check(FindObjectOfType<BendingBranch>() && FindObjectOfType<DryLeaf>() && FindObjectOfType<BreakableSilk>(),"branch, dry leaf and silk");
                    Check(FindObjectsOfType<DryLeaf>().Count(l=>l.name.StartsWith("DryLeaf_Stair_"))==3,"leaf stairs");
                    Check(FindObjectsOfType<BendingBranch>().Length==2,"both bending branches");
                }
                var progress=LevelProgress.Current;
                Check(progress && progress.SeedCount==0 && Flow.Session!=null,scene+" fresh progress");
                Check(FindObjectsOfType<CameraFollow>().Single().target==player,scene+" camera");
                Check(FindObjectsOfType<PlayerVisualGlow>().Single().characterSprite!=null,scene+" firefly");
                Check(FindObjectsOfType<CheckpointNotifier>().Length==(chapter==2?4:chapter==3?6:2),scene+" checkpoints");
                Check(!FindObjectsOfType<Transform>(true).Any(t=>t.GetComponents<MonoBehaviour>().Any(m=>m==null)),scene+" no missing scripts");
                Flow.Pause();
                Check(Time.timeScale==0 && !player.GetComponent<PlayerController>().enabled,scene+" pause");
                Flow.ui.pauseOptions.onClick.Invoke();
                Check(Flow.Current==View.Options && Time.timeScale==0,scene+" settings paused");
                Flow.ui.backOptions.onClick.Invoke();
                Check(Flow.Current==View.Paused && Time.timeScale==0,scene+" back to pause");
                Flow.Resume();
                yield return AwaitView(scene,View.Playing);
                progress.ReachExit();
                Check(Flow.Current==View.Playing,scene+" locked exit");
                var seeds=FindObjectsOfType<Seed>().OrderBy(s=>s.name).ToArray();
                Check(seeds.Length==3,scene+" seed instances");
                int count=0;
                foreach(var seed in seeds)
                {
                    yield return MoveTo(player,seed.transform.position);
                    count++;
                    Check(progress.SeedCount==count && Flow.ui.seedText.text==count+" / 3",scene+" pickup "+count);
                    if(count==1)
                    {
                        foreach(var cp in FindObjectsOfType<CheckpointNotifier>().OrderBy(c=>c.name))
                        {
                            yield return MoveTo(player,cp.transform.position);
                            Check(Vector2.Distance(player.GetComponent<PlayerRespawn>().respawnPoint,cp.transform.position)<.1f,scene+" saved checkpoint");
                            int before = player.GetComponent<PlayerRespawn>().RecoveryCount;
                            HazardEvents.HitPlayer(gameObject);
                            Check(Vector2.Distance(player.position,cp.transform.position)<.1f,scene+" exact respawn "+cp.name);
                            yield return AwaitView(scene,View.Playing);
                            Check(player.GetComponent<PlayerRespawn>().RecoveryCount == before + 1, scene+" single recovery");
                            var controller=player.GetComponent<PlayerController>();
                            // Checkpoint_0 is above the root bank. Verify the landing using the player ground sensor.
                            bool onBank = chapter==3 && cp.name=="Checkpoint_0";
                            if (chapter == 2)
                                Check(controller.InWater && Mathf.Approximately(player.GetComponent<Rigidbody2D>().gravityScale, controller.waterGravityScale), "water after "+cp.name);
                            bool settled = onBank
                                ? Mathf.Abs(player.position.x-cp.transform.position.x)<.15f &&
                                  Mathf.Abs(player.GetComponent<Collider2D>().bounds.min.y-4.2f)<.1f &&
                                  Physics2D.OverlapCircle(controller.groundCheck.position,controller.groundRadius,controller.groundLayer)
                                : Vector2.Distance(player.position,cp.transform.position)<1;
                            // The maze checkpoint drops the player onto the inclined white thread below it.
                            if (chapter == 3 && cp.name == "Checkpoint_5")
                            {
                                var spoke = FindObjectsOfType<BoxCollider2D>().Single(c => c.name.StartsWith("Thread_Spoke3_08"));
                                settled = controller.HasSupport() && player.GetComponent<Collider2D>().IsTouching(spoke);
                            }
                            Check(progress.SeedCount==1 && settled,scene+" recovery "+cp.name+" at "+player.position);
                        }
                    }
                }
                if(chapter<3)
                {
                    var gate=FindObjectsOfType<ExitFlower>().Single();
                    Check(gate.IsOpen,scene+" exit unlocked");
                    if(chapter==2)
                    {
                        var clam=gate.GetComponent<ExitClam>();
                        Check(clam!=null,"clam present");
                        yield return MoveTo(player,gate.transform.position+Vector3.left*2.5f);
                        yield return new WaitForSecondsRealtime(5f);
                        Check(!clam.transform.Find("Blocker").GetComponent<Collider2D>().enabled,"clam physically open");
                    }
                    yield return MoveTo(player,gate.transform.position);
                    yield return AwaitView(scene,View.Complete);
                    Check(PassingLightGame.JourneySeeds==chapter*3,scene+" running total");
                    CheckPainting(Flow.ui.complete,chapter==1?"Cover":"Crossing");
                    Flow.ui.completeNext.onClick.Invoke();
                }
                else
                {
                    var heart=FindObjectOfType<TreeHeart>();
                    Check(heart.CanReceiveLight,"heart accepts light");
                    heart.Wake();
                    yield return AwaitView(scene,View.ChapterEnd);
                    foreach(var art in new[]{"Redwood","Coast","dawn","Bud"}) CheckPainting(Flow.ui.demoEnd,art);
                    Check(PassingLightGame.JourneySeeds==9,"all nine seeds");
                    Check(Flow.ui.EndingPlaying && Flow.ui.EndFocus.gameObject.activeInHierarchy,"ending controls");
                    yield return new WaitForSecondsRealtime(.5f);
                    yield return new WaitForSecondsRealtime(.65f);
                    Check(Flow.GetComponent<JourneySound>().CurrentTrack=="End" && Flow.GetComponent<JourneySound>().AudibleSource,"ending score");
                    Flow.ui.EndFocus.onClick.Invoke();
                    Check(!Flow.ui.EndingPlaying && Flow.ui.demoReplay.gameObject.activeInHierarchy,"skip reveals replay");
                    Flow.ui.demoMenu.onClick.Invoke();
                    Flow.ui.cancelButton.onClick.Invoke();
                    Check(Flow.Current==View.ChapterEnd && !Flow.ui.EndingPlaying,"return to result");
                    Flow.ui.demoReplay.onClick.Invoke();
                }
            }
            yield return AwaitView("Level01",View.Title);
            Check(PassingLightGame.JourneySeeds==0,"new journey clears progress");
            Flow.EnterPlay();
            yield return AwaitView("Level01",View.Playing);
            Flow.Pause();
            Flow.ui.menuButton.onClick.Invoke();
            Flow.ui.acceptButton.onClick.Invoke();
            yield return AwaitView("MainMenu",View.Menu);
            Debug.Log("JOURNEY_RESULT "+checks+" passed");
            EditorApplication.Exit(0);
        }
    }
}
#endif
