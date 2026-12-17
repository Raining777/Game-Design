using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PassingLight
{
    public sealed partial class PassingLightUI
    {
        static readonly Color Honey = new Color32(255,215,135,255);
        static readonly Color Ivory = new Color32(255,246,219,255);
        RawImage page, previous;
        Image[] marks;
        Coroutine turn;
        int bookChapter;
        Image lastEmber;
        string ChapterArt => bookChapter==1 ? "Valley" : bookChapter==2 ? "Coast" : "Redwood";

        void QuietPage(GameObject root, string asset)
        {
            Painting(root,asset);
            Dim(root,.44f);
            ReadingShade.Add(root,ReadingShade.Layout.Center,.84f);
        }

        // Existing scenes have baked UI. Keep their root references, order and HUD intact.
        void ClearPanel(GameObject target)
        {
            foreach(Transform child in target.transform) {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        RawImage Painting(GameObject root,string asset)
        {
            var r=Middle(root.transform,"Illustration",0,0,1280,720);
            var img=r.gameObject.AddComponent<RawImage>();
            img.raycastTarget=false;
            if(asset!=null) img.texture=Resources.Load<Texture2D>((asset=="dawn" ? "PassingLight/" : "Lantern/")+asset);
            var fit=r.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio=img.texture ? (float)img.texture.width/img.texture.height : 16f/9;
            fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
            r.SetAsFirstSibling();
            return img;
        }

        RectTransform Frame(GameObject root)
        {
            return Middle(root.transform,"Safe frame",0,0,1280,720);
        }

        Text Type(Transform p,string text,float x,float y,float width,float h,int size,Color color)
        {
            var label=Label(p,text,text,x-width/2,y-h/2,width,h,size,color,TextAnchor.MiddleCenter);
            label.verticalOverflow=VerticalWrapMode.Overflow;
            var shadow=label.gameObject.AddComponent<Shadow>();
            shadow.effectDistance=new Vector2(0,-2);
            shadow.effectColor=new Color(0,.032f,.046f,.82f);
            return label;
        }

        Image Spark(Transform parent,float x,float y,float size)
        {
            var gem=Img(parent,"Dew",Vector2.zero,Vector2.one,Honey);
            var rt=gem.rectTransform;
            rt.pivot=Vector2.one*.5f;
            rt.sizeDelta=new Vector2(size,size);
            rt.anchoredPosition=new Vector2(x,-y);
            rt.localRotation=Quaternion.Euler(0,0,45);
            return gem;
        }

        void Filigree(Transform p,float x,float y,float width)
        {
            Spark(p,x,y,10);
            foreach(int side in new[]{-1,1}) {
                Spark(p,x+side*19,y,4);
                Img(p,"Thread",new Vector2(x+(side<0?-width:30),y),new Vector2(width-30,1),new Color(1,.82f,.45f,.72f));
            }
        }

        Button Choice(Transform p,string value,float x,float y,int size=28,float w=300)
        {
            var r=Middle(p,value,x-640,y-360,w,54);
            var hit=r.gameObject.AddComponent<Image>();
            hit.color=Color.clear;
            var b=r.gameObject.AddComponent<Button>();
            b.transition=Selectable.Transition.None;
            var label=Type(r,value,w/2,26,w-12,54,size,Ivory);
            var highlight=Rect(r,"Focus",0,0,w,54);
            foreach(float side in new[]{-1f,1f}) {
                float dx=w/2+side*(w/2-12);
                Spark(highlight,dx,27,8);
                Spark(highlight,dx+side*12,27,3);
            }
            highlight.gameObject.SetActive(false);
            var hover=r.gameObject.AddComponent<EventTrigger>();
            var entry=new EventTrigger.Entry {eventID=EventTriggerType.PointerEnter};
            entry.callback.AddListener(_=>{if(EventSystem.current && !EventSystem.current.alreadySelecting)b.Select();});
            hover.triggers.Add(entry);
            StartCoroutine(Highlight(b,label,highlight.gameObject));
            return b;
        }

        IEnumerator Highlight(Button b,Text label,GameObject sparks)
        {
            float amount=0;
            while(b) {
                if(b.gameObject.activeInHierarchy) {
                    bool lit=EventSystem.current && EventSystem.current.currentSelectedGameObject==b.gameObject;
                    amount=Mathf.MoveTowards(amount,lit?1:0,Time.unscaledDeltaTime*8);
                    label.color=Color.Lerp(Ivory,Honey,amount);
                    label.transform.localScale=Vector3.one*(1+.055f*amount);
                    if(sparks.activeSelf!=lit)sparks.SetActive(lit);
                }
                yield return null;
            }
        }

        public void OpenBook(bool menuScene,int chapter)
        {
            bookChapter=chapter;
            font=Resources.Load<Font>("Lantern/Marcellus-Regular");
            if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            canvas.GetComponent<CanvasScaler>().screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            if(menuScene) {
                Cover();
                Prologue();
                ExitPage();
            }
            ReadingOptions(menuScene);
            Chapter(chapter);
            if(!menuScene) {
                JourneyHud();
                ExitPage();
                RestPage();
                if(chapter<3)ChapterReward(chapter);
                else Epilogue();
            }
        }

        void Cover()
        {
            ClearPanel(menu);
            Painting(menu,"Cover");
            ReadingShade.Add(menu,ReadingShade.Layout.Left,.84f);
            menuBackdrop=null;
            var f=Frame(menu);
            menuColumn=f.gameObject.AddComponent<CanvasGroup>();
            Type(f,"PASSING",308,177,510,116,90,Ivory);
            Type(f,"LIGHT",308,273,510,138,116,Honey);
            Filigree(f,308,361,143);
            startButton=Choice(f,"Begin Journey",308,420,31);
            howButton=Choice(f,"How to Play",308,481);
            menuOptions=Choice(f,"Settings",308,542);
            quitButton=Choice(f,"Quit",308,603);
            menuOrbs=new Image[10];
            for(int i=0;i<menuOrbs.Length;i++)
                menuOrbs[i]=Img(f,"Ember",Vector2.zero,Vector2.one*(10+i%4*4),Honey,Art("orb"));
            ClearPanel(controls);
            QuietPage(controls,"Valley");
            var c=Frame(controls);
            Type(c,"How to Play",640,116,640,86,56,Ivory);
            Filigree(c,640,181,202);
            string[] keys={"A / D","Space","E","R","Esc"};
            string[] actions={"Move left or right","Jump / double jump","Give or take back the light","Return to a checkpoint","Pause or resume"};
            for(int i=0;i<keys.Length;i++) {
                Type(c,keys[i],433,236+i*49,150,48,25,Honey);
                Type(c,actions[i],752,236+i*49,440,48,24,Ivory).alignment=TextAnchor.MiddleLeft;
            }
            Type(c,"Share your light with one creature at a time.\nFind three seeds in each chapter.",640,531,900,86,22,Ivory);
            controlsBack=Choice(c,"Back",640,628,26,178);
        }

        void ExitPage()
        {
            ClearPanel(confirm);
            QuietPage(confirm,page ? "Cover" : ChapterArt);
            var f=Frame(confirm);
            confirmCard=f.gameObject.AddComponent<CanvasGroup>();
            confirmTitle=Type(f,"Quit the journey?",640,233,1080,85,54,Ivory);
            Filigree(f,640,300,145);
            confirmBody=Type(f,"",640,378,980,110,26,Ivory);
            cancelButton=Choice(f,"Cancel",492,502,28,230);
            acceptButton=Choice(f,"Quit",788,502,28,230);
        }

        void Prologue()
        {
            ClearPanel(prologue);
            previous=Painting(prologue,null);
            page=Painting(prologue,null);
            previous.enabled=false;
            ReadingShade.Add(prologue,ReadingShade.Layout.Foot,.99f);
            lastEmber=Img(prologue.transform,"Last light",Vector2.zero,Vector2.one,Honey,Art("orb"));
            Center(lastEmber.rectTransform,new Vector2(70,33),new Vector2(28,28));
            lastEmber.raycastTarget=false;
            lastEmber.enabled=false;
            var f=Frame(prologue);
            storyText=Type(f,"",640,553,1200,92,33,Ivory);
            storyNumber=Type(f,"",640,666,116,32,16,Honey);
            marks=new Image[4];
            for(int i=0;i<4;i++)marks[i]=Spark(f,598+28*i,630,8);
            storySkip=Choice(f,"Skip Story",158,644,22,207);
            storyNext=Choice(f,"Next",1094,644,26,278);
        }

        public void Illustrate(int index)
        {
            if(!page)return;
            if(turn!=null)StopCoroutine(turn);
            previous.texture=page.texture;
            previous.color=page.color;
            page.color=index==3 ? new Color(.31f,.48f,.54f) : index==1 ? new Color(.59f,.74f,.82f) : Color.white;
            lastEmber.enabled=index==3;
            previous.enabled=previous.texture!=null;
            page.texture=Resources.Load<Texture2D>("Lantern/Page"+index);
            page.GetComponent<AspectRatioFitter>().aspectRatio=(float)page.texture.width/page.texture.height;
            previous.GetComponent<AspectRatioFitter>().aspectRatio=previous.texture ?
                (float)previous.texture.width/previous.texture.height : 16f/9;
            for(int i=0;i<marks.Length;i++) {
                marks[i].color=i==index?Honey:new Color(1,1,1,.4f);
                marks[i].transform.localScale=Vector3.one*(i==index?1.45f:.78f);
            }
            turn=StartCoroutine(TurnPage());
        }

        IEnumerator TurnPage()
        {
            for(float t=0;t<1;t+=Time.unscaledDeltaTime*2.2f) {
                Opacity(previous,1-Mathf.SmoothStep(0,1,t));
                if(lastEmber.enabled) Opacity(lastEmber,t);
                storyText.color=new Color(Ivory.r,Ivory.g,Ivory.b,t);
                yield return null;
            }
            previous.enabled=false;
            previous.texture=null;
            storyText.color=Ivory;
            Opacity(lastEmber,1);
        }

        void Chapter(int chapter)
        {
            string name=titleName.text,subtitle=titleSubtitle.text,heading=titleChapter.text;
            string enter=new[]{"","Enter the Valley","Enter the Sea","Climb the Tree"}[chapter];
            ClearPanel(title);
            QuietPage(title,ChapterArt);
            title.transform.Find("World dim").GetComponent<Image>().raycastTarget=false;
            var f=Frame(title);
            titleLayout=f.gameObject.AddComponent<CanvasGroup>();
            titleChapter=Type(f,heading,640,200,780,50,24,Honey);
            Filigree(f,640,253,152);
            titleDiamond=null;
            titleName=Type(f,name,640,335,1160,123,68,Ivory);
            titleSubtitle=Type(f,subtitle,640,417,1050,70,27,Ivory);
            titleEnter=Choice(f,enter,640,537,28,324);
        }

        Coroutine panelFade;
        GameObject currentPanel;
        void FadeInPanel(GameObject root)
        {
            if(panelFade!=null)StopCoroutine(panelFade);
            var before=currentPanel;
            currentPanel=root;
            if(!root)return;
            var group=root.GetComponent<CanvasGroup>();
            if(!group)group=root.AddComponent<CanvasGroup>();
            group.blocksRaycasts=group.interactable=true;
            group.alpha=0;
            if(before && before!=root && (before==menu || before==options || before==controls || before==prologue || before==confirm)
                && (root==menu || root==options || root==controls || root==prologue || root==confirm) && page)
            {
                // Fade only the upper layer. The lower painting stays opaque throughout.
                before.SetActive(true);
                var old=before.GetComponent<CanvasGroup>();
                old.blocksRaycasts=old.interactable=false;
                old.alpha=1;
                bool over=root.transform.GetSiblingIndex()>before.transform.GetSiblingIndex();
                if(!over)group.alpha=1;
                panelFade=StartCoroutine(Tween.Fade(over?group:old,over?1f:0f,.32f,0,()=>before.SetActive(false)));
            }
            else panelFade=StartCoroutine(Tween.Fade(group,1f,.28f));
        }

        public IEnumerator RevealWorld()
        {
            if(panelFade!=null)StopCoroutine(panelFade);
            yield return Tween.Fade(title.GetComponent<CanvasGroup>(),0f,.38f);
        }

        void OnDestroy() { if(feather)Destroy(feather); if(halo)Destroy(halo); }
    }
}
