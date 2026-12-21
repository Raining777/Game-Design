using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PassingLight
{
    public sealed partial class PassingLightUI
    {
        public Button continueRun, chapters, mapBack;
        public Button[] routes;
        RectTransform coverArt, contents, indexPage;
        public bool MapOpen => indexPage && indexPage.gameObject.activeSelf;

        void BuildIndex(RectTransform parent)
        {
            contents=Middle(parent,"Contents",0,0,1280,720);
            indexPage=Middle(parent,"Chapters",0,0,1280,720);
            bool saved=PassingLightGame.Saved>0;
            int y=saved?355:383;
            continueRun=Choice(contents,"Continue",308,y,30);
            continueRun.gameObject.SetActive(saved);
            if(saved)y+=55;
            startButton=Choice(contents,"Begin Journey",308,y,saved?26:30);
            chapters=Choice(contents,"Chapters",308,y+55,26);
            howButton=Choice(contents,"How to Play",308,y+110,26);
            menuOptions=Choice(contents,"Settings",308,y+165,26);
            quitButton=Choice(contents,"Quit",308,y+220,26);
            routes=new Button[3];
            string[] names={"I    The Valley","II    The Sleeping Sea","III    The Ancient Tree"};
            for(int i=0;i<3;i++){
                bool unlocked=i<PassingLightGame.Unlocked;
                var b=routes[i]=Choice(indexPage,names[i],308,381+68*i,25,430);
                b.interactable=unlocked;
                if(!unlocked){
                    b.gameObject.AddComponent<CanvasGroup>().alpha=.46f;
                    Type(indexPage,"Locked",574,381+68*i,100,40,17,Ivory);
                }
            }
            mapBack=Choice(indexPage,"Back",308,620,26);
            indexPage.gameObject.SetActive(false);
            StartCoroutine(DriftCover());
        }

        System.Collections.IEnumerator DriftCover()
        {
            while(coverArt){
                float t=Time.unscaledTime*.14f;
                coverArt.localScale=Vector3.one*(1.045f+.012f*Mathf.Sin(t));
                coverArt.anchoredPosition=new Vector2(12*Mathf.Sin(t*.76f),5*Mathf.Cos(t));
                yield return null;
            }
        }
        public void ToggleMap(bool open)
        {
            contents.gameObject.SetActive(!open);
            indexPage.gameObject.SetActive(open);
            Focus(open?routes[0]:chapters);
        }
    }

    public sealed partial class PassingLightGame
    {
#if UNITY_EDITOR
        const string Key="PL.EditorReview.2.";
#else
        const string Key="PL.Journey.2.";
#endif
        public static int Saved=>Mathf.Clamp(PlayerPrefs.GetInt(Key+"last"),0,3);
        public static int Unlocked=>Mathf.Clamp(PlayerPrefs.GetInt(Key+"open",1),1,3);
        [Serializable] class Trail {
            public int mask;
            public string checkpoint;
            public string[] seeds, gaps;
        }
        string Slot=>Key+"chapter"+chapter;
        static int resume;
        PlayerRespawn traveller;
        Seed[] fruit;
        BreakableSilk[] threads;
        CheckpointNotifier[] flags;
        bool finished, dirty;
        static string Id(Component c)=>c.name+"@"+c.transform.GetSiblingIndex();

        void SetupJourney()
        {
            if(!isMenu)return;
            Bind(ui.chapters,()=>ui.ToggleMap(true));
            Bind(ui.mapBack,()=>ui.ToggleMap(false));
            Bind(ui.continueRun,()=>OpenChapter(Saved,true));
            for(int i=0;i<3;i++){
                int n=i+1;
                Bind(ui.routes[i],()=>OpenChapter(n,n==Saved));
            }
        }

        void OpenChapter(int n,bool load)
        {
            if(n<1 || n>Unlocked)return;
            if(!load && PlayerPrefs.HasKey(Key+"chapter"+n)){
                Ask("Start this chapter again?","This replaces its saved checkpoint and seeds.","Start",()=>LaunchChapter(n,false));
                return;
            }
            LaunchChapter(n,load);
        }

        void LaunchChapter(int n,bool load)
        {
            resume=load?n:0;
            completedMask=(1<<(n-1))-1;
            StartCoroutine(Load("Level0"+n));
        }
        void PrepareChapter()
        {
            if(previewInPlace || !SessionReady())return;
            fruit=FindObjectsOfType<Seed>().OrderBy(x=>x.transform.position.x).ToArray();
            threads=FindObjectsOfType<BreakableSilk>();
            flags=FindObjectsOfType<CheckpointNotifier>();
            PlayerPrefs.SetInt(Key+"open",Mathf.Max(chapter,Unlocked));
            if(resume==chapter && PlayerPrefs.HasKey(Slot)){
                var data=JsonUtility.FromJson<Trail>(PlayerPrefs.GetString(Slot));
                if(data!=null){
                    completedMask=data.mask;
                    foreach(var f in fruit) if(data.seeds!=null && data.seeds.Contains(Id(f)))f.RestoreCollected();
                    foreach(var w in threads) if(data.gaps!=null && data.gaps.Contains(w.name))w.RestoreGap();
                    var flag=flags.FirstOrDefault(x=>x.name==data.checkpoint);
                    if(flag){
                        traveller.respawnPoint=flag.transform.position;
                        traveller.Respawn();
                    }
                }
            }
            resume=0;
            foreach(var f in fruit)f.Collected+=_=>dirty=true;
            foreach(var w in threads)w.Snapped+=(_,point)=>dirty=true;
            traveller.CheckpointChanged+=MarkTrail;
            SaveTrail();
        }
        bool SessionReady(){
            traveller=FindObjectOfType<PlayerRespawn>();
            return traveller && LevelProgress.Current && Session!=null;
        }
        void MarkTrail()=>dirty=true;
        void LateUpdate(){if(dirty)SaveTrail();}
        void OnApplicationQuit(){SaveTrail();}
        void OnApplicationPause(bool paused){if(paused)SaveTrail();}
        void ClearTrail(){
            finished=false;
            PlayerPrefs.DeleteKey(Slot);
            dirty=true;
        }
        void SaveTrail()
        {
            dirty=false;
            if(!traveller || fruit==null || finished || previewInPlace)return;
            var flag=flags.FirstOrDefault(x=>x && Vector2.Distance(x.transform.position,traveller.respawnPoint)<.08f);
            var data=new Trail{
                mask=completedMask,
                checkpoint=flag?flag.name:"",
                seeds=fruit.Where(x=>x && x.Taken).Select(x=>Id(x)).ToArray(),
                gaps=threads.Where(x=>x && x.IsBroken).Select(x=>x.name).ToArray()
            };
            PlayerPrefs.SetString(Slot,JsonUtility.ToJson(data));
            PlayerPrefs.SetInt(Key+"last",chapter);
            PlayerPrefs.Save();
        }
        void FinishChapter()
        {
            if(previewInPlace)return;
            finished=true;
            int next=Mathf.Min(3,chapter+1);
            PlayerPrefs.SetInt(Key+"open",Mathf.Max(Unlocked,next));
            PlayerPrefs.SetInt(Key+"last",chapter==3?0:next);
            if(chapter<3)PlayerPrefs.DeleteKey(Key+"chapter"+next);
            PlayerPrefs.Save();
        }
    }
}
