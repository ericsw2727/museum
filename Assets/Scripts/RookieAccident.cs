using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// A second carton puppet for the cut away from the player's eyes. Every joint
// is evaluated from film time so a skipped frame cannot delay the accident.
public sealed class RookieAccident
{
    readonly Transform stage, body, brush, marks, mouth, sweat;
    readonly Transform[] brows=new Transform[2], eyes=new Transform[2], flaps=new Transform[2],
        arms=new Transform[2], feet=new Transform[2];
    readonly Vector3 contact;
    readonly Material green, mint, amber, ink;
    readonly float reach;

    public RookieAccident(Transform parent, Vector3 jarBase)
    {
        stage=Object.Instantiate(Resources.Load<GameObject>("Collection/Foreman"),parent,false).transform;
        stage.name="복원반 신입";
        stage.SetPositionAndRotation(new(jarBase.x-1.115f,0,jarBase.z-1.573f),Quaternion.identity);
        stage.GetComponent<Collider>().enabled=false;
        body=stage.Find("Parcel");
        marks=body.Find("Impact marks");
        for(int i=0;i<2;i++){
            brows[i]=body.Find("Folded brow "+i);
            eyes[i]=body.Find("Ink eye "+i);
            flaps[i]=body.Find("Hinged flap "+i);
            arms[i]=body.Find("Paper sleeve "+i);
            feet[i]=body.Find("Folded boot "+i);
        }
        brush=Object.Instantiate(Resources.Load<GameObject>("Collection/Broom"),stage,false).transform;
        // The first-person prop normally renders on the glove overlay.
        brush.gameObject.layer=0;
        var bristles=brush.GetComponent<Renderer>();
        bristles.shadowCastingMode=ShadowCastingMode.On;
        bristles.receiveShadows=true;

        // The rookie wears a jade service cap with a brass button and badge.
        Material Colour(int hex){
            var m=new Material(Resources.Load<Shader>("GallerySurface"));
            m.color=new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
            return m;
        }
        green=Colour(0x096966);mint=Colour(0x49d6b9);amber=Colour(0xffb531);ink=Colour(0x342425);
        Transform Oval(string name,Transform parentNode,Material m,Vector3 p,Vector3 size){
            var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            o.name=name;o.GetComponent<Collider>().enabled=false;
            o.GetComponent<Renderer>().sharedMaterial=m;
            o.transform.SetParent(parentNode,false);
            o.transform.localPosition=p;o.transform.localScale=size;
            return o.transform;
        }
        var cap=new GameObject("신입 모자").transform;
        cap.SetParent(body,false);cap.localPosition=new(-.026f,.38f,-.085f);
        cap.localRotation=Quaternion.Euler(-4,8,5);
        Oval("챙",cap,green,new(0,.006f,-.182f),new(.674f,.058f,.54f));
        Oval("모자",cap,mint,default,new(.686f,.411f,.598f));
        Oval("띠",cap,green,new(0,.034f,0),new(.704f,.117f,.615f));
        Oval("단추",cap,amber,new(0,.212f,0),new(.092f,.042f,.09f));
        Oval("배지",cap,amber,new(0,.114f,-.244f),new(.116f,.122f,.044f))
            .localRotation=Quaternion.Euler(32,0,0);
        mouth=Oval("아차",body,ink,new(0,-.092f,-.344f),Vector3.one);
        sweat=Oval("식은땀",body,mint,new(-.309f,.15f,-.356f),Vector3.one);
        sweat.localRotation=Quaternion.Euler(0,0,-18);
        marks.localPosition=new(.364f,.566f,-.25f);

        // Measure the handle once in its impact pose. Preserve its length
        // throughout the sweep and aim the tips precisely at the pot wall.
        contact=jarBase+new Vector3(-.276f,.45f,-.408f);
        ImpactPose();
        reach=(contact-Hand).magnitude;
        brush.localScale=Vector3.one*(reach/.79f);
        Pose(0);
    }

    Vector3 Hand=>arms[1].TransformPoint(new(.345f,.144f,0));
    void ImpactPose(){
        body.SetLocalPositionAndRotation(new(0,.796f,0),Quaternion.Euler(8,-18,4));
        arms[1].localRotation=Quaternion.Euler(0,-20,12);
    }
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    static float Arc(float a,float b,float t){
        float u=InverseLerp(a,b,t);
        return 4*u*(1-u);
    }

