using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The helper and both first-person gloves are jointed paper models.
// Each moving part has one mesh, split into submeshes by material.
public sealed class BoxCrew
{
    public Transform Helper { get; }

    readonly Camera eyes;
    readonly Transform carton, surprise, brush, rag, items;
    readonly Transform[] lids = new Transform[2], arms = new Transform[2], feet = new Transform[2],
        pupils = new Transform[2], brows = new Transform[2], gloves = new Transform[2];
    readonly Material paper, cut, edge, red, gold, ink, blush, cream, mint, teal, straw, wheat, wood;
    readonly Dictionary<Transform, Batch> parts = new();
    readonly List<Object> owned = new();
    float hitTime = -10, stride, walk, scrub, grip, action, facing;
    MuseumTool current;
    float reach;
    Vector2 stroke;

    public BoxCrew(Transform room, Camera eyes, Vector3 helperPosition)
    {
        this.eyes = eyes;
        var baked = Application.isPlaying ? Resources.Load<GameObject>("Collection/Foreman") : null;
        if (baked)
        {
            Helper=Object.Instantiate(baked,helperPosition,Quaternion.identity,room).transform;
            carton=Helper.Find("Parcel");
            surprise=carton.Find("Impact marks");
            items=Joint(eyes.transform,"작업 장갑");
            items.gameObject.layer=30;
            Transform Held(string name) => Object.Instantiate(Resources.Load<GameObject>("Collection/"+name),items,false).transform;
            for(int i=0;i<2;i++){
                lids[i]=carton.Find("Hinged flap "+i);
                pupils[i]=carton.Find("Ink eye "+i);
                brows[i]=carton.Find("Folded brow "+i);
                arms[i]=carton.Find("Paper sleeve "+i);
                feet[i]=carton.Find("Folded boot "+i);
                gloves[i]=Held(i==0?"LeftGlove":"RightGlove");
            }
            brush=Held("Broom");
            rag=Held("Cloth");
            Tick(MuseumTool.Broom,false,false,false,false);
            return;
        }
        var kraft = Resources.Load<Texture2D>("Art/Kraft");
        paper = Paint(kraft ? 0xfff8eb : 0xd99b60, .12f, kraft);
        cut = Paint(0x91562f);
        edge = Paint(0xf5c183);
        red = Paint(0xef493b, .38f);
        gold = Paint(0xffb617, .39f);
        ink = Paint(0x311e20);
        blush = Paint(0xe88253);
        cream = Paint(0xffefd2);
        mint = Paint(0x72d6c2);
        teal = Paint(0x217e76, .29f);
        straw = Paint(0xe9a74a);
        wheat = Paint(0xffcf72);
        wood = Paint(0xae6035, .23f);

        Helper = Joint(room, "박스 반장", helperPosition);
        var collider = Helper.gameObject.AddComponent<BoxCollider>();
        collider.center = new(0,.63f,0);
        collider.size = new(.84f,1.24f,.69f);
        carton = Joint(Helper,"Parcel");
        Box(carton,paper,default,new(.82f,.76f,.66f),.018f);
        Box(carton,gold,default,new(.152f,.766f,.667f),.006f);
        Box(carton,ink,new(0,-.086f,-.338f),new(.064f,.033f,.013f),.014f);
        // A little crooked shipping label on one side.
        Box(carton,cream,new(.412f,-.09f,0),new(.008f,.195f,.31f),.003f);
        for (int i = 0; i < 12; ++i)
            Box(carton,ink,new(.418f,-.119f,i*.019f-.10f),new(.006f,.08f,i%3 == 0 ? .014f : .007f));
        Box(carton,cut,new(.418f,-.038f,.043f),new(.005f,.023f,.142f));
        Box(carton,gold,new(-.411f,.015f,.025f),new(.005f,.16f,.42f));

        for (int i = 0; i < 2; i++)
        {
            int s = 2*i-1;
            var lid = lids[i] = Joint(carton,"Hinged flap "+i,new(s*.394f,.365f,0));
            Box(lid,paper,new(s*.135f,0,0),new(.285f,.036f,.625f),.007f);
            Box(lid,cut,new(s*.136f,0,-.312f),new(.266f,.021f,.004f));
            for (int j=0;j<10;j++)
                Box(lid,edge,new(s*(.02f+j*.026f),0,-.315f),new(.005f,.026f,.003f),0,20*(j%2*2-1));
            Box(carton,cut,new(s*.392f,0,-.328f),new(.012f,.724f,.009f));
            Box(carton,edge,new(s*.305f,-.265f,-.334f),new(.201f,.105f,.006f),.002f,s*3);
            Box(carton,blush,new(s*.247f,-.058f,-.334f),new(.082f,.039f,.009f),.016f);
            var eye = pupils[i] = Joint(carton,"Ink eye "+i,new(s*.168f,.033f,-.336f));
            Box(eye,ink,default,Vector3.one*.08f,.04f);
            Box(eye,cream,new(-.011f,.014f,-.036f),Vector3.one*.018f,.009f);
            var brow = brows[i] = Joint(carton,"Folded brow "+i,new(s*.186f,.201f,-.36f));
            Box(brow,cut,new(0,-.013f,.012f),new(.20f,.052f,.057f),.006f);
            Box(brow,paper,default,new(.20f,.064f,.059f),.006f);

            var arm = arms[i] = Joint(carton,"Paper sleeve "+i,new(s*.404f,-.112f,0));
            Box(arm,cut,new(s*.095f,0,0),new(.19f,.071f,.095f),.008f);
            Box(arm,paper,new(s*.105f,.006f,0),new(.203f,.069f,.098f),.007f);
            Box(arm,paper,new(s*.253f,.05f,0),new(.158f,.071f,.105f),.008f,s*37);
            Box(arm,gold,new(s*.263f,.058f,0),new(.067f,.076f,.11f),.006f,s*37);
            Box(arm,paper,new(s*.33f,.117f,0),new(.14f,.136f,.088f),.015f,s*-13);
            for (int j = -1; j <= 1; ++j)
                Box(arm,paper,new(s*(.346f+j*.055f),.209f-j*j*.015f,0),new(.044f,.121f,.072f),.009f,-s*(j*21+8));
            Box(arm,paper,new(s*.255f,.156f,-.021f),new(.043f,.087f,.064f),.01f,46*s);

            var foot = feet[i] = Joint(carton,"Folded boot "+i,new(s*.218f,-.358f,0));
            Box(foot,cut,new(0,-.095f,0),new(.107f,.195f,.101f),.01f);
            Box(foot,paper,new(0,-.176f,-.038f),new(.149f,.154f,.198f),.013f);
            Box(foot,paper,new(0,-.222f,-.091f),new(.191f,.094f,.285f),.018f);
            Box(foot,cut,new(0,-.265f,-.091f),new(.185f,.023f,.28f),.007f);
        }
        surprise = Joint(carton,"Impact marks",new(.28f,.52f,-.2f));
        for (int j=-1;j<=1;j++)
            Box(surprise,gold,new(j*.112f,.07f-j*j*.03f,0),new(.047f,.164f-j*j*.039f,.036f),.009f,-j*34);

        items = Joint(eyes.transform,"작업 장갑");
        items.gameObject.layer = 30;
        for (int i=0;i<2;i++)
            BuildHand(gloves[i]=Joint(items,"Corrugated glove"),2*i-1);
        brush = Joint(items,"수수 빗자루");
        rag = Joint(items,"극세사 걸레");
        BuildBroom();
        BuildCloth();
        foreach (var pair in parts)
            owned.Add(pair.Value.Finish(pair.Key));
        parts.Clear();
        Tick(MuseumTool.Broom,false,false,false,false);
    }

