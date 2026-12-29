using UnityEngine;
using System.Collections.Generic;

// All stroke artwork lives in the spot's XZ plane (Y points towards the
// visitor for a pane). One transient dynamic mesh, created on first use.
internal sealed class OceanWash
{
    internal const float BurstTime = .73f;
    static readonly Color32 Ink = new(22,85,107,255), Aqua = new(91,224,219,255),
        Sea = new(50,161,199,255), Foam = new(250,255,253,255), Sun = new(255,199,59,255),
        Sand = new(185,132,85,255), Shell = new(255,227,177,255);

    readonly Transform surface;
    readonly Camera view;
    readonly bool floor;
    readonly Mesh mesh;
    readonly Material paint;
    readonly MeshRenderer renderer;
    readonly List<Vector3> positions = new(2800);
    readonly List<Color32> colors = new(2800);
    readonly List<int> indices = new(6600);
    readonly Vector3 across, away;
    Vector3 side, up;

    internal OceanWash(Transform plane, bool isFloor)
    {
        surface = plane;
        floor = isFloor;
        view = Camera.main;
        // Keep debris moving in the initial stroke direction even if the
        // player walks around the same unfinished pile.
        across = floor && view ? surface.InverseTransformDirection(view.transform.right) : Vector3.right;
        away = Vector3.Cross(across, Vector3.up).normalized;
        var root = new GameObject(isFloor ? "Foam and dust" : "Sea glass");
        root.transform.SetParent(plane, false);
        mesh = new Mesh { name = "Ocean brush strokes" };
        mesh.MarkDynamic();
        paint = new Material(Resources.Load<Shader>("GalleryGlass")) { name = "Sea spray" };
        root.AddComponent<MeshFilter>().sharedMesh = mesh;
        renderer = root.AddComponent<MeshRenderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.sortingOrder = 7;
        renderer.sharedMaterial = paint;
    }

    public void Dispose()
    {
        Object.Destroy(mesh);
        Object.Destroy(paint);
    }

    static float Smooth(float t) => Mathf.SmoothStep(0,1,t);
    static float Arch(float t) => Mathf.Max(0,Mathf.Sin(Mathf.PI*Mathf.Clamp01(t)));
    static Color32 Alpha(Color32 tint,float a)
    {
        tint.a = (byte)(255*Mathf.Clamp01(a));
        return tint;
    }

    // Clumps travel to one small heap, kick upwards over the incoming
    // bristles, then fold into the last curl of dust.
    internal Matrix4x4 Gather(Vector3 center, bool flat, float progress, float intensity)
    {
        float x = Vector3.Dot(center,across), z = Vector3.Dot(center,away);
        float contact = Mathf.Clamp(.25f + .39f*x - .1f*z, 0, .51f);
        float u = Mathf.InverseLerp(contact,.91f,progress);
        float sweep = Smooth(u);
        float arch = Arch(u);
        float pulse = Mathf.Sin(Time.time*12 - 4*x);
        float kick = intensity*arch;
        var to = across*(.38f+.29f*x) + away*(.17f+.27f*z) + Vector3.up*center.y;
        Vector3 p = Vector3.Lerp(center,to,sweep)
            + away*((.22f+x*.13f)*arch)
            + across*(.07f*pulse*kick);
        float scale = 1 - Smooth(Mathf.InverseLerp(.55f + contact*.35f,flat?.91f:1,progress));
        var q = Quaternion.identity;
        if (!flat)
        {
            p.y += (.15f+.065f*pulse+.055f*z)*kick;
            q = Quaternion.AngleAxis(-105*kick,away) * Quaternion.AngleAxis((90+70*z)*sweep,Vector3.up);
        }
        return Matrix4x4.TRS(p,q,Vector3.one*scale);
    }

    // Tilt is shared between the clearing front and wet streaks.
    internal static float WipeX(float progress,float z) => Mathf.Lerp(-.52f,.52f,progress) + .26f*z;

