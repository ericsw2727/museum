using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// A single, non-interactive set for the tenth gallery. Nothing is added
// to the puzzle layers, collision world, fragment pool or museum economy.
public sealed class OceanHabitat : MonoBehaviour
{
    const int Gold=0xffbd45, Brass=0xb76628, Ivory=0xfff5ce, Blue=0x085082,
        Ink=0x092e52, Mint=0x79edcf, Coral=0xff6953;
    static readonly Quaternion Face=Quaternion.Euler(90,0,0);
    static readonly int[] Water={0x07325b,0x06456f,0x086a94,0x0889a7,0x12a9bd,0x5ad9d9};
    static readonly int[] Shoal={Gold,0xfc7647,0xffd461,0x75e9dc,0xffe78b};
    readonly Material[] materials=new Material[3];
    readonly Mesh[] meshes=new Mesh[3];
    static readonly int Tide=Shader.PropertyToID("_Tide");
    bool restored;
    float start;

    void Awake(){
        var art=new GameObject("10  ·  살아나는 수족관").transform;
        art.SetParent(transform,false);
        art.position=MuseumPlan.Center(10);
        var shader=Resources.Load<Shader>("OceanHabitat");
        var m=new HallMesh();
        for(int n=0;n<4;n++){
            float heading=n*90;
            var edge=Quaternion.Euler(0,heading,0)*Vector3.forward*(n%2==0?8:12);
            m.Frame(edge,heading);
            for(int side=-1;side<=1;side+=2)Port(m,side*5.098f,2*n+(side+1)/2);
            if(n==3)Whale(m);
        }
        Batch(0,"산호창과 고래 문장");
        // Warm metal fish travel in a broad curl over the central aisle.
        // Their lowest point remains well above cabinets and visitor height.
        for(int i=0;i<18;i++){
            float t=(i+.5f)/18;
            float z=11.6f*t-5.8f;
            float x=.14f*z*z-.8f+(i%3)*.68f;
            float y=5.29f+.43f*Sin(z*1.1f)+.31f*((i*7)%3);
            m.Frame(new(x,y,z),-90+Atan(z*.28f)*Rad2Deg,.69f+.33f*Sin(i*1.8f));
            int col=Shoal[i%Shoal.Length];
            // Tapered body, folded tail, dorsal fin and eyes on both sides.
            m.Ball(default,new(.91f,.397f,.254f),col,default,8);
            m.Tri(new(-.35f,0,0),new(-.69f,.245f,0),new(-.638f,0,0),Gold);
            m.Tri(new(-.35f,0,0),new(-.69f,-.245f,0),new(-.638f,0,0),Brass);
            m.Tri(new(-.19f,.16f,0),new(-.24f,.29f,0),new(.09f,.165f,0),Gold);
            for(int side=-1;side<=1;side+=2){
                m.Tri(new(-.1f,0,side*.126f),new(-.24f,-.18f,side*.23f),new(.035f,-.035f,side*.126f),Ivory);
                m.Cyl(new(.217f,.046f,side*.108f),.051f,.022f,Ink,8,Face);
            }
        }
        Batch(1,"황금 물고기 떼");
        m.Quad(new(-11.65f,.003f,-7.62f),new(-11.65f,.003f,7.62f),
               new(11.65f,.003f,7.62f),new(11.65f,.003f,-7.62f),Ivory);
        // The ceiling skylight retains its original wooden ribs.
        m.Quad(new(-3.91f,7.388f,-3.91f),new(-3.91f,7.388f,3.91f),
               new(3.91f,7.388f,3.91f),new(3.91f,7.388f,-3.91f),Ivory);
        Batch(2,"물결 조명");
        enabled=false;
        void Batch(int id,string name){
            var item=new GameObject(name);
            item.transform.SetParent(art,false);
            var mesh=meshes[id]=m.FinishMesh(name);
            if(id==1){var b=mesh.bounds;b.Expand(2f);mesh.bounds=b;}
            item.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=item.AddComponent<MeshRenderer>();
            var mat=materials[id]=new Material(shader);
            mat.SetFloat("_Layer",id);
            mat.SetInt("_Depth",id==2?0:1);
            mat.renderQueue=id==2?2980:2002;
            r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            r.lightProbeUsage=LightProbeUsage.Off;
        }
    }