    void BuildHand(Transform hand, int s)
    {
        // Local +Z points toward the fingertips. Tape wraps both sides of the cuff.
        Box(hand,paper,new(0,0,-.232f),new(.127f,.083f,.43f),.01f);
        Box(hand,red,new(0,0,-.136f),new(.131f,.088f,.069f),.005f);
        Box(hand,edge,new(0,0,-.08f),new(.13f,.086f,.008f));
        Box(hand,paper,new(0,0,-.007f),new(.135f,.081f,.134f),.013f);
        for (int side=-1; side<=1; side+=2)
        {
            Box(hand,cut,new(.063f*side,0,-.265f),new(.005f,.06f,.182f));
            for (int i=0;i<9;i++)
                Box(hand,edge,new(.066f*side,0,-.339f+i*.019f),new(.004f,.065f,.005f),0,0,16*(i%2*2-1));
        }
        for (int j=-1;j<=1;++j)
        {
            float x = j*.046f;
            float z = .074f-j*j*.012f;
            Box(hand,cut,new(x,.004f,z),new(.043f,.043f,.082f),.006f);
            Box(hand,paper,new(x,.014f,z),new(.043f,.042f,.084f),.005f);
            Box(hand,paper,new(x,-.01f,z+.051f),new(.042f,.044f,.073f),.006f,0,53);
        }
        Box(hand,paper,new(-s*.075f,-.003f,.015f),new(.048f,.057f,.097f),.008f,-14*s);
        Box(hand,paper,new(-s*.069f,.03f,.052f),new(.047f,.052f,.07f),.007f,-9*s,-28);
    }

