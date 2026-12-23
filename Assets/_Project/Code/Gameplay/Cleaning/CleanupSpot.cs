using System.Collections.Generic;
using UnityEngine;

public enum MuseumTool { Broom, Cloth }

public sealed class CleanupSpot : MonoBehaviour
{
    public int RoomId { get; private set; }
    public MuseumTool RequiredTool { get; private set; }
    public bool Finished => Progress >= 1f;
    public string Label => RequiredTool == MuseumTool.Broom ? "바닥 잔해" : "진열장 얼룩";
    public float Progress { get; private set; }

    // One mesh per patch, with each chip or stain occupying its own vertex range.
    // A single collider remains stable while the visible pieces sweep away.
    private struct Fragment
    {
        public int first, end;
        public Vector3 pivot;
        public float start;
        public bool sparkle, flat;
    }

    private readonly List<Fragment> fragments = new();
    private readonly List<Vector3> points = new();
    private List<Vector2> uv = new();
    private System.Random random;
    private Mesh mesh;
    private Vector3[] animated;
    private BoxCollider target;
    private float finishTime, lastStroke;
    private OceanWash wash;
    private Transform oceanSurface;
    private bool Floor => RequiredTool == MuseumTool.Broom;
    private static Material rubble, stains;
    private const int BaseColors = 12;
    private int TrimColor => RoomId > 1 ? BaseColors + MuseumPlan.Theme(RoomId) : 7;

    public static CleanupSpot Create(Transform parent, MuseumTool tool, Vector3 worldPosition, int seed)
    {
        var obj = new GameObject(tool == MuseumTool.Broom ? "Broken ceramics & plaster" : "Dusty handprints");
        obj.transform.SetParent(parent, false);
        obj.transform.position = worldPosition;
        var spot = obj.AddComponent<CleanupSpot>();
        spot.RoomId = MuseumPlan.At(worldPosition);
        spot.RequiredTool = tool;
        spot.random = new System.Random(seed);
        spot.target = obj.AddComponent<BoxCollider>();
        spot.target.isTrigger = true;
        spot.target.center = spot.Floor ? new Vector3(0,.14f,0) : new Vector3(0,0,-.035f);
        spot.target.size = spot.Floor ? new Vector3(1.45f,.34f,1.05f) : new Vector3(.94f,.70f,.10f);
        spot.Build();
        spot.enabled = false;
        return spot;
    }

    public bool Apply(MuseumTool tool, float seconds)
    {
        if (!gameObject.activeInHierarchy || Finished || tool != RequiredTool || seconds <= 0) return false;
        Progress = Mathf.Clamp01(Progress + seconds / (Floor ? 1.25f : 1.45f));
        if (oceanSurface)
        {
            wash ??= new OceanWash(oceanSurface, Floor);
            lastStroke = Time.time;
        }
        enabled = true;
        if (!Finished) return false;
        target.enabled = false;
        finishTime = Time.time;
        return true;
    }

    private void LateUpdate()
    {
        if (wash != null)
        {
            UpdateOcean();
            return;
        }
        float t = (Time.time - finishTime) / .45f;
        if (Finished && t >= 1)
        {
            gameObject.SetActive(false);
            return;
        }
        foreach (var f in fragments)
        {
            float scale;
            Vector3 offset = Vector3.zero;
            if (f.sparkle)
            {
                float u = Mathf.Clamp01((t - f.start) / (1f - f.start));
                scale = Finished ? Mathf.Sin(Mathf.PI * u) : 0;
                offset = (Floor ? Vector3.up : Vector3.forward) * (.22f * u);
            }
            else
            {
                float u = Mathf.SmoothStep(0, 1, (Progress - f.start) / .24f);
                scale = 1 - u;
                if (Floor) offset = new Vector3(.17f*u, .065f*Mathf.Sin(Mathf.PI*u), .05f*u);
            }
            for (int i = f.first; i < f.end; i++)
                animated[i] = f.pivot + offset + (points[i] - f.pivot) * scale;
        }
        mesh.vertices = animated;
        enabled = Finished;
    }

