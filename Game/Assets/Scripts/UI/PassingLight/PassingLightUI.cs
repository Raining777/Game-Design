using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PassingLight
{
    public sealed class PassingLightUI : MonoBehaviour
    {
        public Canvas canvas;
        public CanvasGroup fade;
        public Text seedText, lightText, contextText, toastText, storyText, storyNumber, confirmTitle, confirmBody;
        public Image[] seedMarks;
        public GameObject menu, controls, prologue, title, hud, pause, confirm, complete, demoEnd, loading;
        public GameObject context, toast;
        public Button startButton, howButton, quitButton, controlsBack, storyNext, storySkip, titleEnter, pauseOpen;
        public Button resumeButton, checkpointButton, restartButton, menuButton, cancelButton, acceptButton;
        public Button completeNext, completeReplay, completeMenu, demoReplay, demoMenu;
        public Text loadingText;
        Font font;
        static readonly Color Ink = new Color32(32,59,55,255);
        static readonly Color Paper = new Color32(247,244,232,255);
        static readonly Color Gold = new Color32(240,203,114,255);

        static Sprite Art(string n) { return Resources.Load<Sprite>("PassingLight/" + n); }

        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var c = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            c.transform.SetParent(transform, false);
            canvas = c.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = c.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720); scaler.matchWidthOrHeight = .5f;

            menu = Root("Main Menu");
            var backdrop = Img(menu.transform,"Menu illustration",Vector2.zero,Vector2.one,Color.white,Art("dawn")); Stretch(backdrop.rectTransform);
            var shade = Img(menu.transform,"Paper fade",new Vector2(0,0),new Vector2(730,720),Color.white,Art("menu_fade"));
            shade.type = Image.Type.Simple;
            Label(menu.transform,"Genre","A NATURE PUZZLE PLATFORMER",90,104,480,30,17,Ink);
            Label(menu.transform,"Game title","PASSING\nLIGHT",85,149,530,190,76,Ink,TextAnchor.UpperLeft);
            Label(menu.transform,"Tagline","Carry the last light.\nWake the way to the ancient tree.",90,348,520,76,25,Ink);
            startButton = Btn(menu.transform,"Begin Journey",90,445,300,58,true);
            howButton = Btn(menu.transform,"How to Play",90,517,300,58,false);
            quitButton = Btn(menu.transform,"Quit",90,589,300,58,false);

            controls = Root("How to Play"); Dim(controls);
            var cp = Card(controls,"Instructions card",650,586);
            Label(cp,"Heading","HOW TO PLAY",36,34,578,58,34,Ink,TextAnchor.MiddleCenter);
            string[] keys={"A / D  or  Arrow keys","SPACE","E","R","ESC"};
            string[] acts={"Move left and right","Jump","Give or take back the light","Return to your checkpoint","Pause or resume"};
            for(int i=0;i<5;i++) { Label(cp,"Key "+i,keys[i],44,123+i*55,245,40,21,Ink); Label(cp,"Action "+i,acts[i],300,123+i*55,310,40,21,Ink); }
            Label(cp,"Goal","One light wakes one plant at a time.\nFind three seeds to open the flower gate.",40,422,570,68,21,Ink,TextAnchor.MiddleCenter);
            controlsBack = Btn(cp,"Back",175,509,300,55,true);

            prologue = Root("Prologue"); Dim(prologue,.48f);
            var storyCard = Middle(prologue.transform,"Story caption",0,86,1040,124);
            PaperPanel(storyCard,Ink);
            storyText = Label(storyCard,"Caption","",38,18,964,92,30,Paper,TextAnchor.MiddleCenter);
            storyNumber = Label(prologue.transform,"Page number","1 / 4",48,648,120,34,20,Paper);
            storySkip=Btn(prologue.transform,"Skip Story",485,632,300,56,false);
            storyNext=Btn(prologue.transform,"Next",930,632,300,56,true);

            title = Root("Level Title");
            var wash=Img(title.transform,"Dawn veil",Vector2.zero,new Vector2(1280,720),new Color(Paper.r,Paper.g,Paper.b,.88f)); Stretch(wash.rectTransform);
            var tp=Middle(title.transform,"Title layout",0,0,1040,350);
            Label(tp,"Chapter","CHAPTER ONE",0,5,1040,44,20,Ink,TextAnchor.MiddleCenter);
            Label(tp,"Level name","Vinebridge Valley",0,66,1040,90,60,Ink,TextAnchor.MiddleCenter);
            Label(tp,"Subtitle","Light can wake sleeping things.",0,178,1040,54,27,Ink,TextAnchor.MiddleCenter);
            titleEnter=Btn(tp,"Enter the Valley",370,271,300,58,true);

            hud = Root("In-game HUD");
            var seeds=Rect(hud.transform,"Seeds",48,40,300,58); PaperPanel(seeds,Ink);
            Img(seeds,"Seed icon",new Vector2(18,10),new Vector2(29,37),Color.white,Art("seed"));
            seedText=Label(seeds,"Seed count","Seeds 0/3",62,8,160,42,25,Paper);
            seedMarks=new Image[3];for(int i=0;i<3;i++)seedMarks[i]=Img(seeds,"Seed mark "+i,new Vector2(222+i*23,18),new Vector2(15,20),Gold,Art("seed"));
            var light=Rect(hud.transform,"Light status",48,110,345,44);PaperPanel(light,Paper);
            Img(light,"Light icon",new Vector2(12,9),new Vector2(25,25),Color.white,Art("orb"));
            lightText=Label(light,"Light location","Light: with you",49,4,283,36,21,Ink);
            pauseOpen=Btn(hud.transform,"ESC  Pause",0,0,180,56,true);
            var pr=pauseOpen.GetComponent<RectTransform>();pr.anchorMin=pr.anchorMax=new Vector2(1,1);pr.pivot=new Vector2(1,1);pr.anchoredPosition=new Vector2(-48,-40);
            context = new GameObject("Context prompt",typeof(RectTransform));context.transform.SetParent(hud.transform,false);
            var cr=(RectTransform)context.transform;cr.anchorMin=cr.anchorMax=new Vector2(.5f,0);cr.pivot=new Vector2(.5f,0);cr.anchoredPosition=new Vector2(0,40);cr.sizeDelta=new Vector2(670,52);PaperPanel(cr,Ink);
            contextText=Label(cr,"Prompt","",18,5,634,42,23,Paper,TextAnchor.MiddleCenter);

            pause = Root("Pause");Dim(pause);
            var pp=Card(pause,"Pause card",520,580);
            Label(pp,"Pause title","Take a breath",20,30,480,65,39,Ink,TextAnchor.MiddleCenter);
            Label(pp,"Pause line","The valley will wait for you.",20,100,480,44,22,Ink,TextAnchor.MiddleCenter);
            resumeButton=Btn(pp,"Continue Journey",110,182,300,58,true);
            checkpointButton=Btn(pp,"Return to Checkpoint",110,254,300,58,false);
            restartButton=Btn(pp,"Restart This Level",110,326,300,58,false);
            menuButton=Btn(pp,"Main Menu",110,398,300,58,false);
            Label(pp,"Pause footer","ESC to continue",20,498,480,32,18,Ink,TextAnchor.MiddleCenter);

            confirm = Root("Confirm");Dim(confirm);
            var fp=Card(confirm,"Confirmation card",600,430);
            confirmTitle=Label(fp,"Confirm title","",25,31,550,70,33,Ink,TextAnchor.MiddleCenter);
            confirmBody=Label(fp,"Confirm body","",45,111,510,115,23,Ink,TextAnchor.MiddleCenter);
            cancelButton=Btn(fp,"Cancel",150,257,300,57,true);acceptButton=Btn(fp,"Confirm",150,330,300,57,false);

            complete=Root("Level Complete");Dim(complete,.5f);
            var ep=Card(complete,"Complete card",620,540);
            for(int i=0;i<3;i++)Img(ep,"Collected seed "+i,new Vector2(236+i*58,38),new Vector2(31,40),Color.white,Art("seed"));
            Label(ep,"Complete title","The valley is awake",20,100,580,65,40,Ink,TextAnchor.MiddleCenter);
            Label(ep,"Complete line","Across the sea, the ancient tree is waiting.",34,178,552,64,23,Ink,TextAnchor.MiddleCenter);
            completeNext=Btn(ep,"Toward the Sea",160,277,300,58,true);
            completeReplay=Btn(ep,"Replay the Valley",160,349,300,58,false);
            completeMenu=Btn(ep,"Main Menu",160,421,300,58,false);

            demoEnd=Root("Chapter End");Dim(demoEnd,.5f);
            var dp=Card(demoEnd,"Chapter end card",650,470);
            Label(dp,"Heading","The first journey is complete",28,46,594,90,37,Ink,TextAnchor.MiddleCenter);
            Label(dp,"Description","You found all three valley seeds.\nNext chapter: The Sleeping Sea.",35,161,580,78,25,Ink,TextAnchor.MiddleCenter);
            demoReplay=Btn(dp,"Replay the Valley",175,284,300,58,true);demoMenu=Btn(dp,"Main Menu",175,356,300,58,false);

            loading=Root("Loading");var bg=Img(loading.transform,"Background",Vector2.zero,Vector2.one,Ink);Stretch(bg.rectTransform);
            loadingText=Label(loading.transform,"Loading text","Following the stream...",0,0,1000,90,30,Paper,TextAnchor.MiddleCenter);
            Center(loadingText.rectTransform,Vector2.zero,new Vector2(1000,90));

            toast=Root("Notice");var toastPanel=Middle(toast.transform,"Notice card",0,-145,880,54);PaperPanel(toastPanel,Paper);
            toastText=Label(toastPanel,"Notice text","",14,5,852,44,23,Ink,TextAnchor.MiddleCenter);
            var fgo=Root("Transition Fade");var fimg=Img(fgo.transform,"Fade",Vector2.zero,Vector2.one,Ink);Stretch(fimg.rectTransform);
            fade=fgo.AddComponent<CanvasGroup>();fade.alpha=0;fade.blocksRaycasts=false;fade.interactable=false;
            HideAll();
        }

        public void HideAll()
        {
            foreach(var g in new[]{menu,controls,prologue,title,hud,pause,confirm,complete,demoEnd,loading,toast})if(g)g.SetActive(false);
            if(context)context.SetActive(false);
        }
        public void ShowOnly(GameObject root,bool showHud=false)
        {
            HideAll();if(root)root.SetActive(true);if(showHud)hud.SetActive(true);
        }
        public void Apply(LevelSnapshot snapshot)
        {
            seedText.text="Seeds "+Mathf.Clamp(snapshot.seedCount,0,3)+"/3";
            lightText.text=snapshot.lightOwner=="Player"?"Light: with you":"Light: "+snapshot.lightOwner;
            for(int i=0;i<seedMarks.Length;i++)seedMarks[i].color=new Color(Gold.r,Gold.g,Gold.b,i<snapshot.seedCount?1f:.22f);
            contextText.text=snapshot.interaction ?? "";context.SetActive(!string.IsNullOrEmpty(snapshot.interaction));
        }
        public void Focus(Button button)
        {
            if(EventSystem.current && button && button.gameObject.activeInHierarchy)EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
        public static void SetButtonLabel(Button b,string value) { b.GetComponentInChildren<Text>().text=value; }
        GameObject Root(string name)
        {
            var g=new GameObject(name,typeof(RectTransform));g.transform.SetParent(canvas.transform,false);Stretch((RectTransform)g.transform);return g;
        }
        static RectTransform Rect(Transform p,string n,float x,float y,float w,float h)
        {
            var g=new GameObject(n,typeof(RectTransform));g.transform.SetParent(p,false);var r=(RectTransform)g.transform;
            r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
        }
        static RectTransform Middle(Transform p,string n,float x,float y,float w,float h)
        {
            var r=Rect(p,n,0,0,w,h);Center(r,new Vector2(x,-y),new Vector2(w,h));return r;
        }
        static void Center(RectTransform r,Vector2 pos,Vector2 size) { r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size; }
        static void Stretch(RectTransform r) {r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,.5f);r.offsetMin=r.offsetMax=Vector2.zero;}
        static Image Img(Transform p,string n,Vector2 pos,Vector2 size,Color color,Sprite sprite=null)
        {
            var r=Rect(p,n,pos.x,pos.y,size.x,size.y);var i=r.gameObject.AddComponent<Image>();i.color=color;i.sprite=sprite;i.raycastTarget=false;return i;
        }
        static void PaperPanel(RectTransform r,Color color) {var i=r.gameObject.AddComponent<Image>();i.sprite=Art("panel");i.type=Image.Type.Sliced;i.color=color;i.raycastTarget=true;}
        static void Dim(GameObject root,float alpha=.48f) {var i=Img(root.transform,"World dim",Vector2.zero,Vector2.one,new Color(.065f,.14f,.12f,alpha));Stretch(i.rectTransform);i.raycastTarget=true;}
        static RectTransform Card(GameObject root,string n,float w,float h) {var r=Middle(root.transform,n,0,0,w,h);PaperPanel(r,Paper);return r;}
        Text Label(Transform p,string n,string text,float x,float y,float w,float h,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft)
        {
            var r=Rect(p,n,x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=text;t.fontSize=size;t.color=color;t.alignment=align;
            t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
        }
        Button Btn(Transform p,string text,float x,float y,float w,float h,bool primary)
        {
            var r=Rect(p,text,x,y,w,h);var i=r.gameObject.AddComponent<Image>();i.sprite=Art("button");i.type=Image.Type.Sliced;i.color=primary?Ink:Paper;
            var b=r.gameObject.AddComponent<Button>();b.targetGraphic=i;
            var cs=b.colors;cs.normalColor=Color.white;cs.highlightedColor=new Color(1,.94f,.76f,1);cs.selectedColor=cs.highlightedColor;cs.pressedColor=new Color(.76f,.85f,.76f,1);cs.fadeDuration=.12f;b.colors=cs;
            var o=r.gameObject.AddComponent<Outline>();o.effectColor=new Color(.37f,.48f,.4f,.7f);o.effectDistance=new Vector2(1,-1);
            Label(r,"Label",text,12,0,w-24,h,24,primary?Paper:Ink,TextAnchor.MiddleCenter);
            return b;
        }
    }
}
