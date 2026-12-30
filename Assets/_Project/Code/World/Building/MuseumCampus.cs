using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static MuseumPlan;
using Finish=HallMesh.Surface;

// Two stacked floors. The staircases, nave and galleries stay in the
// same physics scene. These are scenery; the playable collection lives in 01.
public sealed partial class MuseumCampus
{
    const int Ivory=0xffe9ca, Oak=0xab6238, Walnut=0x613c32, Gold=0xefaf43,
        Ink=0x154448, Mint=0x7ccfaf, Glow=0xfff0af, Stone=0xf2dabe, Deep=0x2d363b;
    readonly Transform root;
    Transform chunk;
    readonly Material surface, lettering;
    readonly List<Mesh> meshes=new();
    readonly HallMesh m=new();
    int displays;
    readonly System.Random layout;
    readonly HallMesh artifact=new();
    readonly Material[] guides;
    public readonly List<PuzzleCase> Collection=new();
    Transform lastShell;
    public int TriangleCount{get;private set;}
    public MuseumCampus(Transform parent,Material font,int seed,Material[] finishes){
        layout=new System.Random(seed^903785);
        guides=finishes;
        root=new GameObject("상설 전시관 · 대회랑과 8개 관").transform;
        root.SetParent(parent,false);lettering=font;
        surface=new Material(Resources.Load<Shader>("GrandHall"));
        Start("회랑 구조");
        Solid(new(0,-.1f,(Entry+First)*.5f),new(18,.2f,16));
        Solid(new(0,-.1f,(End+First)*.5f),new(2*HalfWidth,.2f,First-End));
        Solid(new(0,15.36f,(End+Entry)*.5f),new(18,.2f,Entry-End));
        for(int side=-1;side<=1;side+=2){
            Solid(new(side*21,Upper-.1f,(First+End)*.5f),new(Width,.20f,First-End));
            Solid(new(side*21,Upper+7.64f,(First+End)*.5f),new(Width,.24f,First-End));
        }
        for(int row=-1;row<Rows;row++)Nave(row);
        for(int id=2;id<=AdditionalRooms+1;id++)Gallery(id);
        StairsAndBridges();
        Debug.Log($"MUSEUM_MAP {displays} exhibits, {meshes.Count} batches, {TriangleCount} triangles, {AdditionalRooms} additional rooms");
    }
    public void Dispose(){
        foreach(var mesh in meshes)Object.Destroy(mesh);
        Object.Destroy(surface);
    }
    void Start(string name){
        chunk=new GameObject(name).transform;
        chunk.SetParent(root,false);m.Frame(default);
    }
    void Bake(Vector3 center,Vector3 anchor=default){
        var mesh=m.FinishMesh(chunk.name);
        meshes.Add(mesh);
        TriangleCount+=(int)mesh.GetIndexCount(0)/3;
        chunk.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var render=chunk.gameObject.AddComponent<MeshRenderer>();
        render.sharedMaterial=surface;
        render.shadowCastingMode=ShadowCastingMode.Off;
        render.receiveShadows=false;render.lightProbeUsage=LightProbeUsage.Off;
        var props=new MaterialPropertyBlock();
        props.SetVector("_Hub",new Vector4(center.x,center.z,anchor.x,anchor.z));
        props.SetFloat("_Level",center.y);
        render.SetPropertyBlock(props);
    }
    Transform Solid(Vector3 p,Vector3 size){
        var t=new GameObject("경계").transform;
        t.SetParent(chunk,false);
        t.SetPositionAndRotation(m.Point(p),m.Rotation);
        t.gameObject.AddComponent<BoxCollider>().size=size;
        return t;
    }
    void Word(string value,Vector3 p,float height,int hex,float yaw=0){
        var t=new GameObject(value).transform;
        t.SetParent(chunk,false);
        t.SetPositionAndRotation(m.Point(p),m.Rotation*Quaternion.Euler(0,yaw,0));
        var label=t.gameObject.AddComponent<TextMesh>();
        label.font=MuseumGame.InterfaceFont;
        var renderer=t.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=lettering;
        renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
        label.fontSize=64;label.characterSize=height/6.4f;
        label.fontStyle=FontStyle.Bold;
        label.color=new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        label.text=value;
    }
    void B(Vector3 p,Vector3 size,int color)=>m.Box(p,size,color);
    void Lit(Vector3 p,Vector3 size,int color=Glow){
        m.Finish=Finish.Light;B(p,size,color);m.Finish=Finish.Solid;
    }
    void Wood(Vector3 p,Vector3 size,int color=Oak){
        m.Finish=Finish.Timber;B(p,size,color);m.Finish=Finish.Solid;
    }
    void StoneFloor(float width,int color){
        m.Finish=Finish.Paving;
        B(new(0,-.07f,0),new(width,.14f,16),color);
        m.Finish=Finish.Solid;
    }
    void Slab(Vector3 center,Vector3 size,int tint){
        B(center,size,tint);Solid(center,size);
    }
    void Bench(int accent){
        Solid(new(0,.29f,0),new(3.33f,.58f,1.04f));
        for(int i=-1;i<=1;i+=2){
            Wood(new(i*1.24f,.21f,0),new(.25f,.42f,.89f),Walnut);
            B(new(i*1.24f,.055f,0),new(.28f,.11f,.91f),Gold);
        }
        Wood(new(0,.411f,0),new(3.36f,.184f,1.08f));
        for(int i=-1;i<=1;i++)B(new(i*1.1f,.55f,0),new(1.065f,.174f,1.01f),accent);
    }
    void Planter(Vector3 p,int accent){
        Solid(p+Vector3.up*.46f,new(.92f,.92f,.92f));
        m.Frustum(p+Vector3.up*.45f,.39f,.55f,.9f,Ivory,10);
        m.Cyl(p+Vector3.up*.86f,.57f,.10f,Gold,10);
        m.Cyl(p+Vector3.up*.925f,.51f,.04f,Walnut,10);
        for(int i=0;i<13;i++){
            float t=2.40f*i,h=1.42f-i*.052f,r=.056f*i;
            var d=new Vector3(r*Mathf.Cos(t),h,r*Mathf.Sin(t));
            var n=Vector3.Cross(Vector3.up,d.normalized).normalized*.182f;
            var baseP=p+Vector3.up*.92f;
            var end=baseP+d;
            var fold=baseP+d*.57f+Vector3.up*.1f;
            var a=baseP+.56f*d+n;var b=baseP+.56f*d-n;
            int color=i%3==0?accent:i%3==1?0x349479:0x206256;
            m.Tri(baseP,a,fold,color);m.Tri(baseP,fold,b,color);
            m.Tri(fold,a,end,color);m.Tri(fold,end,b,color);
        }
    }
    void Gallery(int id){
        int theme=Theme(id),index=Index(id),level=theme/4;
        int row=(theme%4)/2*4+index;
        int side=theme%2==0?-1:1;
        var c=Center(id);
        int accent=Accent[theme],dark=Dark[theme];
        Start(Sign(id));m.Frame(c);
        int paving=theme switch{0=>0xe2bb8d,1=>0xf3dfbf,2=>0xb4d4dd,3=>0xc4d4a6,4=>0x535c85,5=>0xd4b9a1,6=>0xa6c9bf,_=>0xf3d6c9};
        StoneFloor(Width,paving);
        for(int s=-1;s<=1;s+=2){
            B(new(10.88f*s,.006f,0),new(.096f,.012f,13.82f),accent);
            B(new(0,.006f,6.88f*s),new(21.82f,.012f,.096f),accent);
            B(new(10.7f*s,.006f,0),new(.041f,.012f,13.44f),Gold);
            B(new(0,.006f,6.7f*s),new(21.44f,.012f,.041f),Gold);
            B(new(10*s,7.63f,0),new(4,.22f,16),theme==4||theme==6?dark:Ivory);
            B(new(8*s,7.22f,0),new(.24f,.44f,16),dark);
            Lit(new(8*s,6.99f,0),new(.137f,.04f,15.8f));
        }
        Ceiling(theme,index);
        for(int n=0;n<4;n++){
            var direction=Quaternion.Euler(0,90*n,0)*Vector3.forward;
            bool across=n==1||n==3;
            int other=n==0?row-1:row+1;
            int next=across?(direction.x*side<0?0:-1):other<0||other>=Rows?-1:Id(side,other,level);
            m.Frame(c+direction*(across?Width*.5f:8),90*n);
            RoomWall(theme,index,n,next);
            if(!across)for(int s=-1;s<=1;s+=2){
                Slab(new(10*s,3.77f,-.11f),new(4,7.54f,.22f),dark);
                for(int k=0;k<9;k++) Wood(new((8.24f+.43f*k)*s,3.24f,-.25f),new(.24f,6.42f,.164f),theme>3?accent:Oak);
                B(new(10*s,6.13f,-.34f),new(4,.12f,.21f),Gold);
                B(new(10*s,.48f,-.33f),new(4,.96f,.28f),dark);
                Lit(new(10*s,6.91f,-.26f),new(3.72f,.082f,.11f));
            }
        }
        var positions=ScatterSites(c,side);int cursor=0;
        for(int slot=0;slot<Items;slot++){
            var at=Display(id,slot);bool big=slot<2;
            float yaw=big?side*(at.z>c.z?59:121):at.z>c.z?0:180;
            m.Frame(at,yaw);
            if(big)Plinth(id,slot);else Cabinet(id,slot);
            string relic=Artwork(id,slot);
            if(relic==null)Model(artifact,id,slot);
            if(relic==null && artifact.Triangles==0 || string.IsNullOrWhiteSpace(Item(id,slot)))
                throw new System.InvalidOperationException("Missing display "+id+" / "+slot);
            var model=relic==null?artifact.FinishMesh(Item(id,slot),true):null;
            var pin=new GameObject(Item(id,slot)).transform;
            pin.SetParent(chunk,false);
            pin.SetPositionAndRotation(at+Vector3.up*(big?.79f:1.017f),Quaternion.Euler(0,yaw,0));
            var homes=new Vector3[big?4:3];
            for(int j=0;j<homes.Length;j++)homes[j]=positions[cursor++];
            if(relic==null)AddCut(pin,lastShell,model,id,slot,big?1:.29f,homes);
            else AddArtwork(pin,lastShell,relic,id,slot,homes);
            displays++;
        }
        m.Frame(c+new Vector3(side*10.31f,0,0),side*90);
        Bench(accent);
        Planter(new(-3.47f,0,0),Mint);Planter(new(3.47f,0,0),Mint);
        for(int s=-1;s<=1;s+=2){
            m.Frame(c+new Vector3(-side*9.32f,0,s*5.63f));
            Planter(default,Pale[theme]);
        }
        Bake(c,Display(id));
    }
    void Cabinet(int id,int slot){
        int t=Theme(id),accent=Accent[t],dark=Dark[t];
        lastShell=Solid(new(0,.78f,0),new(1.78f,1.56f,1.53f));
        B(new(0,.096f,0),new(1.85f,.19f,1.60f),dark);
        B(new(0,.48f,0),new(1.699f,.68f,1.47f),accent);
        B(new(0,.838f,0),new(1.86f,.088f,1.59f),Gold);
        B(new(0,.92f,0),new(1.83f,.095f,1.55f),Ivory);
        m.Cyl(new(0,.989f,0),.702f,.056f,dark,18);
        B(new(0,.52f,-.76f),new(1.38f,.39f,.08f),Gold);
        B(new(0,.52f,-.81f),new(1.33f,.344f,.05f),dark);
        Word(Item(id,slot),new(0,.52f,-.849f),.14f,Glow);
        for(int s=-1;s<=1;s+=2){
            B(new(.85f*s,1.69f,.719f),new(.04f,1.52f,.04f),Gold);
            B(new(.85f*s,1.69f,-.719f),new(.031f,1.52f,.031f),Gold);
        }
        B(new(0,2.49f,0),new(1.84f,.114f,1.56f),dark);
        Lit(new(0,2.416f,0),new(1.63f,.045f,1.32f));
    }
    void Plinth(int id,int slot){
        int theme=Theme(id),accent=Accent[theme],dark=Dark[theme];
        int sides=theme==0||theme==5?8:theme==6?6:32;
        var col=new GameObject("전시 받침").transform;
        col.SetParent(chunk,false);col.position=m.Point(default);
        lastShell=col;
        var body=col.gameObject.AddComponent<CapsuleCollider>();
        body.radius=2.38f;body.height=5.06f;body.center=new(0,1,0);
        m.Cyl(new(0,.11f,0),2.5f,.22f,dark,sides);
        m.Cyl(new(0,.231f,0),2.45f,.044f,Gold,sides);
        m.Cyl(new(0,.434f,0),2.349f,.38f,accent,sides);
        m.Cyl(new(0,.61f,0),2.45f,.083f,Gold,sides);
        m.Cyl(new(0,.716f,0),2.48f,.148f,Ivory,sides);
        m.Ring(new(0,.796f,0),2.25f*Mathf.Cos(Mathf.PI/sides),.048f,.012f,Gold,sides,Quaternion.Euler(0,180f/sides,0));
        B(new(0,.43f,-2.4f),new(2.13f,.434f,.13f),Gold);
        B(new(0,.43f,-2.474f),new(2.07f,.393f,.03f),dark);
        Word(Item(id,slot),new(0,.426f,-2.50f),.167f,Glow);
        m.Finish=Finish.Light;
        m.Ring(new(0,6.29f,0),2.032f,.113f,.10f,Glow,24);
        m.Finish=Finish.Solid;
        m.Ring(new(0,6.4f,0),2.034f,.16f,.143f,Gold,24);
        for(int i=0;i<3;i++){
            float a=i*Mathf.PI*2/3;
            B(new(Mathf.Sin(a)*2,6.98f,Mathf.Cos(a)*2),new(.04f,1.16f,.04f),Walnut);
        }
    }
}