    // One pulse travels from the rear of the gallery to the entrance.
    public void SetRestored(bool value){
        if(value==restored)return;
        restored=value;start=Time.time;
        enabled=value;
        foreach(var mat in materials)mat.SetFloat(Tide,value?0:-1);
    }
    void Update(){
        float t=Time.time-start;
        foreach(var mat in materials)mat.SetFloat(Tide,t);
        if(t>=3f)enabled=false;
    }
    void OnDestroy(){
        foreach(var mesh in meshes)if(mesh)Destroy(mesh);
        foreach(var mat in materials)if(mat)Destroy(mat);
    }
    static void Port(HallMesh m,float x,int id){
        const float depth=-.614f;
        Vector3 P(float u,float v,float layer=0)=>new(x+u,3.41f+v,depth-layer*.01f);
        // Strips clipped to the inside of the brass bezel, bright at the sunlit surface.
        var p=P(0,-1.607f);
        for(int j=1;j<=32;j++){
            float t=j*PI/32;
            var q=P(1.607f*Sin(t),-1.607f*Cos(t));
            int col=Water[Min(5,(j-1)*6/32)];
            var a=p;var b=q;a.x=2*x-p.x;b.x=2*x-q.x;
            if(j==1)m.Tri(p,q,b,col);
            else if(j==32)m.Tri(p,q,a,col);
            else m.Quad(a,p,q,b,col);
            p=q;
        }
        m.Cyl(P(0,0,-1),1.66f,.012f,Ink,36,Face);
        // Brass fasteners on the existing museum wall rings.
        for(int i=0;i<12;i++){
            float t=(i+.5f)*PI/6;
            m.Cyl(P(Cos(t)*1.77f,Sin(t)*1.77f,-23),.058f,.054f,Gold,8,Face);
        }
        for(int i=0;i<6;i++){
            float k=(i%2==0?1:-1);
            float px=(.45f+.36f*(i/2))*k;float py=-Sqrt(2.51f-px*px);
            float h=.53f+.24f*Sin(1.4f*i+id);
            int color=i%3==0?Mint:i%3==1?Coral:0x10a694;
            // A shallow reef silhouette and branches.
            m.Tri(P(px-.14f,py+.17f,1),P(px,py-.013f,1),P(px+.19f,py+.24f,1),color);
            var o=P(px,py+.06f,4);
            m.Rod(o,o+new Vector3(.052f*k,h,0),.044f,color,5);
            for(int j=0;j<3;j++){
                float a=(j+.9f)*h*.20f;
                m.Rod(o+new Vector3(k*.022f,a,0),o+new Vector3((j%2==0?-1:1)*.147f,a+.155f,0),.034f,color,5);
            }
        }
        // Hand-cut shapes, alternating warm and light fish. The schools on
        // opposing walls face one another rather than random directions.
        for(int i=0;i<6;i++){
            float s=i==0?.98f:.48f-.05f*(i%3),sign=id%2==0?1:-1;
            float u=i==0?.1f:(i%2==0?.56f:-.66f)+(i-3)*.114f;
            float v=i==0?0:i<=2?.63f:i==5?.95f:-.56f;
            if(i==5)u=-.25f;
            Vector3 V(float a,float b,float layer=1)=>P((u+s*a)*sign,v+s*b,layer);
            int color=i==0?Gold:i%2==0?Ivory:Mint;
            m.Quad(V(-.39f,0),V(0,.27f),V(.43f,0),V(0,-.25f),color);
            m.Tri(V(-.32f,0),V(-.63f,.23f),V(-.63f,-.23f),color);
            if(i==0){
                m.Tri(V(-.23f,.11f,2),V(-.21f,.4f,2),V(.1f,.21f,2),Coral);
                m.Tri(V(-.08f,0,2),V(-.24f,-.175f,2),V(.09f,-.02f,2),Coral);
                m.Cyl(V(.184f,.023f,3),.053f,.017f,Ink,8,Face);
            }
        }
        for(int j=0;j<6;j++){
            float u=1.04f*Cos(j*2.4f+id);
            m.Cyl(P(u,.86f*Sin(j*2.4f+id),4),j%2==0?.044f:.029f,.012f,Ivory,7,Face);
        }
    }
    static void Whale(HallMesh m){
        // The central seal replaces only the stock sailboat emblem. Both
        // Korean labels below it remain on the original wall, fully exposed.
        Vector3 V(float u,float v,int d=0)=>new(u,4.14f+v,-.558f-.012f*d);
        m.Cyl(V(0,0),1.62f,.033f,Blue,48,Face);
        m.Cyl(V(0,0,2),1.554f,.012f,Gold,48,Face);
        m.Cyl(V(0,0,3),1.505f,.012f,Ink,48,Face);
        m.Cyl(V(-.42f,.47f,4),.73f,.012f,Gold,32,Face);
        m.Cyl(V(-.42f,.47f,5),.68f,.012f,0xffdc79,32,Face);
        m.Cyl(V(-.42f,.47f,6),.58f,.012f,Gold,32,Face);
        m.Quad(V(-1.12f,-.16f,7),V(-.88f,.29f,7),V(-.24f,.50f,7),V(.60f,-.13f,7),0x29c8ca);
        m.Tri(V(-1.12f,-.16f,7),V(.60f,-.13f,7),V(-.15f,-.59f,7),0x29c8ca);
        m.Quad(V(-1.12f,-.16f,8),V(-.43f,-.19f,8),V(.58f,-.13f,8),V(-.12f,-.58f,8),Ivory);
        m.Quad(V(.20f,-.12f,9),V(.57f,-.13f,9),V(.89f,.22f,9),V(.82f,-.16f,9),0x25b4c6);
        m.Tri(V(.84f,.08f,10),V(.50f,.69f,10),V(.84f,.52f,10),0x25b4c6);
        m.Tri(V(.84f,.08f,10),V(.93f,.49f,10),V(1.27f,.52f,10),Mint);
        m.Tri(V(-.31f,.026f,11),V(-.16f,-.35f,11),V(.23f,-.48f,11),0x166598);
        m.Cyl(V(-.683f,.042f,12),.095f,.019f,Ink,12,Face);
        m.Cyl(V(-.71f,.078f,13),.029f,.015f,Ivory,8,Face);
        for(int j=0;j<3;j++){
            float a=j-1;
            m.Ball(V(-.13f+a*.23f,1.102f-Abs(a)*.18f,11),new(.139f,.282f,.03f),
                Mint,Quaternion.Euler(0,0,-a*40),8);
        }
        for(int j=0;j<2;j++){
            float gap=j==0?1.13f:.78f;
            Vector3 Wave(float x)=>V(x,-.76f-j*.259f+.078f*Sin(x*7),12);
            for(int i=0;i<24;i++)m.Rod(Wave(gap*(i/12f-1)),Wave(gap*((i+1)/12f-1)),.044f,j==0?Mint:Ivory,5);
        }
    }
}
