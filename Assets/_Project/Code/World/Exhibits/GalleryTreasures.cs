using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Profiles are measured from the bottom of each piece, in metres (height, radius).
// All ornament is baked into the same mesh as its host to keep the cases inexpensive.
public static class GalleryTreasures
{
    const int Jade = 0x78b89d, Inlay = 0xe1e1b9, Gold = 0xe8a343, LightGold = 0xffdb7a,
        White = 0xfff8e9, Indigo = 0x245491, Blue = 0x537ab0, Dark = 0x304d48,
        Patina = 0x277e6b, Clay = 0xb38f64, Crane = -1;
    const float Tau = PI * 2;
    static readonly Dictionary<int, Material> glazes = new();

    static Material Glaze(int key)
    {
        if (glazes.TryGetValue(key, out var mat) && mat) return mat;
        var basis = Resources.Load<Material>("MuseumBase");
        mat = basis ? new Material(basis) : new Material(Shader.Find("Standard"));
        mat.name = key == Crane ? "Cloud and crane glaze" : $"Gallery {key:X6}";
        int rgb = key;
        if (key == Crane)
        {
            mat.mainTexture = Resources.Load<Texture2D>("Art/Celadon");
            rgb = mat.mainTexture ? 0xffffff : Jade;
        }
        mat.color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        mat.SetFloat("_Glossiness", key == Clay ? .22f : .57f);
        if (key == Gold || key == LightGold) mat.SetFloat("_Metallic", .33f);
        return glazes[key] = mat;
    }

    public static RelicPiece Piece(Transform parent, int order, Vector3 position)
    {
        var baked=Application.isPlaying ? Resources.Load<GameObject>("Collection/Celadon"+order) : null;
        if(baked){
            var part=Object.Instantiate(baked,position,Quaternion.identity,parent).GetComponent<RelicPiece>();
            part.Configure(order);
            return part;
        }
        var m = new Form();
        var hull = new Form();
        switch (order)
        {
            case 0:
                m.Turn(Clay, new(0,0), new(0,.128f), new(.008f,.133f), new(.016f,.133f));
                m.Turn(Jade, new(.016f,.133f), new(.03f,.128f), new(.047f,.118f),
                    new(.06f,.12f), new(.075f,.148f));
                m.Turn(Crane, new(.068f,.132f), new(.09f,.18f), new(.134f,.228f),
                    new(.19f,.271f), new(.253f,.302f), new(.308f,.315f), new(.346f,.314f),
                    new(.39f,.302f), new(.43f,.272f), new(.46f,.226f), new(.487f,.159f), new(.50f,.117f));
                m.Bead(Inlay,.054f,.123f,.005f);
                m.Turn(Clay, new(.5f,.117f),new(.5f,.1f),new(.46f,.1f));
                m.Turn(Dark, new(.46f,.1f),new(.46f,0));
                hull.Hull((0,.13f),(.18f,.27f),(.31f,.315f),(.407f,.293f),(.5f,.117f));
                break;
            case 1:
                m.Turn(Jade, new(0,.117f), new(.025f,.091f), new(.052f,.077f),
                    new(.105f,.074f), new(.16f,.08f), new(.193f,.101f),
                    new(.218f,.132f), new(.233f,.139f), new(.24f,.133f), new(.24f,.12f),
                    new(.228f,.117f), new(.174f,.067f), new(.112f,.059f), new(0,.068f));
                m.Turn(Clay,new(0,.068f),new(0,.117f));
                m.Bead(Inlay,.015f,.104f,.004f);
                m.Bead(Inlay,.188f,.098f,.004f);
                m.Bead(Inlay,.231f,.137f,.005f);
                hull.Hull((0,.117f),(.24f,.139f));
                break;
            case 2:
                m.Turn(Jade, new(0,0), new(0,.142f), new(.009f,.146f), new(.021f,.14f),
                    new(.053f,.108f),new(.076f,.061f),new(.083f,.029f),new(.095f,.021f),
                    new(.107f,.033f),new(.127f,.035f),new(.145f,.02f),new(.15f,0));
                m.Bead(Inlay,.012f,.144f,.004f);
                m.Bead(Inlay,.088f,.027f,.004f);
                for (int i=0; i<12; ++i)
                {
                    float a=i*Tau/12;
                    m.Tube(Inlay,.003f, Polar(a-.185f,.137f,.025f), Polar(a-.15f,.115f,.049f),
                        Polar(a,.08f,.069f), Polar(a+.15f,.115f,.049f), Polar(a+.185f,.137f,.025f));
                }
                hull.Hull((0,.146f),(.064f,.102f),(.15f,.024f));
                break;
            default: throw new System.ArgumentOutOfRangeException(nameof(order));
        }
        var obj = m.Finish(parent,position,new[] { "Celadon • Body", "Celadon • Neck", "Celadon • Lid" }[order]);
        var col = obj.gameObject.AddComponent<MeshCollider>();
        col.sharedMesh = hull.Mesh("Convex ceramic shell");
        col.convex = true;
        var piece = obj.gameObject.AddComponent<RelicPiece>();
        piece.Configure(order);
        return piece;
    }

