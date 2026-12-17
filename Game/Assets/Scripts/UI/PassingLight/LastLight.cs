using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PassingLight
{
    public sealed partial class PassingLightUI
    {
        Button skipEnding;
        CanvasGroup endCopy;
        RectTransform stage;
        Text tally,caption;
        Image[] stars,orbit,harvest;
        RawImage night,dawn,reef,bud;
        RawImage gleam;
        Image shadow;
        Texture2D halo;
        void TreeLight()
        {
            // A transparent perimeter is essential when this light fills the screen.
            halo=new Texture2D(128,128,TextureFormat.RGBA32,false);
            halo.wrapMode=TextureWrapMode.Clamp;
            var pixels=new Color32[128*128];
            for(int y=0;y<128;y++)
            for(int x=0;x<128;x++) {
                float dx=(x-63.5f)/62,dy=(y-63.5f)/62;
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                float a=Mathf.Clamp01(1-r);
                pixels[y*128+x]=new Color(1,.61f+.39f*Mathf.Exp(-9*r),.17f+.78f*Mathf.Exp(-13*r),a*a*a);
            }
            halo.SetPixels32(pixels);
            halo.Apply(false,true);
            gleam=Middle(stage,"Tree heart",0,0,380,380).gameObject.AddComponent<RawImage>();
            gleam.texture=halo;
            gleam.raycastTarget=false;
        }
        Coroutine performance;
        public bool EndingPlaying { get; private set; }
        public Button EndFocus => EndingPlaying ? skipEnding : demoReplay;

        static float Ramp(float t,float start,float length)
        {
            return Mathf.SmoothStep(0,1,Mathf.Clamp01((t-start)/length));
        }

        static void Opacity(Graphic g,float a)
        {
            Color c=g.color;
            if(Mathf.Abs(c.a-a)>.0001f){ c.a=a;g.color=c; }
        }

        Image Token(Transform p,string sprite,float w,float h)
        {
            var img=Img(p,sprite,Vector2.zero,Vector2.one,Honey,Art(sprite));
            Center(img.rectTransform,Vector2.zero,new Vector2(w,h));
            return img;
        }

        void Epilogue()
        {
            ClearPanel(demoEnd);
            // Painting inserts behind existing layers. The final plate is on top.
            bud=Painting(demoEnd,"Bud");
            dawn=Painting(demoEnd,"dawn");
            reef=Painting(demoEnd,"Coast");
            night=Painting(demoEnd,"Redwood");
            shadow=Img(demoEnd.transform,"Nightfall",Vector2.zero,Vector2.one,new Color(.01f,.07f,.09f,.4f));
            Stretch(shadow.rectTransform);
            stage=Frame(demoEnd);
            TreeLight();
            stars=new Image[44];
            for(int i=0;i<stars.Length;i++) {
                float size=5+i%7*2;
                stars[i]=Token(stage,"orb",size,size);
            }
            orbit=new Image[9];
            for(int i=0;i<9;i++)orbit[i]=Token(stage,"seed",25,34);
            var subtitle=Rect(stage,"Last words",0,0,1280,720);
            ReadingShade.Add(subtitle.gameObject,ReadingShade.Layout.Foot,.98f);
            caption=Type(subtitle,"",640,608,1190,90,32,Ivory);
            skipEnding=Choice(subtitle,"Skip",1165,663,20,154);
            skipEnding.onClick.AddListener(FinishEnding);
            var f=Frame(demoEnd);
            ReadingShade.Add(f.gameObject,ReadingShade.Layout.Left,.98f);
            endCopy=f.gameObject.AddComponent<CanvasGroup>();
            Type(f,"JOURNEY COMPLETE",335,132,580,44,20,Honey);
            Type(f,"The light\nlives on",335,256,610,205,77,Ivory);
            Filigree(f,335,383,154);
            harvest=new Image[9];
            for(int i=0;i<9;i++){
                var seed=Token(f,"seed",19,26);
                seed.rectTransform.anchoredPosition=new Vector2(-305+(i-4)*37, -88+6*Mathf.Cos((i-4)*.7f));
                seed.rectTransform.localRotation=Quaternion.Euler(0,0,(4-i)*8);
                harvest[i]=seed;
            }
            tally=Type(f,"",335,492,570,45,21,Honey);
            demoReplay=Choice(f,"Begin Again",335,565,29,294);
            demoMenu=Choice(f,"Main Menu",335,625,25,294);
            endCopy.gameObject.SetActive(false);
        }

        public void ShowJourneyResult(int count)
        {
            if(!stage)return;
            tally.text=count+" / 9 seeds returned";
            for(int i=0;i<9;i++)Opacity(harvest[i],i<count?1f:.22f);
            EndingPlaying=true;
            endCopy.gameObject.SetActive(false);
            caption.transform.parent.gameObject.SetActive(true);
            performance=StartCoroutine(LastLight(count));
        }

        IEnumerator LastLight(int count)
        {
            for(float time=0;time<20;time+=Time.unscaledDeltaTime) {
                // Unscaled clock because the world is frozen while the chapter ends.
                float join=Ramp(time,3.2f,1.25f);
                float sea=Ramp(time,4.45f,1.3f);
                float morning=Ramp(time,7.7f,1.4f);
                float bloom=Ramp(time,11.4f,1.6f);
                float deep=Ramp(time,15.1f,1.45f);
                Opacity(reef,sea);
                Opacity(dawn,morning*(1-deep));
                Opacity(bud,bloom*(1-deep));
                Opacity(shadow,.37f*(1-sea)+.87f*deep);
                gleam.rectTransform.anchoredPosition=Vector2.Lerp(new Vector2(-10,-24),new Vector2(382,-56),bloom);
                gleam.rectTransform.localScale=Vector3.one*(.5f+join*2.1f-2.05f*sea+.08f*Mathf.Sin(time*4));
                Opacity(gleam,(1-sea)*Ramp(time,0,3)*.92f+bloom*(1-deep)*.53f);
                for(int i=0;i<orbit.Length;i++){
                    float rise=Ramp(time,.12f+i*.25f,.88f);
                    float angle=2*Mathf.PI*i/9+time*.25f;
                    var v=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
                    var seed=orbit[i];
                    seed.rectTransform.anchoredPosition=new Vector2(-10,-24)+v*((1-join)*(130+160*(1-rise)));
                    seed.rectTransform.localRotation=Quaternion.Euler(0,0,-angle*Mathf.Rad2Deg);
                    Opacity(seed,i<count?rise*(1-join):0);
                }
                EmberField(time,join,deep);
                float start=time<4.7f?0:time<8?4.7f:time<11.7f?8:time<15.3f?11.7f:15.3f;
                float end=time<4.7f?4.7f:time<8?8:time<11.7f?11.7f:time<15.3f?15.3f:20;
                caption.text=time<4.7f?"One last time, she gave the tree her light."
                    :time<8?"Through the roots, it reached the sleeping sea."
                    :time<11.7f?"By morning, the whole valley was in bloom."
                    :time<15.3f?"Her light lived on in a single bud."
                    :"Far below, one place still waited for the light.";
                Opacity(caption,Ramp(time,start,.55f)*(1-Ramp(time,end-.5f,.5f)));
                yield return null;
            }
            performance=null;
            FinishEnding();
        }

        void EmberField(float time,float spread,float dim)
        {
            for(int i=0;i<stars.Length;i++) {
                float phase=i*2.4f;
                float distance=(.28f+.72f*((i*31)%43)/43f)*(170+590*spread);
                var ray=new Vector2(Mathf.Cos(phase),Mathf.Sin(phase)*.58f);
                stars[i].rectTransform.anchoredPosition=ray*distance+new Vector2(0,22*Mathf.Sin(time+phase));
                Opacity(stars[i],(.45f+.35f*Mathf.Sin(phase+time*1.72f))*(1-dim));
            }
        }

        public void FinishEnding()
        {
            if(!EndingPlaying)return;
            EndingPlaying=false;
            if(performance!=null)StopCoroutine(performance);
            performance=null;
            caption.transform.parent.gameObject.SetActive(false);
            foreach(var seed in orbit)seed.enabled=false;
            foreach(var star in stars)star.enabled=false;
            gleam.enabled=false;
            Opacity(shadow,0);
            endCopy.gameObject.SetActive(true);
            endCopy.alpha=0;
            Focus(demoReplay);
            float from=bud.color.a;
            StartCoroutine(Tween.Drive(.75f,t=>Opacity(bud,Mathf.SmoothStep(from,1,t))));
            StartCoroutine(Tween.Fade(endCopy,1,.58f,.15f));
            for(int i=0;i<9;i++)StartCoroutine(Tween.Scale(harvest[i].rectTransform,1,.32f,.18f+i*.065f,0));
        }
    }
}