    internal void Draw(float progress, float strength, float burst)
    {
        renderer.enabled = burst >= 0 || strength > 0;
        if (!renderer.enabled) return;
        positions.Clear(); colors.Clear(); indices.Clear();
        side = floor && view ? surface.InverseTransformDirection(view.transform.right) : Vector3.right;
        up = floor && view ? surface.InverseTransformDirection(view.transform.up) : Vector3.forward;
        if (burst >= 0) Finale(burst);
        else if (floor) Sweep(progress,strength);
        else Wipe(progress,strength);
        mesh.Clear(false);
        mesh.SetVertices(positions);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices,0,false);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one*3.8f);
    }

    int Point(Vector3 p, Color32 tint)
    {
        positions.Add(p);
        colors.Add(tint);
        return positions.Count-1;
    }
    void Tri(int a,int b,int c)
    {
        indices.Add(a);indices.Add(b);indices.Add(c);
    }
    // Tapered paired vertices in every ribbon, both faces visible.
    void Strip(int step,Vector3 a,Vector3 b,Color32 tint)
    {
        int n=Point(a,tint);
        Point(b,tint);
        if(step==0)return;
        Tri(n-2,n-1,n);Tri(n,n-1,n+1);
    }
    void Disc(Vector3 p,float r,Color32 tint,float aspect=1, int count=10)
    {
        int center=Point(p,tint);
        for(int i=0;i<count;i++)
        {
            float a=i*(2*Mathf.PI/count);
            int v=Point(p+r*(side*Mathf.Cos(a)+up*(aspect*Mathf.Sin(a))),tint);
            Tri(center,v,i==count-1 ? center+1:v+1);
        }
    }
    void Diamond(Vector3 p,float radius,Color32 tint)
    {
        int c=Point(p,tint);
        for(int i=0;i<8;i++)
        {
            float a=i*Mathf.PI*.25f;
            float r=radius*((i&1)==0 ? 1:.29f);
            int v=Point(p+(side*(.81f*Mathf.Cos(a))+up*Mathf.Sin(a))*r,tint);
            Tri(c,v,i==7 ? c+1:v+1);
        }
    }
    void Glint(Vector3 p,float r,float visibility)
    {
        if (r<=.001f)return;
        Diamond(p,r,Alpha(Ink,visibility));
        Diamond(p,r*.83f,Alpha(Sun,visibility));
        Diamond(p,r*.52f,Alpha(Foam,visibility));
    }

    void Bubble(Vector3 p,float r,float visibility)
    {
        if (r<=.002f)return;
        Disc(p,r,Alpha(Aqua,.19f*visibility),1,14);
        // Thick underside, spectral top edge and two round reflected lights.
        for(int i=0;i<=18;i++)
        {
            float a=i*Mathf.PI/9;
            var edge = r*(side*Mathf.Cos(a)+up*Mathf.Sin(a));
            Strip(i,p+edge,p+.84f*edge,Alpha(i<=9 ? Foam : Sea,.95f*visibility));
        }
        Disc(p+(up-side)*r*.43f,r*.21f,Alpha(Foam,visibility));
        Disc(p+side*r*.48f-up*r*.48f,r*.105f,Alpha(Foam,visibility),1,6);
    }
    void Sweep(float progress,float strength)
    {
        // Match the cardboard hands' 12 rad/s oscillation. A curved fan
        // cuts across the tile and thins into a wake as the broom turns.
        float phase=Time.time*12;
        float active=strength*Mathf.Min(1,progress*18);
        float sweep=Mathf.Sin(phase);
        for(int j=0;j<4;j++)
        {
            float width=j==0?.048f:j==1?.027f:.011f;
            float gap=j<2?0:(j==2?.12f:-.11f);
            Color32 tint=j==0?Ink:j==1?Foam:j==2?Sun:Aqua;
            for(int i=0;i<=22;i++)
            {
                float t=i/22f;
                float s=2*t-1;
                float x=s*(.79f-j*.028f)+sweep*.125f;
                var p=across*x+away*(.33f*s*s-.21f+.15f*progress+gap)
                    +Vector3.up*(.041f+.047f*Arch(t));
                var w=away*(width*Arch(t));
                Strip(i,p-w,p+w,Alpha(tint,active*(j==0?.82f:1)));
            }
        }
        for(int j=0;j<10;j++)
        {
            float t=Mathf.Repeat(progress*2.2f+j*.618f,1);
            float s=(j%2==0?1:-1);
            float x=s*(.19f+.55f*t)+sweep*.04f;
            float z=.04f+Mathf.Sin(21*j)*.24f+.14f*t;
            var p=across*x+away*z+Vector3.up*(.04f+.30f*t);
            float r=(.066f+.017f*(j%4))*Arch(t);
            float amount=active*(1-t*t);
            // Clustered shaded puffs with a curled edge.
            Disc(p-up*.09f*r,r,Alpha(Sand,.89f*amount),.8f);
            Disc(p+up*r*.13f,.93f*r,Alpha(Shell,amount),.83f);
            Disc(p+(up*.34f-side*.21f)*r,.62f*r,Alpha(Foam,amount),.78f);
            Disc(p+(side*(s*.72f)+up*.06f)*r,.57f*r,Alpha(Shell,amount));
            if(j%3==1)Glint(p+up*.13f,r*.57f,active);
        }
        for(int i=0;i<15;i++)
        {
            float t=Mathf.Repeat(progress*3.7f+i*.437f,1);
            var p=across*(Mathf.Sin(i*12f)*(.44f+t*.4f))
                +away*(.32f*Mathf.Cos(i*13f))+Vector3.up*(.06f+.33f*Arch(t));
            Diamond(p,.025f*Arch(t),Alpha(i%3==0?Ink:i%3==1?Foam:Sun,active));
        }
    }

    void Wipe(float progress,float strength)
    {
        float active = strength*Mathf.Min(1,progress*15);
        // One translucent wet band and three finer parallel reflections
        // track the slanted clearing edge on the pane.
        for(int j=0;j<5;j++)
        {
            float gap=j==0?-.073f:j==1?0:j==2?-.041f:j==3?-.113f:-.195f;
            float width=j==0?.092f:j==1?.011f:j==4?.022f:.005f;
            for(int i=0;i<=20;i++)
            {
                float t=i/20f;
                float z=.65f*(t-.5f);
                Vector3 p=new(WipeX(progress,z)+gap,.027f,z);
                float w=width*Mathf.Pow(Arch(t),.6f);
                Color32 tint=j==0?Sea:j==2?Aqua:Foam;
                Strip(i,p-Vector3.right*w,p+Vector3.right*w,Alpha(tint,(j==0?.34f:j==4?.48f:.88f)*active));
            }
        }
        for(int i=0;i<16;i++)
        {
            float z=(i-7.5f)*.037f;
            var p=new Vector3(WipeX(progress,z)-.008f+.012f*Mathf.Sin(i*23+progress*31),.039f,z);
            float r=.022f+.012f*Mathf.Cos(i*31+progress*19)+.004f*(i%3);
            Disc(p,r,Alpha(Aqua,.9f*active));
            Disc(p+Vector3.forward*r*.19f,r*.77f,Alpha(Foam,.95f*active));
        }
        for(int i=0;i<12;i++)
        {
            float t=Mathf.Repeat(progress*1.6f+i*.618f,1);
            float z=.53f*Mathf.Cos(i*2.6f)*.5f+.19f*t;
            float x=WipeX(progress,z)-(.05f+.17f*t)+.055f*Mathf.Sin(i+5*t);
            Vector3 p=new(x,.04f+.048f*t,z);
            float r=Arch(t)*(.047f+.011f*(i%3));
            if(i%4==0)Glint(p,r,active);
            else Bubble(p,r,active);
        }
    }

    void Finale(float t)
    {
        // A little tide ring bounds the clean patch. Stars and air bubbles
        // spring up in local space rather than following the camera.
        float speed=1-(1-t)*(1-t);
        float r=(floor?.95f:.54f)*(.22f+.78f*speed);
        float strength=Mathf.Clamp01(1-t*t);
        var c=Vector3.up*.043f;
        for(int j=0;j<2;j++)
        {
            float m=r*(1-j*.23f);
            float width=(1-t)*(j==0?.032f:.013f);
            for(int i=0;i<=44;i++)
            {
                float a=i*Mathf.PI/22;
                var d=across*Mathf.Cos(a)+away*Mathf.Sin(a)*.65f;
                Strip(i,c+d*m,c+d*(m+width),Alpha(j==0?Aqua:Foam,strength));
            }
        }
        for(int i=0;i<17;i++)
        {
            float phase = Mathf.Clamp01((t-.026f*(i%6))*1.18f);
            float a=i*2.4f;
            float dist=(floor?.86f:.53f)*(.31f+.69f*(2-phase)*phase);
            Vector3 p=c+(across*Mathf.Cos(a)+away*Mathf.Sin(a)*.62f)*dist
                       +up*(phase*.27f)+Vector3.up*((floor?.38f:.086f)*Arch(phase));
            float size=(floor?.102f:.075f)*(.72f+.18f*(i%4))*Arch(phase);
            if(i%2==0)Glint(p,size,strength);
            else Bubble(p,size*.68f,strength);
        }
    }
}