    public static Transform Exhibit(Transform parent, Vector3 position, int variant)
    {
        var baked=Application.isPlaying ? Resources.Load<GameObject>("Collection/Exhibit"+variant) : null;
        if(baked)return Object.Instantiate(baked,position,Quaternion.identity,parent).transform;
        var m = new Form();
        switch (variant)
        {
            case 0: MoonJar(m); break;
            case 1: Crown(m); break;
            case 2: Ewer(m); break;
            case 3: Pagoda(m); break;
            default: throw new System.ArgumentOutOfRangeException(nameof(variant));
        }
        return m.Finish(parent,position,new[] {"Plum blossom moon jar","Golden tree crown","Lotus ewer","Three-tier pagoda"}[variant]);
    }

    static Vector3 Polar(float angle, float radius, float height)
        => new(Sin(angle)*radius, height, -Cos(angle)*radius);

    static void MoonJar(Form m)
    {
        Vector2[] porcelain = {
            new(0,0),new(0,.183f),new(.045f,.19f),new(.075f,.226f),
            new(.136f,.309f),new(.211f,.376f),new(.302f,.426f),new(.403f,.461f),
            new(.506f,.472f),new(.606f,.461f),new(.708f,.426f),new(.801f,.363f),
            new(.868f,.275f),new(.901f,.201f),new(.915f,.171f),new(.946f,.169f),
            new(.964f,.185f),new(.976f,.18f),new(.976f,.154f),new(.948f,.15f),new(.855f,.15f)};
        m.Turn(White,porcelain);
        m.Turn(0x98837a,new(.855f,.15f),new(.855f,0));
        m.Bead(Indigo,.951f,.175f,.005f);
        m.Bead(Blue,.053f,.201f,.006f);

        // Sample the first (outside) surface to follow the curvature of the jar.
        Vector3 Paint(float a,float y, float bias = 0)
        {
            int k=1;
            while (k<porcelain.Length-1 && porcelain[k].x<y) k++;
            Vector2 lower=porcelain[k-1], upper=porcelain[k];
            return Polar(a,Lerp(lower.y,upper.y,InverseLerp(lower.x,upper.x,y)) + bias,y);
        }
        for (int branch=0; branch<3; ++branch)
        {
            float t=branch*Tau/3;
            var branchPath = new Vector3[22];
            for (int j=0;j<branchPath.Length;j++)
            {
                float f=j/21f;
                branchPath[j]=Paint(t-.9f+1.76f*f,.275f+.38f*f+.023f*Sin(f*16));
            }
            m.Tube(Indigo,.012f,branchPath);
            for (int j=0;j<6;j++)
            {
                float a=t-.78f+j*.292f, y=.30f+j*.065f;
                int s=j%2==0 ? 1 : -1;
                float end=y+.142f*s;
                m.Tube(Indigo,.008f,Paint(a,y+.022f*Sin((j+.5f)*2.66f)),
                    Paint(a+.02f,y+.078f*s),Paint(a+.13f,end));
                m.Oval(Blue,Paint(a-.039f,y+.086f*s,.002f),new(.05f,.019f,.009f),-a*Rad2Deg,-s*32);
                m.Oval(Indigo,Paint(a+.14f,y+.069f*s,.002f),new(.051f,.016f,.009f),-a*Rad2Deg,s*9);
                for (int p=0; p<5; p++)
                {
                    float phi=p*Tau/5+.37f*j, b=a+.13f+Cos(phi)*.076f;
                    m.Oval(p%2==0 ? Indigo : Blue,Paint(b,end+.031f*Sin(phi),.004f),
                        new(.035f,.023f,.016f),-b*Rad2Deg,phi*Rad2Deg);
                }
                m.Oval(Inlay,Paint(a+.13f,end,.015f),new(.018f,.018f,.012f));
            }
        }
    }

