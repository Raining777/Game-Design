using UnityEngine;
using UnityEngine.UI;

namespace PassingLight
{
    // A narrow alpha ramp for the text area, independent of the painting's crop.
    public sealed class ReadingShade : MonoBehaviour
    {
        public enum Layout { Left, Center, Foot }
        Texture2D ramp;

        public static void Add(GameObject page, Layout layout, float strength)
        {
            var wash = new GameObject("Reading shade",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            var r = wash.rectTransform;
            r.SetParent(page.transform, false);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            bool vertical = layout==Layout.Foot;
            var tex = new Texture2D(vertical?1:256,vertical?256:1,TextureFormat.RGBA32,false);
            wash.gameObject.AddComponent<ReadingShade>().ramp=tex;
            tex.wrapMode=TextureWrapMode.Clamp;
            for(int i=0;i<256;i++)
            {
                float u=i/255f;
                float d=layout==Layout.Center ? Mathf.InverseLerp(.16f,.54f,Mathf.Abs(u-.5f))
                    : vertical ? Mathf.InverseLerp(.15f,.49f,u) : Mathf.InverseLerp(.31f,.7f,u);
                float a=Mathf.Lerp(strength,.025f,Mathf.SmoothStep(0,1,d));
                tex.SetPixel(vertical?0:i,vertical?i:0,new Color(.014f,.068f,.089f,a));
            }
            tex.Apply(false,true);
            wash.texture=tex;
            wash.raycastTarget=false;
        }

        void OnDestroy()
        {
            if(ramp) Destroy(ramp);
        }
    }
}