    // The ocean room's mesh deformation is purely cosmetic. The collider, elapsed
    // cleaning time and one-shot completion still belong to the original spot.
    private void UpdateOcean()
    {
        float burst = Finished ? (Time.time - finishTime) / OceanWash.BurstTime : -1;
        if (burst >= 1)
        {
            gameObject.SetActive(false);
            return;
        }
        float strength = 1 - Mathf.SmoothStep(0,1,(Time.time - lastStroke - .075f)/.18f);
        if (Floor)
        {
            foreach (var f in fragments)
            {
                var pose = wash.Gather(f.pivot, f.flat, Progress, strength);
                for (int i = f.first; i < f.end; i++)
                    animated[i] = pose.MultiplyPoint3x4(points[i] - f.pivot);
            }
        }
        else
        {
            // Project wiped vertices onto the same slanted edge as the foam.
            // A fully cleaned triangle has zero area, including partially erased prints.
            for (int i = 0; i < points.Count; i++)
            {
                var p = points[i];
                float edge = OceanWash.WipeX(Progress,p.z);
                animated[i] = new Vector3(Mathf.Max(p.x,edge),p.y,p.z);
            }
        }
        mesh.vertices = animated;
        if (Floor && !Finished) mesh.RecalculateNormals();
        wash.Draw(Progress,strength,burst);
        enabled = Finished || strength > 0;
    }

    private void OnDestroy()
    {
        wash?.Dispose();
        if (mesh) Destroy(mesh);
    }

