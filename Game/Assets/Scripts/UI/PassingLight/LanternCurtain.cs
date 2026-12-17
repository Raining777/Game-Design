using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace PassingLight
{
    // Lives through scene activation. Timing stays independent of the pause menu.
    public sealed class LanternCurtain : MonoBehaviour
    {
        CanvasGroup veil;
        RectTransform seed;
        readonly Image[] pollen=new Image[12];

        public static LanternCurtain Create()
        {
            var root=new GameObject("Lantern curtain",typeof(RectTransform),typeof(Canvas),typeof(CanvasGroup),typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas=root.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=1000;
            var scaler=root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var curtain=root.AddComponent<LanternCurtain>();
            curtain.veil=root.GetComponent<CanvasGroup>();
            curtain.veil.alpha=0;

            var raw=new GameObject("Moonlit crossing",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            raw.transform.SetParent(root.transform,false);
            raw.texture=Resources.Load<Texture2D>("Lantern/Crossing");
            raw.raycastTarget=false;
            var painting=raw.gameObject.AddComponent<AspectRatioFitter>();
            painting.aspectRatio=(float)raw.texture.width/raw.texture.height;
            painting.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
            var sky=curtain.Draw("Midnight",0,0);
            sky.color=new Color32(4,25,33,202);
            sky.rectTransform.anchorMin=Vector2.zero;
            sky.rectTransform.anchorMax=Vector2.one;
            var icon=curtain.Draw("Seed",37,51);
            icon.sprite=Resources.Load<Sprite>("PassingLight/seed");
            curtain.seed=icon.rectTransform;
            for(int i=0;i<curtain.pollen.Length;i++)curtain.pollen[i]=curtain.Draw("Pollen",6,6);
            return curtain;
        }

        Image Draw(string label,int w,int h)
        {
            var im=new GameObject(label,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            im.transform.SetParent(transform,false);
            im.rectTransform.sizeDelta=new Vector2(w,h);
            im.color=new Color32(255,216,139,255);
            return im;
        }

        void Update()
        {
            float t=Time.unscaledTime;
            seed.localScale=Vector3.one*(1+.09f*Mathf.Sin(4*t));
            for(int i=0;i<pollen.Length;i++){
                float angle=i*Mathf.PI/6+t*.62f;
                float pulse=.5f+.5f*Mathf.Cos(angle-4*t);
                var r=pollen[i].rectTransform;
                r.anchoredPosition=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(56+7*pulse);
                r.localRotation=Quaternion.Euler(0,0,45);
                r.localScale=Vector3.one*(.4f+pulse);
                pollen[i].color=new Color(1,.83f,.52f,.25f+.75f*pulse);
            }
        }

        public IEnumerator Close()
        {
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.34f){
                veil.alpha=Mathf.SmoothStep(0,1,t);
                yield return null;
            }
            veil.alpha=1;
            yield return null;
        }

        public void Reveal(AsyncOperation operation=null) { StartCoroutine(Open(operation)); }
        IEnumerator Open(AsyncOperation operation)
        {
            if(operation!=null)yield return operation;
            yield return null;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.45f){
                veil.alpha=Mathf.SmoothStep(1,0,t);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