    void BuildBroom()
    {
        Box(brush,wood,new(0,.1f,0),new(.045f,.986f,.045f),.022f);
        Box(brush,teal,new(0,-.002f,0),new(.052f,.277f,.052f),.024f);
        for(int i=-1;i<=1;i+=2)
            Box(brush,cream,new(0,i*.124f,0),new(.055f,.013f,.055f),.024f);
        Box(brush,teal,new(0,.475f,0),new(.067f,.109f,.067f),.027f);
        Box(brush,gold,new(0,.44f,0),new(.071f,.019f,.071f),.028f);
        // Individual tufts fan out from a two-piece bound ferrule.
        for (int i=-10;i<=10;i++)
        {
            float d = i*.1f;
            float h = .268f-d*d*.022f+.008f*Mathf.Cos(i*71);
            Box(brush,i%3==0?wheat:straw,new(d*.157f,.52f+h*.5f,0),new(.021f,h,.06f),.004f,-d*24);
            Box(brush,i%2==0?straw:wheat,new(d*.164f,.707f,-.031f),new(.006f,h*.48f,.004f),.001f,-d*23);
        }
        Box(brush,teal,new(0,.539f,0),new(.277f,.089f,.083f),.016f);
        Box(brush,cream,new(0,.575f,0),new(.28f,.011f,.084f),.004f);
        Box(brush,red,new(0,.615f,0),new(.333f,.031f,.074f),.007f);
        for (int s=-1;s<=1;s+=2)
            Box(brush,gold,new(s*.085f,.534f,-.043f),new(.024f,.024f,.009f),.011f);
    }

    void BuildCloth()
    {
        Box(rag,teal,new(0,0,.026f),new(.302f,.212f,.036f),.016f,4);
        Box(rag,mint,default,new(.326f,.218f,.049f),.02f);
        Box(rag,mint,new(0,.088f,-.022f),new(.324f,.053f,.047f),.02f);
        for (int s=-1;s<=1;s+=2)
        {
            Box(rag,cream,new(.127f*s,0,-.025f),new(.012f,.202f,.004f));
            Box(rag,cream,new(.127f*s,.088f,-.046f),new(.012f,.04f,.004f));
            for(int i=-6;i<=6;i++)
                Box(rag,teal,new(i*.022f,.095f*s,s>0?-.047f:-.026f),new(.012f,.004f,.003f));
        }
        Box(rag,cream,new(.162f,-.049f,0),new(.042f,.056f,.006f),.003f);
        Box(rag,red,new(.175f,-.049f,-.004f),new(.005f,.05f,.003f));
    }

    public void Surprise() => hitTime = Time.time;