    // Point-sampled swatches keep the whole pile in a single draw call.
    private static Material Palette(bool floor)
    {
        if (floor && rubble) return rubble;
        if (!floor && stains) return stains;
        var paint = floor ? new Material(Resources.Load<Material>("MuseumBase"))
                          : new Material(Resources.Load<Shader>("GalleryGlass"));
        paint.name = floor ? "Limestone and porcelain" : "Dust on glass";
        paint.color = Color.white;
        if (floor) paint.SetFloat("_Glossiness", .15f);
        var colors = new Color32[] {
            new(165,127,91,139), new(126,87,60,163), new(105,67,40,210), new(209,161,111,138),
            new(239,218,182,255), new(212,185,153,255), new(251,243,221,255), new(44,86,150,255),
            new(196,68,39,255), new(78,76,68,255), new(255,213,69,255), new(255,255,231,255)
        };
        System.Array.Resize(ref colors,BaseColors+MuseumPlan.Themes);
        for(int i=0;i<MuseumPlan.Themes;i++){
            int rgb=MuseumPlan.Accent[i];
            colors[BaseColors+i]=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
        var swatches = new Texture2D(colors.Length, 1, TextureFormat.RGBA32, false);
        swatches.filterMode = FilterMode.Point;
        swatches.SetPixels32(colors);
        swatches.Apply(false, true);
        paint.mainTexture = swatches;
        if (floor) rubble = paint;
        else stains = paint;
        return paint;
    }

    private void Build()
    {
        var visual = new GameObject("Loose fragments");
        visual.transform.SetParent(transform, false);
        if (!Floor) visual.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        if (Floor) Pile();
        else Smudge();

        int visible = points.Count;
        if (RoomId == 10) oceanSurface = visual.transform;
        for (int i = 0; i < (oceanSurface ? 0 : 7); i++)
        {
            Vector3 center = new((i-3) * (Floor ? .17f : .117f), Floor ? Range(.08f,.24f) : .022f, Range(-.19f,.19f));
            float radius = Range(.037f,.092f);
            var q = Floor ? Quaternion.Euler(-50,0,0) : Quaternion.identity;
            int first = points.Count;
            for (int j = 0; j < 8; j++)
            {
                Vector3 Ray(int k) => q * Ring(k*Mathf.PI/4) * ((k%2==0) ? radius : radius*.27f);
                Triangle(center, center+Ray(j+1), center+Ray(j), i%2==0 ? 11 : 10);
            }
            fragments.Add(new Fragment { first=first, end=points.Count, pivot=center, start=Range(0,.25f), sparkle=true });
        }
        animated = points.ToArray();
        var indices = new int[animated.Length];
        for (int i = 0; i < indices.Length; i++)
        {
            indices[i] = i;
            if (i >= visible) animated[i] = Vector3.zero;
        }
        mesh = new Mesh { name = Label };
        mesh.MarkDynamic();
        mesh.SetVertices(points);
        mesh.SetUVs(0, uv);
        // Only rest positions and vertex ranges are needed after generation.
        uv=null;
        random=null;
        if (!Floor)
        {
            var tint = new Color32[points.Count];
            System.Array.Fill(tint, new Color32(255,255,255,255));
            mesh.colors32 = tint;
        }
        mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals();
        mesh.vertices = animated;
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(2.1f,1.5f,1.5f));
        visual.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = visual.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = Palette(Floor);
        if (!Floor)
        {
            renderer.sortingOrder = 5;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    private float Range(float min, float max) => min + (float)random.NextDouble() * (max-min);
    private static Vector3 Ring(float a) => new(Mathf.Cos(a), 0, Mathf.Sin(a));

    private void Triangle(Vector3 a, Vector3 b, Vector3 c, int index)
    {
        points.Add(a); points.Add(b); points.Add(c);
        Vector2 color = new((index+.5f)/(BaseColors+MuseumPlan.Themes), .5f);
        uv.Add(color); uv.Add(color); uv.Add(color);
    }

    private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int color)
    {
        Triangle(a,b,c,color);
        Triangle(a,c,d,color);
    }

    private void Group(int first, Vector3 center, bool flat = false)
    {
        float x = center.x / (Floor ? 1.25f : .81f);
        float start = .38f + x*.71f + Range(-.09f,.09f);
        fragments.Add(new Fragment { first=first, end=points.Count, pivot=center, flat=flat, start=Mathf.Clamp(start,0,.76f) });
    }

    private void Dab(Vector3 center, float width, float length, int color, float angle=0, float roughness=.2f)
    {
        int first = points.Count;
        var yaw = Quaternion.Euler(0,angle,0);
        var previous = yaw * Vector3.right * width;
        int sides=RoomId==1 ? 13 : 8;
        for (int j=1; j<=sides; j++)
        {
            float a = j * 2*Mathf.PI/sides;
            float grain = j == sides ? 1 : Range(1-roughness,1+roughness);
            var p = yaw * new Vector3(width*Mathf.Cos(a),0,length*Mathf.Sin(a)) * grain;
            Triangle(center,center+p,center+previous,color);
            previous = p;
        }
        Group(first,center,true);
    }

    private void Pile()
    {
        float rotation = Range(0,360);
        // Distant rooms need a readable silhouette, with fewer individual chips.
        bool gallery=RoomId>1;
        int flecks=gallery?17:34, chips=gallery?13:26;
        for (int j=0; j<flecks; j++)
        {
            float radius = Range(.1f,.95f);
            float a = Range(0,Mathf.PI*2);
            var p = new Vector3(.63f*Mathf.Cos(a)*radius,.002f+j*.00012f,.45f*Mathf.Sin(a)*radius);
            float s = .01f+(.95f-radius)*.105f;
            Dab(p,s*1.4f,s, j%3==0 ? 1 : 0);
        }
        for (int j=0; j<chips; j++)
        {
            float r = Mathf.Sqrt(Range(0,1));
            float a = rotation + j*2.4f;
            Vector3 p = new(.58f*r*Mathf.Cos(a),.006f,.41f*r*Mathf.Sin(a));
            Chip(p, Range(.038f,.115f)*(1.1f-.65f*r), j%3==0 ? 4 : 5);
        }
        Chip(new(-.095f,.012f,.052f),.18f,4);
        Chip(new(.062f,.006f,-.037f),.139f,5);
        int bowls=gallery?random.Next(1,3):3;
        for (int i=0; i<bowls; i++)
        {
            float a = rotation + i*360f/bowls;
            var d = Ring(a*Mathf.Deg2Rad);
            Vector3 center = new(.36f*d.x,.018f,.28f*d.z);
            Shard(center, Quaternion.Euler(0, Range(0,360),0));
        }
        float theta = (rotation+60)*Mathf.Deg2Rad;
        Receipt(new(.44f*Mathf.Cos(theta),.012f,.33f*Mathf.Sin(theta)), Quaternion.Euler(0,Range(-42,42),0));
    }

    private void Chip(Vector3 p, float size, int color)
    {
        int first = points.Count;
        var bottom = new Vector3[6];
        var top = new Vector3[6];
        float height = size*Range(.75f,1.4f);
        for (int i=0; i<6; i++)
        {
            var d = Ring(i*Mathf.PI/3 + Range(-.21f,.21f)) * size * Range(.73f,1.14f);
            bottom[i] = p+d;
            top[i] = p+d*.68f+Vector3.up*(height+d.x*.26f);
        }
        for (int i=0; i<6; i++)
        {
            int n=(i+1)%6;
            Quad(bottom[i],top[i],top[n],bottom[n],color);
            Triangle(p+Vector3.up*height,top[n],top[i],color);
        }
        Group(first,p);
    }

    // Curved broken bowl rim with two fine cobalt bands and a clay edge.
    private void Shard(Vector3 p, Quaternion q)
    {
        int first = points.Count;
        Vector3 At(float u, float v, float y=0)
        {
            float half = .044f+v*.092f;
            return p+q*new Vector3(u*half,.105f*v*v+.023f*u*u+y,.205f*v-.107f-.022f*u*u);
        }
        float[] cuts = { 0,.5f,.57f,.78f,.91f,1 };
        for (int i=0; i<4; i++)
        {
            float a=i*.5f-1, b=a+.5f;
            for (int j=0; j<cuts.Length-1; j++)
            {
                float s=cuts[j], e=cuts[j+1];
                Quad(At(a,s),At(a,e),At(b,e),At(b,s),j%2==0 ? 6 : TrimColor);
                Quad(At(a,s,-.014f),At(b,s,-.014f),At(b,e,-.014f),At(a,e,-.014f),6);
                if (i==0) Quad(At(a,s),At(a,s,-.014f),At(a,e,-.014f),At(a,e),4);
                if (i==3) Quad(At(b,s),At(b,e),At(b,e,-.014f),At(b,s,-.014f),4);
            }
            Quad(At(a,1),At(a,1,-.014f),At(b,1,-.014f),At(b,1),TrimColor);
            Quad(At(a,0),At(b,0),At(b,0,-.014f),At(a,0,-.014f),4);
        }
        Group(first,p);
    }

    private void Receipt(Vector3 p, Quaternion q)
    {
        int first = points.Count;
        Vector3 At(float x,float z,float y=0) => p+q*new Vector3(x,y+Mathf.Max(0,z-.07f)*.67f,z);
        void Ink(float x,float z,float w,float h,int color,float y=.001f)
        {
            Quad(At(x,z,y),At(x,z+h,y),At(x+w,z+h,y),At(x+w,z,y),color);
        }
        Ink(-.092f,-.14f,.184f,.21f,6,0);
        Ink(-.092f,.07f,.184f,.07f,6,0);
        Ink(-.076f,.081f,.15f,.029f,RoomId>1?TrimColor:8);
        for (int i=0; i<5; i++) Ink(-.072f,.04f-i*.022f, Range(.08f,.14f),.005f,9);
        Ink(.021f,-.12f,.048f,.048f,8);
        Group(first,p);
    }

    private void Smudge()
    {
        float tilt = Range(-26,26);
        for (int i=0; i<37; i++)
        {
            float radius=Range(.35f,1);
            float a=Range(0,Mathf.PI*2);
            var p = new Vector3(.38f*radius*Mathf.Cos(a),.008f,.26f*radius*Mathf.Sin(a));
            float r=Range(.008f,.032f);
            Dab(p,r*(i%4==0 ? 2.6f : 1f),r,i%3,tilt);
        }
        for (int i=0; i<8; i++)
            Dab(new(Range(-.09f,.09f),.01f,Range(-.17f,.14f)),Range(.15f,.29f),Range(.016f,.059f),0,tilt);
        // A sticky little three-fingered worker has been here.
        var q = Quaternion.Euler(0,tilt,0);
        void Print(float x,float z,float w,float h,float yaw)
        {
            Vector3 p = q*new Vector3(x,.013f,z);
            Dab(p,w,h,2,tilt+yaw,.095f);
            Dab(p+new Vector3(-.007f,.001f,.006f),w*.74f,h*.69f,3,tilt+yaw,.09f);
        }
        Print(-.009f,-.062f,.136f,.108f,0);
        Print(-.125f,.103f,.043f,.086f,-22);
        Print(-.009f,.145f,.045f,.092f,0);
        Print(.104f,.108f,.043f,.083f,18);
        Print(.173f,-.025f,.043f,.073f,52);
        Dab(q*new Vector3(-.075f,.014f,-.184f),.014f,.076f,1,tilt);
    }
}