    static void Crown(Form m)
    {
        // Dark recessed museum mount keeps the gold pendants suspended.
        m.Turn(Dark,new(0,0),new(0,.24f),new(.024f,.24f),new(.036f,.19f),
            new(.042f,.095f),new(.283f,.095f),new(.295f,.299f),new(.319f,.299f),new(.319f,0));
        m.Turn(Gold,new(.261f,.321f),new(.261f,.34f),new(.401f,.341f),
            new(.401f,.32f),new(.261f,.321f));
        m.Bead(LightGold,.27f,.341f,.011f);
        m.Bead(LightGold,.394f,.341f,.011f);
        for (int n=0;n<24;n++)
        {
            float a=n*Tau/24;
            m.Oval(n%3==0 ? Patina : LightGold,Polar(a,.346f,.335f),new(.028f,.035f,.014f),-a*Rad2Deg,45);
            if (n%4==2 || n%4==1)
            {
                float low=n%4==1 ? .1f : .155f;
                m.Tube(Gold,.006f,Polar(a,.355f,.312f),Polar(a,.365f,low));
                m.Oval(LightGold,Polar(a,.362f,.214f),new(.023f,.026f,.01f),-a*Rad2Deg);
                m.Oval(Patina,Polar(a,.365f,low),new(.023f,.036f,.016f),-a*Rad2Deg,22);
            }
        }
        // Branching tree-shaped uprights and two smaller antler ornaments.
        for (int n=-2;n<=2;++n)
        {
            float a=n*1.14f, angle=-a*Rad2Deg;
            int rows = Abs(n)==2 ? 2 : 3;
            float top = .558f+rows*.166f-.065f*Abs(n);
            Vector3 P(float x, float y, float depth=0) => Polar(a,.332f+.075f*(y-.4f)+depth,y)+Polar(a+PI*.5f,x,0);
            m.Tube(Gold,.027f,P(0,.38f),P(0,top));
            m.Oval(LightGold,P(0,top),new(.049f,.059f,.018f),angle,45);
            for (int j=0;j<rows;j++)
            {
                float y=.475f+j*.166f-.022f*j*Abs(n);
                float w=.142f-.019f*j;
                m.Oval(LightGold,P(0,y,.028f),new(.032f,.032f,.009f),angle);
                foreach (int s in new[]{-1,1})
                {
                    m.Tube(Gold,.022f,P(0,y),P(s*w,y+.014f),P(s*w,y+.113f));
                    m.Oval(LightGold,P(s*w,y+.11f),new(.036f,.049f,.015f),angle,45);
                    m.Oval(j%2==0 ? Patina : LightGold,P(s*w,y+.025f,.023f),
                        new(.019f,.032f,.012f),angle,s*28);
                }
            }
        }
    }

    static void Ewer(Form m)
    {
        m.Turn(Jade,new(0,0),new(0,.145f),new(.034f,.148f),new(.066f,.119f),
            new(.09f,.146f),new(.135f,.198f),new(.208f,.246f),new(.29f,.274f),
            new(.38f,.28f),new(.46f,.264f),new(.553f,.212f),new(.645f,.136f),
            new(.696f,.095f),new(.75f,.074f),new(.84f,.067f),new(.91f,.077f),
            new(.953f,.116f),new(.972f,.113f),new(.977f,.078f),new(.99f,.03f),
            new(1.015f,.047f),new(1.04f,.032f),new(1.05f,0));
        m.Bead(Inlay,.035f,.146f,.006f);
        m.Bead(Inlay,.964f,.117f,.006f);
        m.Bead(Inlay,.55f,.215f,.005f);
        m.Bead(Inlay,.747f,.077f,.005f);
        for (int i=0; i<14;i++)
        {
            float a=i*Tau/14;
            m.Tube(Inlay,.005f,Polar(a,.147f,.092f),Polar(a-.158f,.247f,.208f),
                Polar(a-.205f,.277f,.298f), Polar(a-.164f,.282f,.372f),Polar(a,.252f,.49f),
                Polar(a+.164f,.282f,.372f),Polar(a+.205f,.277f,.298f),Polar(a+.158f,.247f,.208f),
                Polar(a,.147f,.092f));
            m.Tube(Inlay,.006f, Polar(a,.249f,.211f),Polar(a,.278f,.30f),Polar(a,.282f,.38f));
        }
        m.Tube(Jade,.035f,new(.194f,.47f,0),new(.31f,.456f,0),new(.408f,.56f,0),
            new(.444f,.722f,0),new(.427f,.831f,0),new(.362f,.883f,0),
            new(.266f,.872f,0),new(.169f,.789f,0),new(.049f,.786f,0));
        m.Oval(Jade,new(.29f,.9f,0),new(.028f,.055f,.024f));
        m.Tube(Jade,new[]{.093f,.079f,.052f,.04f,.041f,.055f},
            new(-.185f,.372f,0),new(-.318f,.46f,0),new(-.38f,.582f,0),
            new(-.394f,.697f,0),new(-.432f,.782f,0),new(-.48f,.811f,0));
        m.Oval(Dark,new(-.481f,.812f,0),new(.008f,.042f,.043f),0,-31);
    }