    public void Tick(MuseumTool tool, bool working, bool carrying, bool moving, bool celebrating,Vector3 gripOffset=default,float lower=0,CleanupSpot oceanSpot=null)
    {
        float t = Time.time;
        float hit = Mathf.Clamp01((t-hitTime)/.83f);
        float jump = Mathf.Sin(hit*Mathf.PI);
        float dance = celebrating ? Mathf.Abs(Mathf.Sin(t*5)) : 0;
        float wave = Mathf.Sin(t*2.7f);
        Vector3 dir = eyes.transform.position - Helper.position;
        float yaw = Mathf.Clamp(Mathf.Atan2(-dir.x,-dir.z)*Mathf.Rad2Deg,-50,50);
        // Turn only the model. Its stationary hit box must not push loose pottery.
        facing = Mathf.Lerp(facing,yaw,1-Mathf.Exp(-4*Time.deltaTime));
        carton.localPosition = new(0,.637f+.014f*(wave+1)+jump*.316f+dance*.175f,0);
        carton.localRotation = Quaternion.Euler(-jump*18,facing,wave*1.4f+jump*Mathf.Sin(hit*19)*13+Mathf.Sin(t*5)*dance*8);
        surprise.gameObject.SetActive(hit<.92f);
        for(int i=0; i<2; ++i)
        {
            int s = 2*i-1;
            float flap = Mathf.Sin(t*4+s);
            lids[i].localRotation = Quaternion.Euler(0,0,s*(29+flap*5+jump*39+dance*23));
            arms[i].localRotation = Quaternion.Euler(0,s*12,s*(-53+flap*7+jump*84+dance*101));
            feet[i].localRotation = Quaternion.Euler(24*jump+s*dance*28,-s*10,s*(jump*21+dance*8));
            float blink = t%3.7f < .12f && hit>=1 ? .08f : 1;
            pupils[i].localScale = new(1+jump*.28f,1.39f*blink+jump*.24f,.29f);
            brows[i].localRotation = Quaternion.Euler(0,0,-s*(15+wave*4+jump*16));
        }

        float dt = Time.deltaTime;
        walk = Mathf.MoveTowards(walk,moving?1:0,dt*5);
        stride += dt*walk*10;
        grip = Mathf.MoveTowards(grip,carrying?1:0,dt*8);
        if (current!=tool) { current=tool; action=1; }
        action=Mathf.MoveTowards(action,0,dt*5);
        scrub=Mathf.MoveTowards(scrub,working&&!carrying?1:0,dt*7);
        // Raise the tool to the actual cleaning front. Use camera-space slopes
        // so the same motion lines up at both near and far interaction distances.
        reach=Mathf.MoveTowards(reach,oceanSpot?1:0,dt*7);
        if(oceanSpot){
            Vector3 point=oceanSpot.transform.position;
            if(tool==MuseumTool.Cloth){
                point+=oceanSpot.transform.right*OceanWash.WipeX(oceanSpot.Progress,0);
            }else{
                point+=eyes.transform.right*Mathf.Lerp(-.24f,.35f,oceanSpot.Progress);
            }
            var v=eyes.transform.InverseTransformPoint(point);
            stroke=Vector2.ClampMagnitude(new Vector2(v.x,v.y)/Mathf.Max(.3f,v.z),.43f);
        }
        lower*=1-reach;
        float swing = scrub*Mathf.Sin(t*12);
        float bounce = scrub*Mathf.Cos(t*12);
        float bob = (1-grip)*(.013f*Mathf.Sin(stride*2)*walk+.005f*wave);
        items.localPosition = new Vector3((1-grip)*(.016f*Mathf.Cos(stride)*walk+lower*.12f),bob-(action*.12f+lower*.36f)*(1-grip),0)+gripOffset*grip;
        bool broom = tool==MuseumTool.Broom;
        brush.gameObject.SetActive(!carrying&&broom);
        rag.gameObject.SetActive(!carrying&&!broom);
        Vector3 fist = broom
            ? new(.527f-.292f*scrub+swing*.085f,-.269f-.017f*scrub+bounce*.02f,.69f+.03f*scrub)
            : new(.362f-.245f*scrub+swing*.18f,-.224f+.117f*scrub+bounce*.064f,.715f+.085f*scrub);
        Quaternion palm = Quaternion.Euler(-34,-19,12+swing*11);
        if (broom)
        {
            Vector3 up = new(.365f-.612f*scrub+.335f*swing,.72f-.50f*scrub+.126f*bounce,.64f+.29f*scrub);
            // The end of the bristles is 0.76m above the grip along local Y.
            var tip=up.normalized*.76f+palm*new Vector3(0,.028f,.052f);
            float z=fist.z+tip.z;
            fist=Vector3.Lerp(fist,new Vector3(stroke.x*z+.28f*swing-tip.x,
                stroke.y*z-.027f+.047f*bounce-tip.y,fist.z),reach);
            brush.localScale=Vector3.one*(.85f+scrub*.15f);
            brush.SetLocalPositionAndRotation(fist+palm*new Vector3(0,.028f,.052f), Quaternion.LookRotation(Vector3.Cross(Vector3.right,up),up));
        }
        else{
            fist=Vector3.Lerp(fist,new Vector3(stroke.x*.88f+.05f+.029f*swing,
                stroke.y*.88f-.075f+.073f*bounce,fist.z),reach);
            rag.SetLocalPositionAndRotation(fist+new Vector3(-.053f,.072f,.078f),Quaternion.Euler(-14,-18,-16+swing*22));
        }

        for (int i=0; i<2; ++i)
        {
            int s = 2*i-1;
            Vector3 rest = i==0 ? new(-.47f,-.344f,.745f) : fist;
            Quaternion rot = i==0 ? Quaternion.Euler(-31,22,-22) : palm;
            gloves[i].SetLocalPositionAndRotation(Vector3.Lerp(rest,new(s*.198f,-.308f,.794f),grip),
                Quaternion.Slerp(rot,Quaternion.Euler(-24,-s*32,s*52),grip));
        }
    }

