using UnityEngine;
using System.Collections.Generic;

namespace PassingLight
{
    [DefaultExecutionOrder(240)]
    public sealed class TrailEffects : MonoBehaviour
    {
        class Mote {
            public SpriteRenderer art;
            public Vector2 velocity;
            public float remaining, life, size, lift;
            public Color color;
        }
        readonly List<Mote> motes=new List<Mote>();
        readonly List<Transform> flows=new List<Transform>();
        readonly List<SpriteRenderer> fringe=new List<SpriteRenderer>();
        Sprite dot,ring,leaf;
        SpriteRenderer shadow,beacon,heartGlow;
        Camera lens;
        PlayerController player;
        Collider2D feet;
        Rigidbody2D body;
        PassingLightGame flow;
        TreeHeart heart;
        int chapter,cursor;
        float nextBubble, lowest,airTime,nextHint;
        bool supported,webHint,ventHint,currentHint,springHint,lightHint;
        readonly System.Random random=new System.Random(752);
        float R()=> (float)random.NextDouble();

        Sprite Stamp(bool hollow,bool blade=false){
            var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);
            tex.wrapMode=TextureWrapMode.Clamp;
            for(int j=0;j<64;j++)for(int i=0;i<64;i++){
                float x=(i-31.5f)/32,y=(j-31.5f)/32;
                float r=Mathf.Sqrt(x*x+y*y);
                float a=hollow?Mathf.Exp(-210*(r-.79f)*(r-.79f))*.66f:
                    blade?Mathf.SmoothStep(0,1,(1-x*x-Mathf.Abs(y+.23f*x*x)*2.3f)*5):Mathf.Pow(Mathf.Clamp01(1-r*r),3);
                if(hollow)a+=Mathf.Exp(-80*((x+.4f)*(x+.4f)+(y-.52f)*(y-.52f)));
                tex.SetPixel(i,j,new Color(1,1,1,Mathf.Clamp01(a)));
            }
            tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*.5f,64,0,SpriteMeshType.FullRect);
        }
        SpriteRenderer Make(string label,Sprite art,int order,Color tint){
            var s=new GameObject(label).AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform,false);s.sprite=art;s.sortingOrder=order;s.color=tint;
            return s;
        }
        void Start(){
            flow=PassingLightGame.Active;
            player=FindObjectOfType<PlayerController>();lens=Camera.main;
            if(!player||!lens){enabled=false;return;}
            chapter=PassingLightGame.ChapterOf(gameObject.scene.name);
            feet=player.GetComponent<Collider2D>();body=player.GetComponent<Rigidbody2D>();
            dot=Stamp(false);ring=Stamp(true);leaf=Stamp(false,true);
            shadow=Make("Contact shade",dot,3,new Color(.04f,.09f,.1f,.58f));
            shadow.transform.localScale=new Vector3(1.32f,.24f,1);
            for(int i=0;i<56;i++){
                var art=Make("Glint",dot,12,Color.clear);
                art.enabled=false;motes.Add(new Mote{art=art});
            }
            foreach(var seed in FindObjectsOfType<Seed>())seed.Collected+=s=>Scatter(s.transform.position,15,false,new Color(1,.8f,.31f));
            if(chapter==1){
                for(int i=0;i<22;i++)fringe.Add(Make("Near leaves",leaf,6,new Color(.1f,.24f,.16f,.58f)));
            }
            if(chapter==2){
                foreach(var v in FindObjectsOfType<WaterCurrent>())flows.Add(v.transform);
            }
            if(chapter==3){
                heart=FindObjectOfType<TreeHeart>();
                beacon=Make("Heart direction",dot,5,Color.clear);
                heartGlow=Make("Heart light",dot,0,new Color(1,.68f,.21f,.42f));
                foreach(var w in FindObjectsOfType<BreakableSilk>()){
                    w.Snapped+=(_,pt)=>Scatter(pt,12,false,new Color(1,.82f,.4f));
                    var dew=Make("Silk drop",dot,4,new Color(1,.85f,.46f,.88f));
                    dew.transform.position=w.transform.position;
                    dew.transform.SetParent(w.transform,true);
                    dew.transform.localScale=new Vector3(.31f/Mathf.Max(.01f,w.transform.lossyScale.x),.31f/Mathf.Max(.01f,w.transform.lossyScale.y),1);
                    if(w.IsBroken)dew.enabled=false;
                    w.Snapped+=(_,pt)=>dew.enabled=false;
                }
            }
        }
        void Scatter(Vector2 origin,int count,bool water,Color color,bool grass=false){
            for(int j=0;j<count;j++){
                var m=motes[cursor++%motes.Count];
                m.life=m.remaining=water?.75f+R()*.55f:.26f+.42f*R();
                m.art.sprite=water?ring:grass?leaf:dot;
                m.color=color;m.art.enabled=true;
                m.art.transform.position=origin+Vector2.right*(R()-.5f)*(water?.5f:.24f);
                m.velocity=new Vector2((R()-.5f)*(water?.65f:4.4f),.55f+R()*(water?1.3f:2.9f));
                m.lift=water?.28f:grass?-9f:-4f;
                m.size=(water?.085f:.12f)+.15f*R();
                m.art.transform.rotation=Quaternion.Euler(0,0,360*R());
            }
        }
        void Hint(string text){
            flow.Notify(text,4);nextHint=Time.time+5;
        }
        void LateUpdate(){
            if(!player||!lens)return;
            var p=body.position;float t=Time.time,dt=Time.deltaTime;
            bool playing=flow.Current==PassingLightGame.View.Playing;
            var floor=Physics2D.Raycast(new Vector2(p.x,feet.bounds.min.y+.09f),Vector2.down,.96f,player.groundLayer);
            shadow.enabled=floor.collider && !floor.collider.isTrigger;
            if(shadow.enabled){
                shadow.transform.position=floor.point;
                shadow.transform.rotation=Quaternion.Euler(0,0,Vector2.SignedAngle(Vector2.up,floor.normal));
                shadow.color=new Color(.03f,.075f,.07f,.58f*(1-floor.distance));
            }
            bool ground=player.HasSupport();
            if(!ground){lowest=Mathf.Min(lowest,body.velocity.y);airTime+=dt;}
            if(ground&&!supported && playing && lowest< -2 && airTime>.12f){
                JourneySound.Play("Land",.16f);
                Scatter(new Vector2(p.x,feet.bounds.min.y),6,chapter==2,chapter==1?new Color(.69f,.83f,.33f):new Color(.8f,.93f,1,.66f),chapter==1);
            }
            if(ground){lowest=airTime=0;}
            supported=ground;
            if(chapter==1){
                bool hide=RenderSettings.fog || (p.x>63&&p.y<0);
                for(int i=0;i<fringe.Count;i++){
                    var s=fringe[i];s.enabled=!hide;
                    float u=Mathf.Repeat(i*.618f-lens.transform.position.x*.014f,1);
                    float x=i%2==0?.06f*u:1-.06f*u;
                    s.transform.position=lens.ViewportToWorldPoint(new Vector3(x,.012f+.047f*Mathf.Sin(i*7+t*.49f),-lens.transform.position.z));
                    s.transform.localScale=new Vector3(1.2f+(i%3)*.38f,.87f,1);
                    s.transform.rotation=Quaternion.Euler(0,0,(i%2==0?1:-1)*(26+i%7*6+7*Mathf.Sin(t+i)));
                }
                if(playing&&!lightHint&&p.x>15&&p.x<33){lightHint=true;Hint("Press E beside a sleeping plant to lend it your light.");}
            }
            if(chapter==2&&playing){
                if(t>nextBubble && body.velocity.sqrMagnitude>1){
                    Scatter(p-Vector2.right*body.velocity.x*.075f,1,true,new Color(.72f,.98f,1,.8f));nextBubble=t+.105f;
                }
                if(!ventHint && p.x>9){ventHint=true;Hint("Land on a jellyfish to spring higher.");}
                if(!currentHint&&t>nextHint)foreach(var f in flows)if(Vector2.Distance(p,f.position)<6){
                    currentHint=true;Hint("The current pulls left. Jump against the flow.");break;
                }
            }
            if(chapter==3&&heart){
                Vector2 dest=heart.transform.position;
                heartGlow.transform.position=dest;heartGlow.transform.localScale=Vector3.one*(6+.5f*Mathf.Sin(2*t));
                float pulse=.5f+.5f*Mathf.Sin(t*2.75f);
                beacon.enabled=p.y>37 && Vector2.Distance(p,dest)>7;
                if(beacon.enabled){
                    Vector2 edge=Vector2.ClampMagnitude(dest-p,4.3f);
                    beacon.transform.position=p+edge;
                    beacon.transform.localScale=new Vector3(.57f,1.35f,1);
                    beacon.transform.up=edge.normalized;
                    beacon.color=new Color(1,.83f,.36f,.26f+pulse*.42f);
                }
                if(playing && p.y>36 && p.y<73)
                {
                    string goal="Break gold silk. White silk holds.";
                    if(flow.ui.objectiveText.text!=goal)flow.ui.objectiveText.text=goal;
                }
                else if(playing && flow.Session!=null && flow.ui.objectiveText.text=="Break gold silk. White silk holds.")
                    flow.ui.objectiveText.text=flow.Session.Snapshot.objective;
                if(playing&&p.y>35&&!webHint){webHint=true;Hint("Crash into gold silk to break it. White silk holds your weight.");}
                if(playing&&webHint&&!springHint&&p.y>45&&t>nextHint){springHint=true;Hint("The glow points toward the heart. Backtrack from dead ends.");}
            }
            foreach(var m in motes){
                if(!m.art.enabled)continue;
                m.remaining-=dt;
                if(m.remaining<=0){m.art.enabled=false;continue;}
                m.velocity.y+=m.lift*dt;
                m.art.transform.position+=(Vector3)m.velocity*dt;
                m.art.transform.Rotate(0,0,dt*97);
                float u=m.remaining/m.life;
                m.art.transform.localScale=Vector3.one*m.size*(.55f+.45f*u);
                var c=m.color;c.a*=Mathf.Min(1,2*u);m.art.color=c;
            }
        }
        void OnDestroy(){
            foreach(var sprite in new[]{dot,ring,leaf})if(sprite){Destroy(sprite.texture);Destroy(sprite);}
        }
    }
}