    static void Pagoda(Form m)
    {
        const int sand=0xdecab0, tile=0x475e62, edge=0x85908a;
        m.Block(sand,0,.072f,.827f);
        m.Block(edge,.072f,.025f,.765f);
        m.Block(sand,.097f,.092f,.692f);
        m.Block(sand,.189f,.041f,.762f);
        for(int level=0;level<3;level++)
        {
            float y=.23f+.235f*level, w=.418f-level*.073f;
            m.Block(edge,y,.023f,w*1.15f);
            m.Block(sand,y+.023f,.114f,w);
            for(int n=0;n<4;n++)
            {
                Vector3 dir=Polar(n*PI*.5f,1,0), right=Vector3.Cross(dir,Vector3.up);
                for(int i=-1;i<=1;i++)
                {
                    Vector3 p=dir*w*.49f+right*w*.434f*i;
                    m.Tube(0xb29778,.016f,p+Vector3.up*(y+.016f),p+Vector3.up*(y+.144f));
                }
                // Eaves turn upward towards the four lifted corners.
                for(int k=0;k<10;k++)
                {
                    Vector3 Roof(int index,float f)
                    {
                        float x=index*.2f-1;
                        return (dir+right*x)*w*Lerp(.914f,.389f,f)
                            +Vector3.up*(y+.15f+.076f*f*f+.046f*x*x*(1-f));
                    }
                    for(int j=0;j<3;j++)
                    {
                        float f=j/3f;
                        m.Quad(tile,Roof(k,f),Roof(k, f+1f/3),Roof(k+1,f+1f/3),Roof(k+1,f));
                    }
                    m.Quad(edge,Roof(k,0)-Vector3.up*.027f,Roof(k,0),Roof(k+1,0),Roof(k+1,0)-Vector3.up*.027f);
                    if (k%2==0) m.Tube(edge,.007f,Roof(k,0),Roof(k,.5f),Roof(k,1));
                }
            }
            m.Block(tile,y+.123f,.027f,w*1.46f);
            m.Block(edge,y+.217f,.018f,w*.798f);
        }
        m.Turn(Gold,new(.935f,0),new(.935f,.079f),new(.96f,.074f),new(.98f,.035f),
            new(1.016f,.058f),new(1.057f,.033f),new(1.065f,.022f),new(1.142f,0));
    }

    sealed class Form
    {
        readonly List<Vector3> vertices = new();
        readonly List<Vector2> uv = new();
        readonly Dictionary<int,List<int>> groups = new();
        readonly List<(int,int)> seams = new();

