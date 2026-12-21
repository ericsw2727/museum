using UnityEngine;

// A real-time comic. One world, one set of meshes. The last frame and a skip
// converge on exactly the same floor poses and the same pickup colliders.
public sealed partial class MuseumGame
{
    const float RunTime=15.5f;
    bool opening,flashed,cracked;
    float frameTime,rollStart;
    Texture2D[] faces;
    RenderTexture snapshot;
    OpeningScore music;
    Texture2D dots;
    static readonly Color InkLine=new Color32(49,31,29,255),Stock=new Color32(255,246,211,255),
        SunGold=new Color32(255,193,47,255), Coral=new Color32(255,85,45,255);

    void PrepareComic(){
        faces=new Texture2D[3];
        for(int i=0;i<3;i++)faces[i]=ComicForeman.Make(i);
        dots=new Texture2D(12,12,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Repeat};
        for(int y=0;y<12;y++)for(int x=0;x<12;x++){
            float d=(x-5.5f)*(x-5.5f)+(y-5.5f)*(y-5.5f);
            dots.SetPixel(x,y,new Color(.114f,.065f,.02f,.16f*Mathf.Clamp01(5-d)));
        }
        dots.Apply(false,true);
        snapshot=new RenderTexture(768,432,24);
        music=new OpeningScore(eyes.transform);
    }
    void BeginOpening(){
        lesson=Lesson.Quake;
        opening=true;
        controller.enabled=false;
        gloveCamera.enabled=false;
        ShowFrame(0);
        rollStart=-1;
    }
    void AdvanceOpening(){
        if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Escape)){
            EndCut();return;
        }
        if(rollStart<0){
            rollStart=Time.unscaledTime;CurrentCue.Play();
        }
        float t=Time.unscaledTime-rollStart;
        if(t>=CutLength){EndCut();return;}
        if(Accident)SpillFrame(t);else ShowFrame(t);
    }
    void SavePrint(){
        // This is an in-game photograph of this run's pristine collection.
        var old=eyes.targetTexture;
        eyes.targetTexture=snapshot;
        eyes.Render();eyes.targetTexture=old;
        flashed=true;
    }
    void ShowFrame(float t){
        frameTime=t;
        door.SetOpen(Mathf.SmoothStep(0,1,Mathf.InverseLerp(.42f,1.98f,t)));
        if(!flashed&&t>=2.87f){
            SetShot(new(0,1.79f,-8.4f),new(0,4.75f,-26f),65,0);
            SavePrint();
        }
        if(!cracked&&t>=6.48f){
            room.ShowDamage(true);crew.Surprise();cracked=true;
        }
        int active=t<7.69f?1:t<8.99f?10:t<10.65f?18:1;
        if(t>=3.6f && t<11.45f)
            foreach(var piece in room.Shards)if(!piece.Fitted)piece.Film(t);
        float tremor=Mathf.SmoothStep(0,.14f,Mathf.InverseLerp(3.62f,5.63f,t));
        if(t>5.70f)tremor=.93f*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(9.55f,10.78f,t)));
        float u;
        if(t<3.6f){
            u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.57f,2.87f,t));
            SetShot(Vector3.Lerp(new(0,1.75f,-1.86f),new(0,1.79f,-8.4f),u),
                Vector3.Lerp(new(0,2.21f,-6.46f),new(0,4.75f,-26f),u),65,0);
        }else if(t<5.7f){
            u=(t-3.60f)/2.10f;
            SetShot(new(.37f,1.78f,2.04f+u*.54f),new(.06f,1.65f,4.27f),48,tremor);
        }else if(t<7.69f){
            u=Mathf.InverseLerp(5.7f,7.69f,t);
            SetShot(new(-1.24f+u*1.32f,2.27f+.48f*u,-.55f-2.7f*u),new(0,1.51f-u*.65f,3.87f-u*1.35f),65,tremor);
        }else if(t<10.65f){
            u=active==10?Mathf.InverseLerp(7.69f,8.99f,t):Mathf.InverseLerp(8.99f,10.65f,t);
            var center=MuseumPlan.Center(active);
            var a=center+new Vector3(4.75f+u*5.6f,2.55f+u*1.15f,active==10?-.83f:1.34f);
            SetShot(a,center+new Vector3(-2.5f+u*3.1f,2.14f-1.61f*u,0),68,tremor);
        }else{
            if(t<13.1f){
                u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(10.65f,13.1f,t));
                SetShot(Vector3.Lerp(new(-.35f,2.66f,-4.65f),new(0,1.57f,-5.55f),u),
                    Vector3.Lerp(new(0,.91f,1.51f),new(0,.4f,-1.93f),u),62,tremor);
            }else{
                u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(13.1f,15.5f,t));
                SetShot(new(0,1.572f,-4.72f-3.63f*u),new(0,3.2f-7.55f*u,-29),62,0);
            }
        }
    }
    void SetShot(Vector3 from,Vector3 at,float field,float shake){
        float t=frameTime;
        float Twist(float w)=>Mathf.Sin(t*w)+.38f*Mathf.Sin(t*w*1.617f);
        var drift=new Vector3(Twist(36)*.075f,Twist(45)*.062f,Twist(22)*.027f)*shake;
        eyes.fieldOfView=field;
        eyes.transform.SetPositionAndRotation(from+drift,
            Quaternion.LookRotation(at-from)*Quaternion.Euler(Twist(24)*shake*.76f,Twist(30)*shake*.79f,Twist(21)*shake*2.75f));
    }
    void EnterMuseum(){
        if(!opening)return;
        opening=false;
        lesson=Lesson.Museum;
        tool=MuseumTool.Broom;
        door.SetOpen(1);
        room.ShowDamage(true);
        foreach(var c in room.Cases)if(!c.Complete)c.Preview(false);
        TakeControl(new(0,.012f,-8.35f),180,16);
        foreach(var p in room.Shards)if(!p.Fitted)Land(p);
        Physics.SyncTransforms();Aim();
        ClearOpening();
    }
    void ClearOpening(){
        rookie?.Dispose();rookie=null;
        mishap?.Dispose();mishap=null;
        music?.Dispose();music=null;
        if(faces!=null)foreach(var f in faces)if(f)Destroy(f);
        faces=null;
        if(dots)Destroy(dots);
        if(snapshot){snapshot.Release();Destroy(snapshot);snapshot=null;}
    }
}
