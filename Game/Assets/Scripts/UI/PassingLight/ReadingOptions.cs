using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PassingLight
{
    public sealed partial class PassingLightUI
    {
        const string VolumeKey="PassingLight.Master";
        const string StoryKey="PassingLight.AutoStory";
        const string MeterKey="PassingLight.Meter";
        public GameObject options {get; private set;}
        public Button menuOptions, pauseOptions, backOptions;
        public Slider volume;
        Button storyMode, meterMode;
        Text levelText, meterText;
        GameObject meterRoot;
        int frames;
        float sampleTime;
        public bool AutoPages {get; private set;}

        void ReadingOptions(bool inMenu)
        {
            options=Root("Settings");
            options.SetActive(false);
            if(inMenu)Painting(options,"Cover");
            Dim(options,.91f);
            var f=Frame(options);
            Type(f,"Settings",640,131,850,95,63,Ivory);
            Filigree(f,640,202,170);
            Type(f,"Master volume",490,275,370,52,25,Ivory);
            levelText=Type(f,"",868,275,194,52,25,Honey);
            var track=Rect(f,"Volume",404,298,472,46);
            var touch=track.gameObject.AddComponent<Image>();
            touch.color=Color.clear;
            var rail=Rect(track,"Rail",0,21,472,4);
            rail.gameObject.AddComponent<Image>().color=new Color(1,.92f,.78f,.28f);
            var fill=Img(rail,"Amount",Vector2.zero,Vector2.one,Honey);
            Stretch(fill.rectTransform);
            var knob=Img(track,"Handle",Vector2.zero,Vector2.one,Ivory,Art("seed"));
            knob.rectTransform.pivot=new Vector2(.5f,.5f);
            knob.rectTransform.sizeDelta=new Vector2(23, -16);
            knob.rectTransform.anchoredPosition=Vector2.zero;
            knob.raycastTarget=true;
            volume=track.gameObject.AddComponent<Slider>();
            volume.targetGraphic=knob;
            volume.handleRect=knob.rectTransform;
            volume.fillRect=fill.rectTransform;
            volume.maxValue=20;
            volume.wholeNumbers=true;
            volume.SetValueWithoutNotify(PlayerPrefs.GetInt(VolumeKey,20));
            SetVolume(volume.value,false);
            volume.onValueChanged.AddListener(value=>SetVolume(value,true));
            storyMode=Choice(f,"Story",640,403,25,504);
            meterMode=Choice(f,"FPS",640,471,25,504);
            backOptions=Choice(f,"Back",640,582,28,236);
            AutoPages=PlayerPrefs.GetInt(StoryKey,1)!=0;
            storyMode.onClick.AddListener(()=>{
                AutoPages=!AutoPages;
                PlayerPrefs.SetInt(StoryKey,AutoPages?1:0);
                Labels();
            });
            meterRoot=Rect(canvas.transform,"Frame rate",0,0,182,50).gameObject;
            var r=(RectTransform)meterRoot.transform;
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(1,0);
            r.anchoredPosition=Vector2.zero;
            InkWash(r,-16,-15,230,100);
            meterText=Type(r,"FPS",98,20,142,40,18,Ivory);
            meterRoot.SetActive(PlayerPrefs.GetInt(MeterKey,0)!=0);
            meterMode.onClick.AddListener(()=>{
                meterRoot.SetActive(!meterRoot.activeSelf);
                PlayerPrefs.SetInt(MeterKey,meterRoot.activeSelf?1:0);
                Labels();
            });
            Labels();
            // Up/down switches rows. Left/right stays on the slider.
            var nav=volume.navigation;
            nav.mode=Navigation.Mode.Vertical;
            volume.navigation=nav;
        }

        void SetVolume(float value,bool store)
        {
            AudioListener.volume=value/20f;
            levelText.text=(int)(value*5)+"%";
            if(store)PlayerPrefs.SetInt(VolumeKey,(int)value);
        }

        void Labels()
        {
            SetButtonLabel(storyMode,"Auto-advance story     "+(AutoPages?"On":"Off"));
            SetButtonLabel(meterMode,"Show frame rate     "+(meterRoot.activeSelf?"On":"Off"));
        }

        public void SelectVolume()
        {
            if(EventSystem.current)EventSystem.current.SetSelectedGameObject(volume.gameObject);
        }

        void MeterUpdate()
        {
            if(options && options.activeSelf)
                levelText.color=EventSystem.current && EventSystem.current.currentSelectedGameObject==volume.gameObject?Honey:Ivory;
            if(!meterRoot || !meterRoot.activeSelf)return;
            frames++;
            sampleTime+=Time.unscaledDeltaTime;
            if(sampleTime<.5f)return;
            meterText.text=Mathf.RoundToInt(frames/sampleTime)+" FPS";
            sampleTime=0;
            frames=0;
        }
    }
}
