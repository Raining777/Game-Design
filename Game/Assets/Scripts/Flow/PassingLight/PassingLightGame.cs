using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PassingLight
{
    [DefaultExecutionOrder(-100)]
    public sealed partial class PassingLightGame : MonoBehaviour
    {
        public enum View { Menu, Controls, Story, Title, Playing, Paused, Confirm, Restoring, Complete, ChapterEnd, Loading, Options }
        public PassingLightUI ui;
        public MonoBehaviour levelAdapter;
        public bool isMenu;
        public string playScene = "Level01";
        public string nextScene = "Level02";
        public bool previewInPlace;
        public View Current { get; private set; }
        public ILevelSession Session { get; private set; }
        public static PassingLightGame Active { get; private set; }
        int storyPage;
        int chapter;
        // Each chapter can contribute once, including after a replay.
        static int completedMask;
        public static int JourneySeeds => 3 * ((completedMask & 1) + ((completedMask >> 1) & 1) + ((completedMask >> 2) & 1));
        public static int ChapterOf(string scene) => scene == "Level03" ? 3 : scene == "Level02" ? 2 : 1;

        View confirmOrigin;
        Action confirmAction;
        Coroutine storyTimer, titleTimer, noticeTimer, introChain;
        bool firstRecovery = true;
        readonly string[] lines = {
            "The ancient tree's light nourished the forest and the sea.",
            "Then, one year, the ancient light went out.",
            "The land and the sea fell asleep together.",
            "Only one small light remained."
        };

        void Awake()
        {
            Active=this; Time.timeScale=1;
            chapter=ChapterOf(gameObject.scene.name);
            if(isMenu || gameObject.scene.name=="Level01") completedMask=0;
            if(!ui)ui=GetComponentInChildren<PassingLightUI>(true);
            Session=levelAdapter as ILevelSession;
            ui.ConfigureChapter(chapter);
            ui.OpenBook(isMenu, chapter);
            Wire();
            SetupJourney();
            gameObject.AddComponent<JourneySound>();
            if (!isMenu && !previewInPlace) gameObject.AddComponent<TrailEffects>();
        }
        void Start()
        {
            if(Session!=null) {Session.Changed+=OnSnapshot;Session.Notice+=Notify;Session.RecoveryRequested+=OnFall;Session.ExitReached+=OnExit;OnSnapshot(Session.Snapshot);}
            if(isMenu)SetView(View.Menu);else {PrepareChapter();ShowTitle();}
        }
        void OnDestroy()
        {
            if(Session!=null) {Session.Changed-=OnSnapshot;Session.Notice-=Notify;Session.RecoveryRequested-=OnFall;Session.ExitReached-=OnExit;}
            Time.timeScale=1;if(Active==this)Active=null;
        }
        void Wire()
        {
            Bind(isMenu?ui.menuOptions:ui.pauseOptions,()=>SetView(View.Options));
            Bind(ui.backOptions,CloseOptions);
            Bind(ui.startButton,()=>{
                if(Saved>0)Ask("Begin a new journey?","Continue will switch to the new journey.\nUnlocked chapters stay available.","Begin",BeginJourney);
                else BeginJourney();
            });Bind(ui.howButton,()=>SetView(View.Controls));Bind(ui.controlsBack,()=>SetView(View.Menu));
            Bind(ui.quitButton,()=>Ask("Quit the journey?","Your last checkpoint is saved.","Quit",Quit));
            Bind(ui.storyNext,NextStory);Bind(ui.storySkip,EnterLevel);Bind(ui.titleEnter,EnterPlay);
            Bind(ui.pauseOpen,Pause);Bind(ui.resumeButton,Resume);
            Bind(ui.checkpointButton,AskCheckpoint);Bind(ui.restartButton,AskRestart);Bind(ui.menuButton,AskMenu);
            Bind(ui.cancelButton,Cancel);Bind(ui.acceptButton,Accept);
            Bind(ui.completeNext,ContinueJourney);Bind(ui.completeReplay,AskRestart);Bind(ui.completeMenu,AskMenu);
            Bind(ui.demoReplay,ReplayJourney);Bind(ui.demoMenu,AskMenu);
        }
        void CloseOptions()
        {
            if(Current!=View.Options)return;
            PlayerPrefs.Save();
            SetView(isMenu?View.Menu:View.Paused);
            ui.Focus(isMenu?ui.menuOptions:ui.pauseOptions);
        }
        void Bind(Button b,Action a) {b.onClick.RemoveAllListeners();b.onClick.AddListener(()=>{JourneySound.Play("Choose");a();});}
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(Current==View.Menu && ui.MapOpen)ui.ToggleMap(false);else if(Current==View.Options)CloseOptions();else if(Current==View.ChapterEnd && ui.EndingPlaying)ui.FinishEnding();else if(Current==View.Playing)Pause();else if(Current==View.Paused)Resume();else if(Current==View.Confirm)Cancel();else if(Current==View.Controls || Current==View.Story)SetView(View.Menu);
            }
            if((Current==View.Playing || Current==View.Paused) && Input.GetKeyDown(KeyCode.R))AskCheckpoint();
            if(Current==View.Title && (Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))EnterPlay();
        }
        public void SetView(View v)
        {
            if (v==View.Paused) SaveTrail();
            Current=v;bool playable=v==View.Playing;
            Time.timeScale=(v==View.Options||v==View.Paused||v==View.Confirm||v==View.Complete||v==View.ChapterEnd)?0:1;
            if(v==View.Paused)ui.PlayPauseEntrance();
            if(v==View.Confirm)ui.PlayConfirmEntrance();
            if(v==View.Complete)ui.PlayCompleteEntrance(Session!=null?Session.Snapshot.seedCount:3);
            Session?.SetInputLocked(!playable);
            GameObject panel=null;
            switch(v)
            {
                case View.Options:panel=ui.options;break;
                case View.Menu:panel=ui.menu;break;case View.Controls:panel=ui.controls;break;case View.Story:panel=ui.prologue;break;
                case View.Title:panel=ui.title;break;case View.Paused:panel=ui.pause;break;case View.Confirm:panel=ui.confirm;break;
                case View.Complete:panel=ui.complete;break;case View.ChapterEnd:panel=ui.demoEnd;break;case View.Loading:panel=ui.loading;break;
            }
            ui.ShowOnly(panel,playable);
            if(Session!=null)ui.Apply(Session.Snapshot);
            if(!playable)ui.context.SetActive(false);
            switch(v)
            {
                case View.Options:ui.SelectVolume();break;
                case View.Menu:ui.Focus(ui.MapOpen ? ui.routes[0] : (Saved>0 && ui.continueRun ? ui.continueRun : ui.startButton));break;case View.Controls:ui.Focus(ui.controlsBack);break;
                case View.Story:ui.Focus(ui.storyNext);break;case View.Title:ui.Focus(ui.titleEnter);break;
                case View.Paused:ui.Focus(ui.resumeButton);break;case View.Confirm:ui.Focus(ui.cancelButton);break;
                case View.Complete:ui.Focus(ui.completeNext);break;case View.ChapterEnd:ui.Focus(ui.EndFocus);break;
                case View.Playing:UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);break;
            }
        }
        public void BeginJourney() {storyPage=0;SetView(View.Story);ShowStory();}
        void ShowStory()
        {
            ui.Illustrate(storyPage);
            ui.storyText.text=lines[storyPage];ui.storyNumber.text=(storyPage+1)+" / 4";
            PassingLightUI.SetButtonLabel(ui.storyNext,storyPage==3?"Into the Valley":"Next");
            if(storyTimer!=null)StopCoroutine(storyTimer);storyTimer=StartCoroutine(AutoStory());
        }
        IEnumerator AutoStory()
        {
            if(!ui.AutoPages)yield break;
            float wait=6f;
            while(wait>0f)
            {
                // Slow readers keep the page until their pointer leaves it
                if(UnityEngine.EventSystems.EventSystem.current!=null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()){yield return null;continue;}
                wait-=Time.unscaledDeltaTime;yield return null;
            }
            if(Current==View.Story)NextStory();
        }
        public void NextStory() {if(Current!=View.Story)return;if(++storyPage>=lines.Length)EnterLevel();else ShowStory();}
        public void EnterLevel()
        {
            if(Current==View.Loading)return;if(storyTimer!=null)StopCoroutine(storyTimer);
            if(previewInPlace){ShowTitle();return;}StartCoroutine(Load(playScene));
        }
        IEnumerator Load(string scene)
        {
            if(!Application.CanStreamedLevelBeLoaded(scene)) {Notify("This path is not ready yet. Please try again.");yield break;}
            if(Current==View.Loading)yield break;
            Current=View.Loading;
            var curtain=LanternCurtain.Create();
            ui.canvas.GetComponent<GraphicRaycaster>().enabled=false;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
            yield return curtain.Close();
            Time.timeScale=1;
            var op=SceneManager.LoadSceneAsync(scene);
            curtain.Reveal(op);
            if(op==null){ui.canvas.GetComponent<GraphicRaycaster>().enabled=true;SetView(isMenu?View.Menu:View.Complete);Notify("The path could not be opened.");yield break;}
            while(!op.isDone)yield return null;
        }
        public void ShowTitle()
        {
            SetView(View.Title);if(titleTimer!=null)StopCoroutine(titleTimer);titleTimer=StartCoroutine(TitleWait());
        }
        IEnumerator TitleWait()
        {
            if(!ui.AutoPages)yield break;
            float wait=4.5f;
            while(wait>0f)
            {
                if(UnityEngine.EventSystems.EventSystem.current!=null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()){yield return null;continue;}
                wait-=Time.unscaledDeltaTime;yield return null;
            }
            if(Current==View.Title)EnterPlay();
        }
        public void EnterPlay()
        {
            if(Current!=View.Title)return;if(titleTimer!=null)StopCoroutine(titleTimer);StartCoroutine(UnlockAfterTitle());
        }
        IEnumerator UnlockAfterTitle()
        {
            Current=View.Restoring;
            yield return ui.RevealWorld();
            ui.HideAll();
            SetView(View.Playing);
            if(introChain!=null)StopCoroutine(introChain);introChain=StartCoroutine(IntroToasts());
        }
        IEnumerator IntroToasts()
        {
            if (chapter == 1) Notify("A / D to move    ·    Space twice to double jump    ·    E to share light",4.5f);
            else if (chapter == 2) Notify("Ride the bubbles up. Jump at the top to leave the current.",4.5f);
            else Notify("Stand on a branch tip. Let it bend, then jump for a boost.",4.5f);
            yield return new WaitForSecondsRealtime(4.9f);
            if(Current!=View.Playing)yield break;
            Notify(chapter==1 ? "R to return to your checkpoint    ·    Esc to pause" :
                chapter==2 ? "Blue streams push you sideways. Watch the drifting sparks." :
                "Dry leaves crumble quickly. Keep climbing.",3.5f);
            yield return new WaitForSecondsRealtime(3.9f);
            if(Current!=View.Playing)yield break;
            Notify(chapter==3 ? "Collect three seeds, then give your light to the tree heart." :
                chapter==2 ? "Find three seeds and approach the pearl clam." :
                "Find three seeds to open the flower gate.",3.5f);
        }
        public void Pause() {if(Current==View.Playing)SetView(View.Paused);}
        public void Resume()
        {
            if(Current!=View.Paused)return;
            if(ui.pauseCard!=null){Current=View.Restoring;StartCoroutine(Tween.Fade(ui.pauseCard,0f,0.15f));StartCoroutine(ResumeAfter(.15f));}
            else SetView(View.Playing);
        }
        IEnumerator ResumeAfter(float seconds){yield return new WaitForSecondsRealtime(seconds);SetView(View.Playing);}
        public void AskCheckpoint() {if(Current!=View.Playing&&Current!=View.Paused)return;Ask("Return to the checkpoint?","Your seeds will stay with you.\nThe light returns and the plants fall asleep.","Return",()=>StartCoroutine(Recover()));}
        public void AskRestart() {Ask("Restart this level?","This level's seeds will be cleared.\nYou will return to the chapter entrance.","Restart",Restart);}
        public void AskMenu() {Ask("Return to the main menu?","Your seeds and last checkpoint will be saved.","Main Menu",ReturnToMenu);}
        void Ask(string title,string body,string action,Action callback)
        {
            confirmOrigin=Current;confirmAction=callback;ui.confirmTitle.text=title;ui.confirmBody.text=body;
            PassingLightUI.SetButtonLabel(ui.acceptButton,action);SetView(View.Confirm);
        }
        public void Cancel() {if(Current==View.Confirm){confirmAction=null;SetView(confirmOrigin);}}
        public void Accept() {if(Current!=View.Confirm)return;var a=confirmAction;confirmAction=null;a?.Invoke();}
        void Restart()
        {
            if(!previewInPlace) ClearTrail();
            if(!previewInPlace) completedMask &= ~(1 << (chapter-1));
            Time.timeScale=1;
            if(chapter>1 && !previewInPlace)
            {
                // Also reset moving hazards and the clam's closing animation.
                StartCoroutine(Load(gameObject.scene.name));
                return;
            }
            StartCoroutine(ResetInPlace());
        }
        IEnumerator ResetInPlace()
        {
            Current=View.Loading;
            var curtain=LanternCurtain.Create();
            yield return curtain.Close();
            Session?.RestartLevel();
            ShowTitle();
            curtain.Reveal();
        }
        void Quit()
        {
            Time.timeScale=1;
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }
        void OnSnapshot(LevelSnapshot s) {ui.Apply(s);if(Current!=View.Playing)ui.context.SetActive(false);}
        public void Notify(string value) {Notify(value,2.8f);}
        public void Notify(string value,float seconds)
        {
            if(Current!=View.Playing)return;
            if(noticeTimer!=null)StopCoroutine(noticeTimer);
            ui.toastText.text=value;
            ui.ToastShow();
            noticeTimer=StartCoroutine(ClearNotice(seconds));
        }
        IEnumerator ClearNotice(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            ui.ToastHide();
        }
        void OnFall() {if(Current==View.Playing)StartCoroutine(Recover(false));}
        IEnumerator Recover(bool manual=true)
        {
            SetView(View.Restoring);Time.timeScale=1;ui.fade.blocksRaycasts=true;
            for(float t=0;t<.24f;t+=Time.unscaledDeltaTime){ui.fade.alpha=t/.24f;yield return null;}
            ui.fade.alpha=1;if(manual)Session?.RestoreCheckpoint();yield return new WaitForSecondsRealtime(.14f);
            for(float t=0;t<.28f;t+=Time.unscaledDeltaTime){ui.fade.alpha=1-t/.28f;yield return null;}
            ui.fade.alpha=0;ui.fade.blocksRaycasts=false;SetView(View.Playing);
            Notify(firstRecovery?"You wake at your checkpoint. Your seeds stay with you.":"Your seeds are safe. Try again.");
            firstRecovery=false;
        }
        void OnExit()
        {
            if(Current!=View.Playing || Session==null || !Session.Snapshot.canExit) return;
            if(!previewInPlace) completedMask |= 1 << (chapter-1);
            FinishChapter();
            if(chapter==3)
            {
                ui.ShowJourneyResult(JourneySeeds);
                SetView(View.ChapterEnd);
                return;
            }
            SetView(View.Complete);
        }
        void ReplayJourney()
        {
            if(chapter==3 && !previewInPlace) StartCoroutine(Load("Level01"));
            else Restart();
        }
        void ReturnToMenu()
        {
            SaveTrail();
            if(previewInPlace){Session?.RestartLevel();SetView(View.Menu);return;}
            StartCoroutine(Load("MainMenu"));
        }
        void ContinueJourney()
        {
            if(previewInPlace||string.IsNullOrWhiteSpace(nextScene)){SetView(View.ChapterEnd);return;}
            StartCoroutine(Load(nextScene));
        }
    }
}
