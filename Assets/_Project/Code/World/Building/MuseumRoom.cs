using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// All placements are in metres. The workshop contains the three original puzzles and two flanking displays.
public sealed class MuseumRoom
{
    public readonly PuzzleCase[] Cases=new PuzzleCase[3];
    public readonly RelicPiece[] Pieces;
    public readonly CleanupSpot[] Spots;
    public readonly Vector3 HelperPosition = new(-.61f,0,-1.55f);
    readonly Transform root, damage;
    readonly Material stone, floor, panel, oak, deep, jade, bronze, brass, liner, paper, tape, strip, glass, reflection, shadow, lamp;
    readonly List<Object> owned = new();
    readonly Light sun;
    readonly Material[] guides;
    readonly Shader surface = Resources.Load<Shader>("GallerySurface");
    readonly Shader alpha = Resources.Load<Shader>("GalleryGlass");
    readonly Dictionary<Material,List<MeshFilter>> staticParts = new();
    Material fontMat;
    readonly MuseumCampus campus;
    RoomVisibility visibility;
    public void UpdateVisibility(Vector3 eye, RelicPiece carried){
        visibility ??= new RoomVisibility(root, campus);
        visibility.Update(eye, carried);
    }
    public readonly List<PuzzleCase> Exhibits=new();
    public readonly List<RelicPiece> Shards=new();
    readonly Transform[] flankModel=new Transform[2],flankShell=new Transform[2];
    public void ShowDamage(bool show){
        damage.gameObject.SetActive(show);
        foreach(var spot in Spots)spot.gameObject.SetActive(show && !spot.Finished);
    }