    public void Dispose()
    {
        foreach(var asset in owned) if (asset) Object.Destroy(asset);
        owned.Clear();
    }

    Material Paint(int rgb, float gloss=.11f, Texture texture=null)
    {
        var material = new Material(Resources.Load<Material>("MuseumBase"));
        material.color = new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        material.SetFloat("_Glossiness",gloss);
        if(texture) material.mainTexture=texture;
        owned.Add(material);
        return material;
    }

    static Transform Joint(Transform parent,string name,Vector3 pos=default)
    {
        var joint = new GameObject(name).transform;
        joint.SetParent(parent,false);
        joint.gameObject.layer=parent.gameObject.layer;
        joint.localPosition=pos;
        return joint;
    }

    void Box(Transform joint, Material material, Vector3 pos, Vector3 size, float bevel=0, float roll=0, float pitch=0)
    {
        if (!parts.TryGetValue(joint,out var batch)) parts[joint]=batch=new Batch();
        batch.Add(material,pos,size,bevel,Quaternion.Euler(pitch,0,roll));
    }

    sealed class Batch
    {
        readonly List<Vector3> verts=new(), normals=new();
        readonly List<Vector2> uv=new();
        readonly Dictionary<Material,List<int>> tris=new();
        static readonly Vector3[] axes={Vector3.right,Vector3.up,Vector3.forward};

        public void Add(Material mat, Vector3 pos, Vector3 size, float radius, Quaternion rot)
        {
            if(!tris.TryGetValue(mat,out var indices)) tris[mat]=indices=new List<int>();
            // A face includes three strips on each axis. Project its outer ring
            // onto a rounded core to give folded paper edges a soft highlight.
            var half=size*.5f;
            float r = Mathf.Min(radius,.98f*Mathf.Min(half.x,Mathf.Min(half.y,half.z)));
            Vector3 core=half-Vector3.one*r;
            int steps = r>0?3:1;
            for (int axis=0;axis<3;axis++)
            for (int sign=-1;sign<=1;sign+=2)
            {
                int u=(axis+1)%3, v=(axis+2)%3;
                Vector3 outward=axes[axis]*sign;
                int start=verts.Count;
                for (int j=0;j<=steps;j++)
                for (int i=0;i<=steps;i++)
                {
                    float x = i==0?-half[u]:i==steps?half[u]:i==1?-core[u]:core[u];
                    float y = j==0?-half[v]:j==steps?half[v]:j==1?-core[v]:core[v];
                    Vector3 p=outward*half[axis]+axes[u]*x+axes[v]*y*sign;
                    Vector3 center=Vector3.Min(core,Vector3.Max(-core,p));
                    Vector3 n=r>0?(p-center).normalized:outward;
                    verts.Add(pos+rot*(center+n*r));
                    normals.Add(rot*n);
                    uv.Add(new(.5f+x*1.2f,.5f+y*1.2f));
                    if(i==0||j==0) continue;
                    int b=start+j*(steps+1)+i, a=b-steps-2;
                    indices.Add(a); indices.Add(a+1); indices.Add(b);
                    indices.Add(a); indices.Add(b); indices.Add(b-1);
                }
            }
        }

        public Mesh Finish(Transform target)
        {
            var mesh = new Mesh { name=target.name, subMeshCount=tris.Count };
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,uv);
            var mats=new Material[tris.Count];
            int n=0;
            foreach(var pair in tris)
            {
                mats[n]=pair.Key;
                mesh.SetTriangles(pair.Value,n++);
            }
            target.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=target.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=mats;
            if(target.gameObject.layer==30)
            {
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
            }
            mesh.UploadMeshData(Application.isPlaying);
            return mesh;
        }
    }
}
