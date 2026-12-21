using System.Collections.Generic;
using UnityEngine;

namespace PassingLight
{
    public sealed class JourneySound : MonoBehaviour
    {
        static JourneySound active;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,float> last=new Dictionary<string,float>();
        AudioSource score, fx;
        float fade, bubble;
        bool ending;
        string nextTrack;
        public string CurrentTrack => score && score.clip ? score.clip.name : "";
        public bool AudibleSource => score && score.isPlaying;
        PassingLightGame flow;
        PlayerController hero;
        PassingLightGame.View old;

        AudioSource Voice(){
            var voice=gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;
            voice.spatialBlend=0;
            return voice;
        }
        void Awake(){
            active=this;
            flow=GetComponent<PassingLightGame>();
            score=Voice(); fx=Voice();
            score.loop=true;
            score.volume=0;
            string track=flow.isMenu?"Cover":new[]{"","Valley","Reef","Tree"}[PassingLightGame.ChapterOf(gameObject.scene.name)];
            score.clip=Resources.Load<AudioClip>("Sound/"+track);
            if(score.clip)score.Play();
            else Debug.LogWarning("No local soundtrack for "+track);
        }
        void Start(){
            hero=FindObjectOfType<PlayerController>();
            if(!hero)return;
            hero.Jumped+=()=>Play("Jump",.21f);
            foreach(var f in FindObjectsOfType<BounceFlower>())f.Bounced+=_=>Play("Spring",.29f);
            foreach(var f in FindObjectsOfType<Seed>())f.Collected+=_=>Play("Pick",.38f);
            foreach(var w in FindObjectsOfType<BreakableSilk>())w.Snapped+=(_,pos)=>Play("Snap",.35f);
            foreach(var r in FindObjectsOfType<LightReceiver>()){
                r.Woke+=x=>{if(flow.Current==PassingLightGame.View.Playing)Play(x.UsesPlayerLight?"Give":"Bloom",.29f);};
                r.Slept+=x=>{if(x.UsesPlayerLight && flow.Current==PassingLightGame.View.Playing)Play("Return",.24f);};
            }
            HazardEvents.PlayerHit+=Hurt;
            HazardEvents.PlayerStunned+=Stun;
            CheckpointNotifier.Activated+=Stamp;
        }
        void Hurt(GameObject source)=>Play("Hurt",.32f);
        void Stun(Vector2 point,float duration,float strength)=>Play("Hurt",.3f);
        void Stamp(CheckpointNotifier flag)=>Play("Stamp",.26f);
        void OnDestroy(){
            HazardEvents.PlayerHit-=Hurt;
            HazardEvents.PlayerStunned-=Stun;
            CheckpointNotifier.Activated-=Stamp;
            if(active==this)active=null;
        }
        void Update(){
            var now=flow.Current;
            if(old!=now){
                if(now==PassingLightGame.View.Complete)Play("Win",.45f);
                if(now==PassingLightGame.View.ChapterEnd && !ending){ending=true;nextTrack="End";}
                old=now;
            }
            if(hero && hero.InWater && now==PassingLightGame.View.Playing && Time.time>bubble){
                Play("Bubble",.08f);bubble=Time.time+2.65f;
            }
            float target=now==PassingLightGame.View.Loading || nextTrack!=null ? 0f :
                (now==PassingLightGame.View.Paused || now==PassingLightGame.View.Complete) ? .16f : .48f;
            fade=Mathf.MoveTowards(fade,target,Time.unscaledDeltaTime*(target==0?.85f:.28f));
            score.volume=fade;
            if(nextTrack!=null && fade<=0){
                score.Stop();
                score.clip=Resources.Load<AudioClip>("Sound/"+nextTrack);
                nextTrack=null;
                if(score.clip)score.Play();
            }
        }
        public static void Play(string key,float gain=.28f){
            if(!active)return;
            if(active.last.TryGetValue(key,out float t) && Time.unscaledTime-t<.09f)return;
            active.last[key]=Time.unscaledTime;
            if(!active.clips.TryGetValue(key,out var clip))
                active.clips[key]=clip=Resources.Load<AudioClip>("Sound/"+key);
            if(clip)active.fx.PlayOneShot(clip,gain*.69f);
        }
    }
}