    public MuseumRoom(Transform parent,int seed)
    {
        root = Empty("국립중앙박물관 · 유물 복원실",default,parent);
        damage = Empty("Quake damage",default);
        stone = Mat(0xf2dfc6,1);
        floor = Mat(0xe5d0bb,1);
        panel = Mat(0xfcdeb5,4);
        oak = Mat(0xbb7946,2);
        deep = Mat(0x225556);
        jade = Mat(0x6caf99);
        bronze = Mat(0x553d33,5);
        brass = Mat(0xf2b552,5);
        liner = Mat(0xfff2d1);
        paper = Mat(0xfffbef,0,"Kraft");
        tape = Mat(0xffaf21);
        strip = Mat(0xfff8d4,3);

        glass = Tint(0xbee9fa,.09f);
        reflection = Tint(0xfff8d7,.19f);
        shadow = Tint(0x4a231c,.35f);
        var fade = Own(new Texture2D(64,64,TextureFormat.RGBA32,false));
        for(int y=0;y<64;y++) for(int x=0;x<64;x++){
            float d=new Vector2(x-31.5f,y-31.5f).magnitude/32f;
            fade.SetPixel(x,y,new Color(1,1,1,1-Mathf.SmoothStep(0,1,d)));
        }
        fade.Apply(false,true);
        shadow.mainTexture=fade;
        lamp = Mat(0xffd873,3);
        fontMat=Own(new Material(Resources.Load<Shader>("GalleryType")));
        fontMat.mainTexture=MuseumGame.InterfaceFont.material.mainTexture;
        Font.textureRebuilt+=OnFontRebuilt;
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.74f,.73f,.72f);
        RenderSettings.fog=false;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowResolution=ShadowResolution.High;
        QualitySettings.shadowDistance=24;
        QualitySettings.shadowCascades=2;
        QualitySettings.antiAliasing=4;
        QualitySettings.pixelLightCount=6;
        sun=Empty("Afternoon sun",new(0,8,0)).gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(.88f,-.72f,.42f));
        sun.intensity=1.04f;
        sun.color=new Color(1f,.92f,.80f);
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.85f;
        sun.shadowBias=.022f;
        sun.shadowNormalBias=.22f;
        RenderSettings.sun=sun;
        var guideShader=Resources.Load<Shader>("PuzzleGuide");
        Material Guide(int rgb,int accent,bool highlighted){
            var m=Own(new Material(guideShader));
            m.color=RGB(rgb);m.SetColor("_Accent",RGB(accent));
            m.SetFloat("_Lit",highlighted?1:0);return m;
        }
        guides=new[]{Guide(0x96afbc,0xdffbff,false),Guide(0x718b9e,0xd5e6e7,false),
            Guide(0xf9aa49,0xffefb6,true),Guide(0x45efbd,0xf5ffcb,true)};
        Architecture();
        for (int i=-2;i<=2;i++) Case(i);
        FieldKit.Dress(root);
        Solid("청소 카트",new(-4,.48f,-1.52f),new(2.11f,.96f,1.01f));
        Solid("운송 상자",new(4.1f,.36f,-1.83f),new(1.88f,.72f,1.13f));
        Blob(-4,-1.52f,3.24f,1.86f);Blob(4.1f,-1.83f,2.90f,1.76f);
        var cleaning=new List<CleanupSpot> {
            CleanupSpot.Create(root,MuseumTool.Broom,new(-2.89f,.008f,-3.05f),37),
            CleanupSpot.Create(root,MuseumTool.Broom,new(2.92f,.008f,-3.03f),24),
            CleanupSpot.Create(root,MuseumTool.Broom,new(-2.99f,.008f,-.02f),2),
            CleanupSpot.Create(root,MuseumTool.Broom,new(1.13f,.008f,1.54f),8),
            CleanupSpot.Create(root,MuseumTool.Broom,new(3.08f,.008f,1.29f),9),
            CleanupSpot.Create(root,MuseumTool.Cloth,new(-4.28f,1.62f,3.619f),6),
            CleanupSpot.Create(root,MuseumTool.Cloth,new(4.28f,1.70f,3.619f),7)
        };
        Pieces=Scatter(seed);
        Blob(HelperPosition.x,HelperPosition.z,1.52f,.98f);
        BatchScenery();
        campus=new MuseumCampus(root,fontMat,seed,guides);
        GalleryCleaning(cleaning,seed);
        Spots=cleaning.ToArray();
        for(int i=0;i<2;i++)campus.Flank(flankModel[i],flankShell[i],i);
        Exhibits.AddRange(Cases);
        Exhibits.AddRange(campus.Collection);
        var shadows = new List<RelicPiece>[MuseumPlan.AdditionalRooms + 2];
        foreach(var display in Exhibits){
            Shards.AddRange(display.Parts);
            if(!display.Cut)continue;
            if(display.RoomId>1){
                var group = shadows[display.RoomId] ??= new List<RelicPiece>();
                group.AddRange(display.Parts);
                continue;
            }
            foreach(var p in display.Parts){
                float w=Mathf.Clamp(p.Radius*2.72f,.48f,1.83f);
                var decal=Plane("바닥 그림자",new(p.Home.x,.032f,p.Home.z),w,w*.88f,shadow,0);
                decal.Rotate(90,0,0);
                p.Contact=decal.gameObject;
            }
        }
        for(int id=2; id<shadows.Length; id++)
            new GalleryShadows(root, id, shadows[id], shadow, Own(new Mesh {name="Gallery floor shadows"}));
        Debug.Log($"MUSEUM_QUAKE {Exhibits.Count} exhibits, {Shards.Count} fragments");
    }

    void GalleryCleaning(List<CleanupSpot> spots,int seed)
    {
        // Use a separate stream so dust variation does not change the puzzle scatter.
        var rng=new System.Random(seed ^ 615113);
        float Jitter(float radius)=>(float)(rng.NextDouble()*2-1)*radius;
        var janitor=Empty("본관 청소 구역",default);
        void Pile(Vector3 pos,float yaw,float scale=1){
            var t=CleanupSpot.Create(janitor,MuseumTool.Broom,pos,rng.Next());
            t.transform.rotation=Quaternion.Euler(0,yaw,0);
            t.transform.localScale=Vector3.one*scale;
            spots.Add(t);
        }
        var westPanes=CabinetGlass(2);
        var eastPanes=CabinetGlass(6);
        var tint=Tint(0xffffff,1);
        for(int id=2;id<=MuseumPlan.AdditionalRooms+1;id++){
            var c=MuseumPlan.Center(id);
            float side=Mathf.Sign(c.x), flank=rng.Next(2)==0?1:-1;
            Vector3 Floor(float x,float z,float y=.008f)=>c+new Vector3(x*side,y,z);
            // The shard grid ends at |z|=2.88, plus up to .97 m for the largest
            // pieces. Keep the aisle, doorway and the two plinths usable in any seed.
            Pile(Floor(-11.26f,Jitter(1.12f),.014f),90+Jitter(5),.85f);
            Pile(Floor(-8.03f+Jitter(.12f),flank*(5.03f+Jitter(.23f))),Jitter(33));
            Pile(Floor(.69f+Jitter(.46f),-flank*(5.18f+Jitter(.44f))),Jitter(55),1.09f);
            Pile(Floor(3.92f+Jitter(.74f),Jitter(.18f)),Jitter(18),1.1f);
            var pane=Empty("진열장 유리",c,janitor);
            pane.gameObject.AddComponent<MeshFilter>().sharedMesh=side<0?westPanes:eastPanes;
            var r=pane.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial=tint;r.shadowCastingMode=ShadowCastingMode.Off;
            // Both sides of the gallery get a dirty case. The trigger lies just
            // ahead of its shell, facing inwards toward the visitor.
            for(int row=0;row<2;row++){
                var at=MuseumPlan.Display(id,2+row*3+rng.Next(3));
                var turn=Quaternion.Euler(0,180*row,0);
                var point=at+turn*new Vector3(Jitter(.25f),1.74f+Jitter(.14f),-.767f);
                var spot=CleanupSpot.Create(janitor,MuseumTool.Cloth,point,rng.Next());
                spot.transform.rotation=turn;
                spots.Add(spot);
            }
        }
        // Lead the player down the central aisle without covering the floor
        // medallions or placing anything under the south staircase.
        Pile(new(0,.008f,-10.65f),-14,1.21f);
        Pile(new(1.37f,.008f,-17.83f),28,1.15f);
        Pile(new(-2.20f,.008f,-19.3f),-33);
        Pile(new(.12f,.008f,-21.48f),9,1.28f);
        for(int row=0;row<MuseumPlan.Rows;row++){
            float x=row==MuseumPlan.Rows-1?-4.92f:(row%2==0?-1:1)*(1.45f+Jitter(.70f));
            Pile(new(x,.008f,MuseumPlan.First-row*MuseumPlan.Cell-3.56f+Jitter(.53f)),Jitter(49),1.21f);
        }
    }

    // Share a six-pane mesh across each wing. The glass has no collider,
    // leaving cloth targets and assembly guides independent.
    Mesh CabinetGlass(int prototype)
    {
        var sheet=Own(new Mesh {name="본관 진열 유리"});
        var vertices=new List<Vector3>();
        var colors=new List<Color32>();
        var faces=new List<int>();
        void Strip(float x,float y,float width,float rise,float skew,Color32 color){
            int n=vertices.Count;
            vertices.Add(new(x,y,-.732f));
            vertices.Add(new(x+skew,y+rise,-.732f));
            vertices.Add(new(x+skew+width,y+rise,-.732f));
            vertices.Add(new(x+width,y,-.732f));
            for(int i=0;i<4;i++)colors.Add(color);
            faces.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
        }
        var center=MuseumPlan.Center(prototype);
        for(int slot=2;slot<MuseumPlan.Items;slot++){
            int start=vertices.Count;
            Strip(-.84f,.969f,1.68f,1.425f,0,new(172,224,245,20));
            Strip(-.77f,1.74f,.073f,.58f,.29f,new(255,253,222,68));
            Strip(-.652f,1.74f,.021f,.58f,.29f,new(255,253,222,83));
            var offset=MuseumPlan.Display(prototype,slot)-center;
            var rotation=Quaternion.Euler(0,offset.z>0?0:180,0);
            for(int i=start;i<vertices.Count;i++)vertices[i]=offset+rotation*vertices[i];
        }
        sheet.SetVertices(vertices);sheet.SetColors(colors);sheet.SetTriangles(faces,0);
        sheet.UploadMeshData(true);
        return sheet;
    }

    RelicPiece[] Scatter(int seed){
        // Each region gets one of each artefact. Shuffle both the three positions
        // within a region and the five regions for each case, never the sockets.
        Vector2[] floorPlan={
            new(-1.48f,-2.96f),new(.03f,-2.76f),new(1.51f,-3.08f),
            new(-2.27f,-1.54f),new(.80f,-1.42f),new(2.24f,-1.22f),
            new(-1.36f,.07f),new(1.42f,.03f),new(4.15f,.34f),
            new(-3.85f,1.21f),new(-.36f,1.73f),new(2.58f,2.59f),
            new(-2.62f,2.55f),new(3.21f,-4.35f),new(-3.87f,-4.71f)
        };
        var rng=new System.Random(seed);
        void Shuffle<T>(T[] items,int start,int length){
            for(int i=start+length-1;i>start;i--){
                int j=rng.Next(start,i+1);
                (items[i],items[j])=(items[j],items[i]);
            }
        }
        for(int row=0;row<PuzzleCase.Count;row++)Shuffle(floorPlan,row*3,3);
        var parts=new List<RelicPiece>();
        foreach(var station in Cases){
            var positions=new Vector3[PuzzleCase.Count];
            for(int j=0;j<positions.Length;j++){
                var p=floorPlan[3*j+station.Id];
                positions[j]=new(p.x,0,p.y);
            }
            Shuffle(positions,0,positions.Length);
            station.Scatter(root,positions,rng);
            parts.AddRange(station.Parts);
        }
        foreach(var p in parts){
            float footprint=Mathf.Clamp(p.Radius*2.26f,.73f,1.58f);
            var t=Plane("조각 그림자",new(p.Home.x,.005f,p.Home.z),footprint,footprint*.90f,shadow,0);
            t.Rotate(90,0,0);
            p.Contact=t.gameObject;
        }
        return parts.ToArray();
    }

    void Architecture()
    {
        Block("Limestone",new(0,-.1f,0),new(14,.2f,13),floor);
        Solid("Floor",new(0,-.1f,0),new(14,.2f,13));
        Solid("North",new(0,2.8f,6.38f),new(14,5.6f,.20f));

        Solid("East",new(6.87f,2.8f,0),new(.25f,5.6f,13));
        Solid("West",new(-6.87f,2.8f,0),new(.25f,5.6f,13));
        Solid("Roof",new(0,5.66f,0),new(14,.2f,13));
        Block("Roof",new(0,5.66f,0),new(14,.2f,13),stone,null,false);
        Block("Oak backing",new(0,2.8f,6.31f),new(14,5.6f,.15f),bronze);
        for (int i=-34;i<=34;i++)
            Block("Oak fin",new(i*.20f,2.82f,6.11f),new(.145f,5.64f,.23f),oak);
        Block("Lintel",new(0,2.84f,5.10f),new(11.76f,.25f,2.2f),stone);
        Block("Light trough",new(0,2.721f,4.12f),new(11.64f,.04f,.18f),strip);
        Block("Mural frame",new(0,4.14f,5.84f),new(7.7f,2.35f,.19f),bronze);
        Block("Gold leaf",new(0,4.14f,5.73f),new(7.58f,2.25f,.06f),brass);
        var mural=Mat(0xfff1df,3,"Mural");
        mural.mainTextureScale=new(1,.54f); mural.mainTextureOffset=new(0,.22f);
        Plane("일출",new(0,4.14f,5.68f),7.47f,2.17f,mural,0);
        // Sun enters on the left through a real shadow-casting grid.
        Plane("Garden",new(-7.15f,2.58f,.19f),13.30f,7.5f,Mat(0xfff7e7,3,"Garden"),-90);
        Block("Sill",new(-6.88f,.31f,0),new(.28f,.62f,13),stone);
        for(int i=-5;i<=5;i++)
            Block("Mullion",new(-6.86f,2.9f,i*1.24f),new(.17f,5.8f,.082f),bronze);
        for(int i=0;i<3;i++)
            Block("Window bar",new(-6.86f,1.24f+i*1.85f,0),new(.17f,.086f,13),bronze);
        for(int s=-1;s<=1;s+=2){
            float x=s*5.97f;
            Block("Pier",new(x,2.8f,4.89f),new(.78f,5.6f,2.1f),stone);
            Solid("Pier",new(x,2.8f,4.89f),new(.78f,5.6f,2.1f));
            Block("Pier base",new(x,.17f,4.88f),new(.84f,.34f,2.2f),bronze);
            Block("Header",new(x,4.48f,3.74f),new(.65f,2.19f,.05f),deep);
            Text("01",new(x,3.91f,3.70f),.31f,0xffe6aa);
            for(int i=0;i<6;i++)
                Block("Joint",new(x,.96f+i*.76f,3.832f),new(.78f,.012f,.014f),floor);
            Fracture(x,3.822f,s);
        }
        Block("East wall",new(6.95f,2.8f,0),new(.30f,5.6f,13),stone);
        Block("East trim",new(6.74f,.45f,0),new(.14f,.9f,13),oak);
        for(int j=-2;j<=2;j++){
            float z=j*2.32f;
            Block("Track",new(0,5.485f,z),new(13.6f,.12f,.09f),bronze,null,false);
            for(int k=-2;k<=2;k++){
                Cylinder("Downlight",new(k*2.31f,5.37f,z),.14f,.21f,bronze);
                Cylinder("Bulb",new(k*2.31f,5.25f,z),.115f,.025f,strip);
            }
        }
        // Four-metre opening through the south wall into the central lobby.
        Solid("상부 인방",new(0,4.66f,-6.4f),new(14,1.92f,.20f));
        Block("상부 인방",new(0,4.66f,-6.46f),new(14,1.92f,.26f),stone);
        Block("문틀",new(0,3.909f,-6.223f),new(4.89f,.413f,.29f),deep);
        Block("간접등",new(0,3.722f,-6.077f),new(4.278f,.045f,.047f),strip);
        for(int s=-1;s<=1;s+=2){
            var side=new Vector3(s*4.54f,1.85f,-6.46f);
            Solid("회랑 출입구",side,new(4.92f,3.7f,.26f));
            Block("회랑 출입구",side,new(4.92f,3.7f,.26f),stone);
            Block("문틀",new(2.19f*s,1.86f,-6.23f),new(.26f,3.72f,.34f),deep);
            Block("문선",new(2.19f*s,1.86f,-6.051f),new(.051f,3.72f,.026f),brass);
            for(int j=0;j<4;j++)
                Block("Flute",new((2.58f+j*.18f)*s,2.82f,-6.19f),new(.13f,5.51f,.19f),oak);
        }
        Text("중앙 대회랑     1F · 2F",new(0,4.71f,-6.16f),.342f,0x2a5049,180);
        Text("복원실    01",new(6.76f,3.18f,0),.43f,0x205054,90);
        Plane("Exhibition print",new(6.75f,1.96f,0),4.67f,1.43f,mural,90);
        BenchSeat(5.33f,-.54f);
        BenchSeat(-5.36f,.33f);
        for (int i=0;i<3;i++){
            Parcel(4.82f+(i==2?.07f:i*.41f),i==2?.63f:0,-3.92f+(i%2)*.89f,i*12-16);
            Parcel(-5.45f+(i==2?.07f:.42f*i),i==2?.63f:0,2.64f-i%2*.92f,16-i*14);
        }
        Plant(-5.79f,-4.64f);Plant(5.92f,2.52f);
        for (int i=0;i<3;i++){
            float z=-4+i*2.8f;
            Block("Beam",new(-6.49f,2.8f,z),new(.63f,5.6f,.61f),stone);
            Solid("Beam",new(-6.49f,2.8f,z),new(.63f,5.6f,.61f));
        }
    }

    void Case(int i)
    {
        float x=i*2.14f;
        bool middle=Mathf.Abs(i)<2;
        Material backing=middle?Mat(i==-1?0x274475:i==0?0x175653:0x76333a,4):panel;
        Blob(x,4.29f,3.26f,2.5f);
        Block("Plinth foot",new(x,.07f,4.35f),new(1.79f,.14f,1.29f),bronze);
        Block("Plinth",new(x,.495f,4.35f),new(1.86f,.73f,1.4f),middle?backing:bronze);
        Block("Pinstripe",new(x,.875f,4.35f),new(1.89f,.041f,1.41f),brass);
        Block("Linen",new(x,.961f,4.35f),new(1.82f,.145f,1.39f),liner);
        Block("Back",new(x,1.78f,5.05f),new(1.9f,1.92f,.12f),backing);
        for(int s=-1;s<=1;s+=2){
            Block("Frame",new(x+s*.926f,1.795f,4.34f),new(.054f,1.83f,1.48f),bronze);
            Block("Inlay",new(x+s*.926f,1.795f,3.591f),new(.018f,1.77f,.02f),brass);
        }
        Block("Crown",new(x,2.605f,4.34f),new(1.9f,.16f,1.48f),bronze);
        Block("Cove",new(x,2.521f,4.31f),new(1.81f,.024f,1.39f),panel);
        var l=Block("Recessed strip",new(x,2.491f,4.17f),new(1.60f,.041f,.32f),strip,root,false);
        if(middle){BuildPuzzle(i+1,x,l.gameObject,backing);return;}
        int variant=i==-2?2:3;
        string title=new[]{"청화백자","금관","청자 주전자","삼층석탑"}[variant];
        flankModel[variant-2]=GalleryTreasures.Exhibit(root,new(x,1.034f,4.32f),variant);
        flankShell[variant-2]=Solid(title,new(x,1.3f,4.35f),new(1.92f,2.6f,1.40f));
        Plane("Anti-reflective glass",new(x,1.78f,3.645f),1.79f,1.5f,glass,0);
        for(int s=0;s<2;s++)
            Plane("Glint",new(x-.69f+s*.1f,2.17f,3.639f),s==0?.06f:.021f,.52f,reflection,0).Rotate(0,0,-26);
        Point(new(x,2.30f,3.92f),1.64f,1.80f);
        Block("Caption",new(x,.565f,3.628f),new(1.09f,.267f,.042f),deep);
        Text(title,new(x,.57f,3.596f),.132f,0xffe3ac);
    }

    void BuildPuzzle(int id,float x,GameObject lampObject,Material backing)
    {
        string title=PuzzleCase.Names[id];
        // The shell blocks loose objects, never the separate precision puzzle ray.
        var shell=Solid(title+" 전시대",new(x,1.3f,4.35f),new(1.92f,2.6f,1.40f));
        var pin=Empty(title+" 복원 위치",new(x,1.065f,4.273f));
        Cylinder("회전 받침",pin.position-Vector3.up*.017f,.552f,.029f,brass);
        Cylinder("받침 융",pin.position-Vector3.up*.007f,.541f,.013f,backing);
        Block("명판 테두리",new(x,.62f,3.623f),new(1.50f,.334f,.06f),brass);
        Block("명판",new(x,.62f,3.59f),new(1.472f,.306f,.025f),backing);
        Text(title,new(x-.18f,.624f,3.567f),.145f,0xffefd1);
        var count=Text("",new(x+.485f,.62f,3.565f),.09f,0xffdc8f);
        var marks=new GameObject[5];
        for(int j=0;j<5;j++){
            var p=new Vector3(x+(j-2)*.22f,.309f,3.635f);
            Block("파편 칸",p,new(.106f,.106f,.035f),bronze).Rotate(0,0,45);
            Block("금 테두리",p-new Vector3(0,0,.019f),new(.083f,.083f,.008f),brass).Rotate(0,0,45);
            Block("빈칸",p-new Vector3(0,0,.027f),new(.068f,.068f,.009f),deep).Rotate(0,0,45);
            var mark=Block("끼운 조각",p-new Vector3(0,0,.036f),new(.075f,.075f,.009f),lamp,root,false);
            mark.Rotate(0,0,45);marks[j]=mark.gameObject;
        }
        // A small stamped emblem identifies an empty display from across the hall.
        var seal=Empty("전시실 표식",new(x,1.78f,4.96f));
        for(int k=0;k<36;k++){
            float angle=k*Mathf.PI/18;
            Block("둥근 금박",new(Mathf.Sin(angle)*.494f,Mathf.Cos(angle)*.494f,0),
                new(.069f,.013f,.009f),brass,seal,false).Rotate(0,0,-k*10);
        }
        if(id==2){
            for(int s=-1;s<=1;s++){
                float top=s==0?.259f:.151f;
                Block("세움 장식",new(s*.184f,0,0),new(.034f,top+.28f,.012f),lamp,seal,false);
                for(int d=-1;d<=1;d+=2)
                    Block("관가지",new(s*.184f+d*.036f,top*.74f,0),new(.03f,.128f,.013f),lamp,seal,false).Rotate(0,0,d*-36);
            }
            Block("관테",new(0,-.221f,0),new(.45f,.08f,.014f),lamp,seal,false);
        }else{
            Vector2[] profile=id==0?new Vector2[]{new(.132f,-.266f),new(.239f,-.17f),new(.29f,-.017f),new(.261f,.11f),new(.135f,.227f),new(.135f,.275f)}
                :new Vector2[]{new(.124f,-.30f),new(.116f,-.216f),new(.232f,.036f),new(.24f,.122f),new(.186f,.198f),new(.069f,.248f),new(.069f,.311f)};
            for(int side=-1;side<=1;side+=2){
                Vector3 V(Vector2 a)=>new(a.x*side,a.y,0);
                for(int j=1;j<profile.Length;j++)Rod(V(profile[j-1]),V(profile[j]),.017f,lamp,seal);
            }
            foreach(int j in new[]{0,profile.Length-1})
                Block("굽",new(0,profile[j].y,0),new(profile[j].x*2+.048f,.038f,.016f),lamp,seal,false);
        }
        var pane=Plane("보호 유리",new(x,1.78f,3.645f),1.79f,1.5f,glass,0);
        for(int j=0;j<2;j++){
            var glint=Plane("Glint",new(x-.69f+j*.1f,2.17f,3.639f),j==0?.06f:.021f,.52f,reflection,0);
            glint.Rotate(0,0,-26);glint.SetParent(pane,true);
        }
        Cases[id]=new PuzzleCase(id,pin,shell,marks,count,pane.gameObject,seal.gameObject,lampObject,
            Point(new(x,2.31f,3.81f),.58f,1.90f),guides);
    }

    void Fracture(float x,float z,int s)
    {
        float prev=0;
        for(int i=0;i<12;i++){
            float next=Mathf.Sin(i*4.13f)*.14f*s;
            var a=new Vector3(x+prev,3.44f-i*.25f,z);
            var b=new Vector3(x+next,3.19f-i*.25f,z);
            Rod(a,b,.015f,bronze,damage);
            if(i%3==1)Rod(a,a+new Vector3(s*.23f,-.19f,0),.009f,bronze,damage);
            prev=next;
        }
    }
    void Parcel(float x,float y,float z,float angle)
    {
        var box=Empty("포장 상자",new(x,y,z));
        Block("Cardboard",new(0,.315f,0),new(.82f,.63f,.765f),paper,box);
        Block("Seal",new(0,.315f,0),new(.123f,.641f,.773f),tape,box);
        Block("Address",new(.237f,.392f,-.391f),new(.207f,.139f,.008f),liner,box);
        for(int i=0;i<8;i++)Block("Barcode",new(.161f+.021f*i,.364f,-.397f),new(i%2==0?.009f:.015f,.05f,.004f),bronze,box);
        box.localRotation=Quaternion.Euler(0,angle,0);
        var col=box.gameObject.AddComponent<BoxCollider>();
        col.size=new(.82f,.63f,.77f);col.center=Vector3.up*.315f;
        if(y==0)Blob(x,z,1.5f,1.38f);
    }
    void BenchSeat(float x,float z)
    {
        Blob(x,z,1.63f,2.81f);
        Solid("Seat",new(x,.277f,z),new(.83f,.55f,2.1f));
        Block("Bench",new(x,.313f,z),new(.8f,.113f,2.07f),oak);
        Block("Cushion",new(x,.466f,z),new(.85f,.193f,2.11f),jade);
        for(int i=-1;i<=1;i+=2)Block("Support",new(x,.15f,z+i*.84f),new(.63f,.3f,.119f),bronze);
    }
    void Plant(float x,float z)
    {
        Blob(x,z,1.62f,1.61f);
        Cylinder("Planter",new(x,.313f,z),.355f,.626f,stone);
        Cylinder("Rim",new(x,.603f,z),.384f,.084f,brass);
        Cylinder("Soil",new(x,.652f,z),.349f,.019f,bronze);
        Solid("Pot",new(x,.35f,z),new(.66f,.7f,.66f));
        for(int i=0;i<19;i++){
            float a=i*2.4f,f=i*.031f;
            var tip=new Vector3(x+Mathf.Cos(a)*f,1.94f-f*1.69f,z+Mathf.Sin(a)*f);
            var basePoint=new Vector3(x,.63f,z);
            var leaf=Shape("Leaf",PrimitiveType.Sphere,(tip+basePoint)/2,
                new(.145f,(tip-basePoint).magnitude,.068f),i%3==0?jade:deep);
            leaf.rotation=Quaternion.FromToRotation(Vector3.up,tip-basePoint);
        }
    }

    public void Reopen(){
        damage.gameObject.SetActive(false);
        sun.intensity=1.23f;
        RenderSettings.ambientLight=new Color(.85f,.83f,.78f);
        lamp.color=Color.white;
    }

    Light Point(Vector3 pos,float intensity,float range)
    {
        var light=Empty("Warm pool",pos).gameObject.AddComponent<Light>();
        light.type=LightType.Point;
        light.intensity=intensity;light.range=range;
        light.color=new Color(1,.818f,.57f);
        return light;
    }
    void Blob(float x,float z,float w,float h) =>
        Plane("Contact shadow",new(x,.003f,z),w,h,shadow,0).Rotate(90,0,0);

    T Own<T>(T o) where T:Object {owned.Add(o);return o;}
    static Color32 RGB(int hex,float a=1) => new((byte)(hex>>16),(byte)(hex>>8),(byte)hex,(byte)(a*255));
    Material Mat(int color,int finish=0,string texture=null){
        var m=Own(new Material(surface));
        m.color=RGB(color);m.SetFloat("_Finish",finish);
        if(texture!=null)m.mainTexture=Resources.Load<Texture2D>("Art/"+texture);
        return m;
    }
    Material Tint(int color,float a){var m=Own(new Material(alpha));m.color=RGB(color,a);return m;}
    Transform Empty(string name,Vector3 p,Transform parent=null)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent?parent:root,false);t.localPosition=p;return t;
    }
    Transform Solid(string name,Vector3 p,Vector3 size)
    {
        var t=Empty(name,p);
        t.gameObject.AddComponent<BoxCollider>().size=size;
        return t;
    }
    Transform Shape(string name,PrimitiveType kind,Vector3 p,Vector3 size,Material mat,Transform parent=null,bool casts=true)
    {
        var obj=GameObject.CreatePrimitive(kind);obj.name=name;
        obj.GetComponent<Collider>().enabled=false;
        var t=obj.transform;t.SetParent(parent?parent:root,false);t.localPosition=p;t.localScale=size;
        var r=obj.GetComponent<MeshRenderer>();r.sharedMaterial=mat;
        if(!casts||mat.shader==alpha)r.shadowCastingMode=ShadowCastingMode.Off;
        if(!parent && casts && mat.shader!=alpha){
            if(!staticParts.TryGetValue(mat,out var list))staticParts.Add(mat,list=new List<MeshFilter>());
            list.Add(obj.GetComponent<MeshFilter>());
        }
        return t;
    }
    Transform Plane(string name,Vector3 p,float w,float h,Material mat,float yaw)
    {
        var t=Shape(name,PrimitiveType.Quad,p,new(w,h,1),mat,null,false);
        t.rotation=Quaternion.Euler(0,yaw,0);return t;
    }
    Transform Block(string name,Vector3 p,Vector3 size,Material mat,Transform parent=null,bool casts=true)
        => Shape(name,PrimitiveType.Cube,p,size,mat,parent,casts);
    Transform Cylinder(string name,Vector3 p,float radius,float height,Material mat)
        => Shape(name,PrimitiveType.Cylinder,p,new(radius*2,height/2,radius*2),mat);
    void Rod(Vector3 a,Vector3 b,float r,Material m,Transform parent=null){
        var t=Shape("Rod",PrimitiveType.Cylinder,(a+b)/2,new(2*r,(b-a).magnitude/2,2*r),m,parent);
        t.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
    }
    TextMesh Text(string value,Vector3 p,float h,int color,float yaw=0)
    {
        var t=Empty(value,p);
        t.rotation=Quaternion.Euler(0,yaw,0);
        var text=t.gameObject.AddComponent<TextMesh>();
        text.font=MuseumGame.InterfaceFont;
        text.GetComponent<MeshRenderer>().sharedMaterial=fontMat;
        text.fontSize=64;text.characterSize=h/6.4f;
        text.fontStyle=FontStyle.Bold;text.anchor=TextAnchor.MiddleCenter;
        text.color=RGB(color);text.text=value;
        return text;
    }
    void OnFontRebuilt(Font f){if(f==MuseumGame.InterfaceFont && fontMat)fontMat.mainTexture=f.material.mainTexture;}
    void BatchScenery(){
        foreach(var pair in staticParts){
            var parts=pair.Value;
            if(parts.Count<3)continue;
            var batch=new CombineInstance[parts.Count];
            for(int j=0;j<parts.Count;j++){
                batch[j].mesh=parts[j].sharedMesh;batch[j].transform=parts[j].transform.localToWorldMatrix;
                parts[j].gameObject.SetActive(false);
                Object.Destroy(parts[j].gameObject);
            }
            var joined=Own(new Mesh { name="Gallery fittings",indexFormat=IndexFormat.UInt32 });
            joined.CombineMeshes(batch,true,true);
            var t=Empty("Architectural details",default);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=joined;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
        staticParts.Clear();
    }
    public void Dispose(){
        campus?.Dispose();
        Font.textureRebuilt-=OnFontRebuilt;
        foreach(var asset in owned)if(asset)Object.Destroy(asset);
    }
}
