using UnityEngine;

namespace PassingLight
{
    public sealed class JourneySound : MonoBehaviour
    {
        AudioSource score, fx, movement;
        PlayerController player;
        AudioClip jump, grassA, grassB;
        float stride, quietUntil;
        bool alternate;
        float fade;
        bool ending;
        string nextTrack;
        public string CurrentTrack => score && score.clip ? score.clip.name : "";
        public bool AudibleSource => score && score.isPlaying;
        PassingLightGame flow;
        PassingLightGame.View old;

        AudioSource Voice(){
            var voice=gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;
            voice.spatialBlend=0;
            return voice;
        }
        void Awake(){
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
            if(flow.isMenu) return;
            player=FindObjectOfType<PlayerController>();
            if(!player) return;
            movement=Voice();
            jump=Resources.Load<AudioClip>("Foley/Grass8");
            grassA=Resources.Load<AudioClip>("Foley/Grass2");
            grassB=Resources.Load<AudioClip>("Foley/Grass6");
            player.Jumped+=Lift;
        }
        void OnDestroy(){
            if(player) player.Jumped-=Lift;
        }
        void Lift(){
            if(!isActiveAndEnabled || flow.Current!=PassingLightGame.View.Playing || Time.timeScale==0) return;
            stride=0;
            if(Time.time<quietUntil) return;
            quietUntil=Time.time+.24f;
            if(!fx.isPlaying && jump) movement.PlayOneShot(jump,player.InWater?.54f:.92f);
        }
        void LateUpdate(){
            if(!player || !movement) return;
            if(flow.Current!=PassingLightGame.View.Playing || !player.isActiveAndEnabled || !player.Walking ||
               Time.timeScale==0 || Time.time<quietUntil){
                stride=0;
                return;
            }
            stride+=Time.deltaTime;
            if(stride<.19f) return;
            stride-=.37f;
            if(movement.isPlaying || fx.isPlaying) return;
            alternate=!alternate;
            var clip=alternate?grassA:grassB;
            if(clip) movement.PlayOneShot(clip,.23f);
        }
        // Landing, collisions and repeated UI navigation stay silent.
        // Keep the score on a separate source so cues never change its gain.
        void OnEnable() => CheckpointNotifier.Activated+=Stamp;
        void OnDisable() => CheckpointNotifier.Activated-=Stamp;
        void Stamp(CheckpointNotifier flag){
            if(flow.Current==PassingLightGame.View.Playing) Cue("Stamp",.034f);
        }
        void Cue(string key,float gain){
            if(fx.isPlaying)return;
            var clip=Resources.Load<AudioClip>("Sound/"+key);
            if(clip)fx.PlayOneShot(clip,gain);
        }
        void Update(){
            var now=flow.Current;
            if(old!=now){
                if(now==PassingLightGame.View.Complete && old==PassingLightGame.View.Playing)Cue("Win",.058f);
                if(now==PassingLightGame.View.ChapterEnd && !ending){ending=true;nextTrack="End";}
                old=now;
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
    }
}
