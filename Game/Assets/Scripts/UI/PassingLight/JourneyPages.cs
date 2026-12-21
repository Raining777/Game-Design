using UnityEngine;
using UnityEngine.UI;

namespace PassingLight
{
    public sealed partial class PassingLightUI
    {
        Texture2D feather;
        GameObject promptKey;
        Image lamp;
        RectTransform noticeBar;

        // Soft edges keep bright sky readable without boxing in the player.
        RawImage InkWash(Transform parent,float x,float y,float width,float height)
        {
            if(!feather) {
                feather=new Texture2D(128,32,TextureFormat.RGBA32,false);
                feather.wrapMode=TextureWrapMode.Clamp;
                for(int row=0;row<32;row++)
                for(int col=0;col<128;col++) {
                    float edgeX=Mathf.Min(col,127-col)/27f;
                    float edgeY=Mathf.Min(row,31-row)/13f;
                    float opacity=Mathf.SmoothStep(0,1,Mathf.Min(edgeX,edgeY));
                    feather.SetPixel(col,row,new Color(.01f,.082f,.099f,opacity*.80f));
                }
                feather.Apply(false,true);
            }
            var wash=Rect(parent,"Ink wash",x,y,width,height).gameObject.AddComponent<RawImage>();
            wash.texture=feather;
            wash.raycastTarget=false;
            return wash;
        }

        void JourneyHud()
        {
            ClearPanel(hud);
            var rim=Img(hud.transform,"Soft edges",Vector2.zero,Vector2.one,new Color(1,1,1,.28f),WorldArt("Vignette"));
            Stretch(rim.rectTransform);
            var corner=Rect(hud.transform,"Trail",0,0,470,124);
            InkWash(corner,-120,-68,650,222);
            var progress=Rect(corner,"Harvest",30,22,170,34);
            seedMarks=new Image[3];
            for(int i=0;i<3;i++) {
                var icon=Img(progress,"Seed "+i,Vector2.zero,Vector2.one,Honey,Art("seed"));
                icon.rectTransform.pivot=Vector2.one*.5f;
                icon.rectTransform.anchoredPosition=new Vector2(13+i*29,-17);
                icon.rectTransform.sizeDelta=new Vector2(22,29);
                icon.rectTransform.localRotation=Quaternion.Euler(0,0,-12);
                seedMarks[i]=icon;
            }
            seedText=Type(progress,"0 / 3",122,16,72,40,23,Ivory);
            Spark(corner,202,39,5);
            lamp=Img(corner,"Light",new Vector2(214,22),new Vector2(34,34),Honey,Art("orb"));
            lightText=Type(corner,"",384,39,260,45,19,Honey);
            lightText.alignment=TextAnchor.MiddleLeft;
            objectiveText=Type(corner,"",260,81,454,44,19,Ivory);
            objectiveText.alignment=TextAnchor.MiddleLeft;
            objectiveText.resizeTextForBestFit=true;
            objectiveText.resizeTextMinSize=16;
            objectiveText.resizeTextMaxSize=19;
            var right=Rect(hud.transform,"Pause dock",0,0,1280,720);
            right.anchorMin=right.anchorMax=right.pivot=Vector2.one;
            InkWash(right,1074,-44,280,150);
            pauseOpen=Choice(right,"Esc   Pause",1191,39,18,150);
            for(int i=0;i<2;i++)
                Img(right,"Pause bar",new Vector2(1098+i*6,32),new Vector2(3,15),Honey);

            var prompt=Middle(hud.transform,"Interaction",0,0,720,82);
            prompt.anchorMin=prompt.anchorMax=new Vector2(.5f,0);
            prompt.anchoredPosition=new Vector2(0,74);
            context=prompt.gameObject;
            InkWash(prompt,-32,-29,784,144);
            var key=Rect(prompt,"Action",98,20,42,42);
            promptKey=key.gameObject;
            var diamond=Spark(key,21,21,33);
            diamond.color=Honey;
            Type(key,"E",21,21,40,40,22,Ink);
            contextVerb=Type(prompt,"",421,27,520,38,22,Ivory);
            contextObject=Type(prompt,"",421,56,520,32,18,Honey);
            contextVerb.alignment=contextObject.alignment=TextAnchor.MiddleLeft;
            context.SetActive(false);

            ClearPanel(toast);
            var notice=Middle(toast.transform,"Notice",0,0,950,66);
            notice.anchorMin=notice.anchorMax=new Vector2(.5f,0);
            noticeBar=notice;
            notice.anchoredPosition=new Vector2(0,66);
            InkWash(notice,-65,-23,1080,112);
            toastText=Type(notice,"",475,33,830,60,21,Ivory);
            toastText.resizeTextForBestFit=true;
            toastText.resizeTextMaxSize=21;
            toastText.resizeTextMinSize=16;
        }

        void PromptLayout(bool action)
        {
            if(!promptKey)return;
            promptKey.SetActive(action);
            contextVerb.alignment=action?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
            contextVerb.rectTransform.anchoredPosition=new Vector2(action?161:100,
                string.IsNullOrEmpty(contextObject.text)?-22:-8);
        }

        void RestPage()
        {
            ClearPanel(pause);
            QuietPage(pause,ChapterArt);
            var f=Frame(pause);
            pauseCard=f.gameObject.AddComponent<CanvasGroup>();
            Type(f,titleChapter.text+"    /    "+titleName.text,640,110,1020,40,21,Honey);
            Type(f,"Take a breath",640,192,900,100,66,Ivory);
            Filigree(f,640,262,168);
            resumeButton=Choice(f,"Continue Journey",640,313,31,384);
            checkpointButton=Choice(f,"Return to Checkpoint",640,379,26,384);
            restartButton=Choice(f,"Restart Chapter",640,441,26,384);
            pauseOptions=Choice(f,"Settings",640,503,26,384);
            menuButton=Choice(f,"Main Menu",640,565,26,384);
            Type(f,"Esc to resume     ·     Enter to select",640,650,820,38,18,Honey);
        }

        void ChapterReward(int chapter)
        {
            ClearPanel(complete);
            QuietPage(complete,chapter==1?"Cover":"Crossing");
            var f=Frame(complete);
            completeCard=f.gameObject.AddComponent<CanvasGroup>();
            Type(f,titleChapter.text+"    /    COMPLETE",640,103,780,48,21,Honey);
            completeSeedSlots=new Image[3];
            for(int i=0;i<3;i++) {
                var seed=Img(f,"Harvest "+i,Vector2.zero,Vector2.one,Honey,Art("seed"));
                Center(seed.rectTransform,new Vector2((i-1)*56,182-(i==1?0:9)),new Vector2(35,47));
                seed.rectTransform.localRotation=Quaternion.Euler(0,0,(1-i)*18);
                completeSeedSlots[i]=seed;
            }
            Type(f,chapter==1?"The valley is awake":"The sea stirs again",640,272,1140,98,62,Ivory);
            Type(f,chapter==1?"Across the sea, the ancient tree is waiting.":"Follow the roots up into the ancient tree.",
                640,345,1060,64,25,Ivory);
            Filigree(f,640,403,170);
            completeNext=Choice(f,chapter==1?"Toward the Sea":"Follow the Roots",640,473,31,364);
            completeReplay=Choice(f,chapter==1?"Replay the Valley":"Replay the Sea",640,541,25,364);
            completeMenu=Choice(f,"Main Menu",640,604,25,364);
        }
    }
}