        List<int> Indices(int key)
        {
            if (!groups.TryGetValue(key,out var tris)) groups.Add(key,tris=new List<int>());
            return tris;
        }
        void Add(Vector3 v,float u=0,float t=0)
        {
            vertices.Add(v);
            uv.Add(new Vector2(u,t));
        }
        void Strip(int key, int count)
        {
            var indices=Indices(key);
            int start=vertices.Count-2*(count+1);
            for (int i=start; i<start+count;i++)
            {
                int b=i+count+1;
                indices.Add(i); indices.Add(b); indices.Add(i+1);
                indices.Add(i+1); indices.Add(b); indices.Add(b+1);
            }
        }
        public void Quad(int key,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            Add(a);Add(d);Add(b);Add(c);
            Strip(key,1);
        }
        public void Block(int key,float h,float height,float width)
        {
            for(int i=0;i<4;i++)
            {
                var a=Polar(PI*.5f*(i-.5f),width*.707107f,h);
                var b=Polar(PI*.5f*(i+.5f),width*.707107f,h);
                var up=Vector3.up*height;
                Quad(key,a,a+up,b+up,b);
            }
            float r=width*.5f,top=h+height;
            Quad(key,new(-r,top,-r),new(-r,top,r),new(r,top,r),new(r,top,-r));
            Quad(key,new(-r,h,r),new(-r,h,-r),new(r,h,-r),new(r,h,r));
        }
        public void Hull(params (float h,float r)[] points)
        {
            var outline = new Vector2[points.Length+2];
            for(int i=0;i<points.Length;i++) outline[i+1]=new(points[i].h,points[i].r);
            outline[^1]=new(points[^1].h,0);
            Revolve(0,14,outline);
        }
        public void Turn(int key,params Vector2[] p) => Revolve(key,40,p);
        void Revolve(int key,int sides,Vector2[] p)
        {
            for(int j=0;j<p.Length;j++)
            {
                seams.Add((vertices.Count,vertices.Count+sides));
                float v=InverseLerp(p[0].x,p[^1].x,p[j].x);
                for(int i=0;i<=sides;i++)
                {
                    float u=(float)i/sides;
                    // One 2:1 illustrated panel per half-turn. Front and back both show a whole crane.
                    Add(Polar((u-.5f)*Tau,p[j].y,p[j].x),key==Crane ? u*2-.5f : u,v);
                }
                if(j>0) Strip(key,sides);
            }
        }
        public void Bead(int key,float h,float radius,float thickness)
        {
            var p = new Vector2[9];
            for(int i=0;i<=8;i++) p[i]=new(h+Sin(i*Tau/8)*thickness,radius+Cos(i*Tau/8)*thickness);
            Turn(key,p);
        }
        public void Oval(int key, Vector3 center,Vector3 size,float yaw=0,float roll=0)
        {
            var rot=Quaternion.Euler(0,yaw,roll);
            for(int j=0;j<=6;j++)
            {
                float angle=(j-3)*PI/6;
                seams.Add((vertices.Count,vertices.Count+10));
                for(int i=0;i<=10;i++)
                    Add(center+rot*Vector3.Scale(Polar(i*Tau/10,Cos(angle),Sin(angle)),size));
                if(j>0) Strip(key,10);
            }
        }
        public void Tube(int key,float r,params Vector3[] path)
        {
            var radii=new float[path.Length];
            for(int i=0;i<radii.Length;i++) radii[i]=r;
            Tube(key,radii,path);
        }
        public void Tube(int key,float[] radii,params Vector3[] path)
        {
            Vector3 u = Vector3.forward;
            for(int j=0;j<path.Length;j++)
            {
                var t=(path[Min(j+1,path.Length-1)]-path[Max(0,j-1)]).normalized;
                u=Vector3.ProjectOnPlane(u,t);
                if(u.sqrMagnitude<.001f)
                    u=Vector3.Cross(t,Abs(t.y)>.9f ? Vector3.right : Vector3.up);
                u.Normalize();
                var v=Vector3.Cross(u,t);
                seams.Add((vertices.Count,vertices.Count+8));
                for (int i=0;i<=8;i++)
                    Add(path[j]+(u*Cos(i*Tau/8)+v*Sin(i*Tau/8))*radii[j]);
                if(j>0) Strip(key,8);
            }
        }
        public Mesh Mesh(string name)
        {
            var result=new Mesh { name=name, subMeshCount=groups.Count };
            result.SetVertices(vertices);
            result.SetUVs(0,uv);
            int index=0;
            foreach(var indices in groups.Values) result.SetTriangles(indices,index++);
            result.RecalculateNormals();
            var normals=result.normals;
            foreach(var (a,b) in seams) normals[a]=normals[b]=(normals[a]+normals[b]).normalized;
            result.normals=normals;
            return result;
        }
        public Transform Finish(Transform parent,Vector3 position,string name)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(parent,false);
            obj.transform.position=position;
            obj.AddComponent<MeshFilter>().sharedMesh=Mesh(name);
            var materials=new List<Material>();
            foreach(int key in groups.Keys) materials.Add(Glaze(key));
            obj.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
            return obj.transform;
        }
    }
}