    public void Pose(float t)
    {
        float stroke=Sin(Min(t,1.32f)*PI/.32f);
        float wind=Ease(1.04f,1.28f,t)*(1-Ease(1.28f,1.57f,t));
        float strike=Ease(1.32f,1.8f,t), sweep=1-strike;
        float back=Ease(1.86f,2.32f,t), stare=Ease(2.93f,3.42f,t);
        float recoil=Arc(1.86f,2.32f,t), shock=Arc(2.94f,3.40f,t);
        float flinch=recoil+shock;
        float surprise=Ease(1.76f,1.87f,t);
        float quiver=Sin(t*41)*Ease(3.32f,3.64f,t)*(1-Ease(4.08f,4.94f,t));
        float look=Ease(2.32f,2.88f,t)*(1-stare);
        float hop=.16f*Ease(1.55f,1.80f,t)*(1-back)+.236f*recoil+.328f*shock;
        float x=.037f*sweep*stroke-.146f*back-.09f*stare+.008f*quiver;
        float pitch=Lerp(-8,8,strike)+11*flinch-19*look-4*stare;
        float yaw=Lerp(-9+6*stroke,-18,strike)-16*look+15*stare;
        float roll=Lerp(-4*stroke,4,strike)+8*wind+13*recoil-6*back-9*shock+quiver;
        float lift=.636f+hop+.019f*stroke*stroke*sweep+.012f*Sin(t*6)*back;
        body.SetLocalPositionAndRotation(new(x,lift,-.09f*back),Quaternion.Euler(pitch,yaw,roll));
        float follow=Ease(1.44f,1.80f,t);
        float wave=Sin(t*26)*flinch;
        arms[1].localRotation=Quaternion.Euler(0,Lerp(35-11*stroke,-20,follow)+43*back,
                                               Lerp(-17+4*stroke,12,strike)-24*back+12*flinch);
        if(t>=1.80f && t<=1.86f)ImpactPose();
        arms[0].localRotation=Quaternion.Euler(0,-13+9*wind,58+9*stroke*sweep-42*strike-48*flinch+27*back+6*wave);

        for(int i=0;i<2;i++){
            int side=2*i-1;
            float flutter=Sin(t*5+side)*4+wave*11;
            flaps[i].localRotation=Quaternion.Euler(0,0,side*(26+flutter+42*flinch+12*strike-15*stare));
            // Keep the boot soles on the ground as the cardboard body tilts.
            var foot=body.TransformPoint(new(side*.218f,-.358f,0));
            foot.y=.279f+hop+.023f*sweep*Max(0,side*stroke);
            feet[i].SetPositionAndRotation(foot,Quaternion.Euler(26*flinch,yaw-side*12,side*flinch*23));
            float blink=1-.94f*(Arc(.61f,.72f,t)+Arc(2.94f,3.05f,t)+Arc(4.5f,4.61f,t));
            eyes[i].localScale=new(1+.48f*surprise,blink*(1.33f+.52f*surprise+.31f*shock),.36f);
            eyes[i].localPosition=new(.168f*side+.02f*(1-stare),.033f-.027f*(sweep+look),-.339f);
            brows[i].localRotation=Quaternion.Euler(0,0,side*Lerp(15,-21,surprise)+6*quiver);
            brows[i].localPosition=new(.186f*side,.187f+.04f*surprise+.02f*shock,-.36f);
        }
        marks.gameObject.SetActive((t>=1.8f && t<2.44f)||(t>=2.94f && t<3.57f));
        marks.localScale=Vector3.one*(.96f+.34f*flinch);
        mouth.localScale=new(.068f+.055f*surprise,.027f+.092f*surprise+.037f*shock,.026f);
        sweat.localScale=new Vector3(.071f,.12f,.049f)*Ease(3.27f,3.61f,t);
        sweat.localPosition=new(-.304f,.142f-.236f*Ease(3.56f,5.2f,t),-.356f);
        Swing(stroke,strike,back,flinch,quiver);
    }

    void Swing(float stroke,float strike,float back,float flinch,float quiver)
    {
        // Swing around the outside of the body. The lower edge stays against
        // the floor until the exaggerated last stroke clears the display lip.
        var hand=Hand;
        var aim=(contact-hand).normalized;
        float floorAngle=Asin(Clamp((.022f-hand.y)/reach,-1,1));
        float azimuth=Lerp(PI-.74f*stroke,Atan2(aim.x,aim.z),strike);
        float elevation=Lerp(floorAngle,Asin(aim.y),strike);
        azimuth=Lerp(azimuth,2.31f,back)+flinch*.27f;
        elevation=Lerp(elevation,1.27f,back)-.20f*flinch+.036f*quiver;
        var along=new Vector3(Sin(azimuth)*Cos(elevation),Sin(elevation),Cos(azimuth)*Cos(elevation));
        var edge=Vector3.Cross(along,Vector3.up);
        brush.SetPositionAndRotation(hand,Quaternion.LookRotation(Vector3.Cross(edge,along),along));
    }

    public void Dispose(){
        if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}
        foreach(var m in new[]{green,mint,amber,ink})if(m)Object.Destroy(m);
    }
}
