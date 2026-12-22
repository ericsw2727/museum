using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Draw each pot as a single continuous shell in cylindrical coordinates. Both
// sides of every crack sample the very same grid, including on the back seam.
public static class FracturedVessels
{
    const int Sides = 64, Left = 27, Right = 37, Lower = 12, Upper = Lower + 16;
    const int Painting = 0, Glaze = 1, Interior = 2, Clay = 3, Seam = 4, Inlay = 5;
    const float Step = 2 * PI / Sides;

    public static GameObject[] Create(int id, Transform parent)
    {
        if (id != 0 && id != 1) throw new System.ArgumentOutOfRangeException(nameof(id));
        var shell = new Shell(id == 1);
        var parts = new GameObject[5];
        for (int i = 0; i < parts.Length; i++)
            parts[i] = shell.Slice(i, parent);
        return parts;
    }

    // The foot and mouth remain complete rings. Three separate curved panels
    // wrap around the belly. Rows are (height, radius) in metres.
    static readonly Vector2[] Moon = {
        new(0,.193f), new(.009f,.202f), new(.033f,.202f), new(.049f,.194f),
        new(.066f,.213f), new(.105f,.271f), new(.181f,.354f), new(.275f,.43f),
        new(.40f,.493f), new(.553f,.52f), new(.668f,.512f), new(.80f,.471f),
        new(.899f,.41f), new(.979f,.32f), new(1.030f,.221f), new(1.050f,.186f),
        new(1.072f,.181f), new(1.112f,.187f), new(1.129f,.201f), new(1.14f,.204f),
        new(1.15f,.193f)
    };
    static readonly Vector2[] Maebyeong = {
        new(0,.237f), new(.009f,.25f), new(.033f,.25f), new(.049f,.239f),
        new(.066f,.239f), new(.13f,.232f), new(.217f,.231f), new(.36f,.261f),
        new(.482f,.328f), new(.634f,.441f), new(.727f,.487f), new(.805f,.502f),
        new(.872f,.492f), new(.947f,.446f), new(1.009f,.357f), new(1.061f,.208f),
        new(1.09f,.134f), new(1.124f,.104f), new(1.145f,.108f), new(1.171f,.139f),
        new(1.184f,.142f), new(1.194f,.132f)
    };

    static readonly float[] Foot = {0,.009f,.022f,.033f,.049f,.057f,.066f,.077f,.090f,.124f};
    static readonly float[] MoonMouth = {.975f,1.009f,1.030f,1.050f,1.072f,1.087f,1.095f,1.112f,1.129f,1.14f,1.15f};
    static readonly float[] JadeMouth = {.987f,1.009f,1.037f,1.061f,1.09f,1.106f,1.124f,1.136f,1.145f,1.171f,1.184f,1.194f};

    struct Sample
    {
        public Vector3 outside, inside, normal;
        public Vector2 uv;
    }

    sealed class Shell
    {
        readonly bool jade;
        readonly Vector2[] profile;
        readonly float[] mouth;
        readonly float bottomCrack, topCrack;
        readonly Sample[,] grid;
        readonly int last;
        readonly Material[] palette;
        readonly string title;

        public Shell(bool celadon)
        {
            jade = celadon;
            title = jade ? "Celadon crane vase" : "Cobalt blossom jar";
            profile = jade ? Maebyeong : Moon;
            mouth = jade ? JadeMouth : MoonMouth;
            bottomCrack = jade ? .318f : .277f;
            topCrack = jade ? .876f : .855f;
            last = Upper + 2 + mouth.Length;
            var template = Resources.Load<Material>("MuseumBase");
            Material Finish(string name, int rgb, float gloss)
            {
                var mat = template ? new Material(template) : new Material(Shader.Find("Standard"));
                mat.name = title + " " + name;
                mat.color = new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
                mat.SetFloat("_Glossiness", gloss);
                return mat;
            }
            int glaze = jade ? 0x78b69d : 0xfffaed;
            var texture = Resources.Load<Texture2D>(jade ? "Art/Celadon" : "Art/Porcelain");
            var painted = Finish("motif",texture ? 0xffffff : glaze, .55f);
            painted.mainTexture = texture;
            palette = new[] {
                painted, Finish("lip",glaze,.53f),
                Finish("inner glaze", jade ? 0x598777 : 0xd5cbb8,.29f),
                Finish("broken edge",jade ? 0xc7a573 : 0xe8c598,.14f),
                Finish("gilt join",0xf0b550,.42f),
                Finish("inlay",jade ? 0xffebbf : 0x214790,.47f)
            };
            palette[Seam].SetFloat("_Metallic",.18f);
            grid = new Sample[Sides + 1, last + 1];
            for (int row = 0; row <= last; ++row)
                for (int x = 0; x <= Sides; ++x)
                    grid[x,row] = Surface(x,row);
        }

        // Shape-preserving cubic interpolation avoids pinching the ceramic
        // silhouette where a shard's uneven boundary crosses a profile key.
        float Slope(int i)
        {
            Vector2 d = profile[i+1] - profile[i];
            return d.y / d.x;
        }
        float Tangent(int i)
        {
            if (i == 0) return Slope(0);
            if (i == profile.Length-1) return Slope(i-1);
            float a = Slope(i-1), b = Slope(i);
            return a*b > 0 ? 2*a*b/(a+b) : 0;
        }
        float Radius(float h)
        {
            int k = 0;
            while (k < profile.Length-2 && profile[k+1].x < h) ++k;
            var a = profile[k];
            var b = profile[k+1];
            float t = InverseLerp(a.x, b.x, h), s = 1-t;
            return Lerp(a.y,b.y,t*t*(3-2*t)) +
                (b.x-a.x)*s*t*(s*Tangent(k)-t*Tangent(k+1));
        }
        float Offset(int x, float phase)
        {
            float a = x*Step;
            return .035f*Sin(4*a+phase)+.022f*Sin(9*a-phase)+.014f*Cos(17*a+phase*3);
        }
        float Height(int x, int j)
        {
            if (j < Foot.Length) return Foot[j];
            if (j > Upper+2) return mouth[j-Upper-3];
            float y = j < Lower ? Lerp(Foot[^1], bottomCrack, (j-Foot.Length+1)/3f)
                : j > Upper ? Lerp(topCrack, mouth[0], (j-Upper)/3f)
                : Lerp(bottomCrack,topCrack,(j-Lower)/(float)(Upper-Lower));
            float seed = jade ? 3.7f : .9f;
            if (Abs(j-Lower) < 3)
                return y + Offset(x,seed)*(1-Abs(j-Lower)/3f);
            if (Abs(j-Upper) < 3)
                return y + Offset(x,seed+2.3f)*(1-Abs(j-Upper)/3f);
            return y;
        }
        float Bend(int x, int j)
        {
            // Keep horizontal and vertical fracture displacements disjoint
            // so large zigzags cannot turn a grid cell inside out.
            if (j <= Lower+3 || j >= Upper-3) return 0;
            float r = (j-Lower) + (jade ? 2.1f : 0);
            float l = .125f*Sin(r*1.03f) + .074f*Cos(r*2.62f);
            float f = .11f*Cos(r*1.36f)+.07f*Sin(r*2.22f);
            float b = .061f*Sin(r*1.58f);
            if (x < Left) return Lerp(b,l,x/(float)Left);
            if (x < Right) return Lerp(l,f,(x-Left)/(float)(Right-Left));
            return Lerp(f,b,(x-Right)/(float)(Sides-Right));
        }
        Sample Surface(int col, int row)
        {
            int x = col % Sides;
            float y = Height(x,row), radius = Radius(y);
            float angle = (x - Sides/2)*Step + Bend(x,row);
            Vector3 axis = new(Sin(angle),0,-Cos(angle));
            float slope = (Radius(y+.0005f)-Radius(y-.0005f))/.001f;
            var n = (axis - Vector3.up*slope).normalized;
            // The illustrated strip repeats on both sides of the pot.
            float u = .5f + angle/PI + (col==Sides ? 2 : 0);
            float v = InverseLerp(.077f, jade ? 1.061f : 1.030f,y);
            float thickness = Lerp(.034f,.052f,Clamp01(Abs(slope)-.7f));
            return new Sample {
                outside = axis*radius + Vector3.up*y,
                inside = axis*(radius-thickness) + Vector3.up*(y+.041f*Clamp01(1-y/.16f)),
                normal = n, uv = new Vector2(u,v)
            };
        }

        int Decoration(int row)
        {
            if (row == 0) return Clay;
            if (row == 2 || row == 5 || row == last-2 || row == last-6) return Inlay;
            if (row == last-1 || row == 4) return Seam;
            return row >= 7 && row < Upper + (jade ? 6 : 5) ? Painting : Glaze;
        }

        public GameObject Slice(int index,Transform parent)
        {
            var (x0,x1,y0,y1) = index switch {
                0 => (0,Sides,0,Lower),
                1 => (0,Left,Lower,Upper),
                2 => (Left,Right,Lower,Upper),
                3 => (Right,Sides,Lower,Upper),
                _ => (0,Sides,Upper,last)
            };
            bool panel = x1 - x0 < Sides;
            var buffer = new Geometry();
            // Cut away a few millimetres on both sides of each break for a
            // real bevel. Each partner shares the bottom of the V-shaped seam.
            Vector3 Beveled(int x,int y)
            {
                var p = grid[x,y].outside;
                int dx = x==x0 ? 1 : x==x1 ? -1 : 0;
                int dy = y==y0 && y0>0 ? 1 : y==y1 && y1<last ? -1 : 0;
                if (panel && dx!=0)
                    p += (grid[x+dx,y].outside-grid[x,y].outside).normalized*.0045f;
                if (dy!=0)
                    p += (grid[x,y+dy].outside-grid[x,y].outside).normalized*.0045f;
                return p;
            }
            void Break(int x,int y,int u,int v)
            {
                var a=grid[x,y]; var b=grid[u,v];
                var p=a.outside-a.normal*.0028f;
                var q=b.outside-b.normal*.0028f;
                buffer.Face(Seam,p,q,Beveled(u,v),Beveled(x,y));
                buffer.Face(Clay,a.inside,b.inside,q,p);
            }
            int stride = 2*(x1-x0+1);
            for (int y=y0; y<=y1; ++y)
            {
                for (int x=x0; x<=x1; ++x)
                {
                    var sample=grid[x,y];
                    int i=buffer.Vertex(Beveled(x,y),sample.normal,sample.uv);
                    buffer.Vertex(sample.inside,-sample.normal,default);
                    if(x==x0 || y==y0) continue;
                    buffer.Quad(Decoration(y-1),i-stride-2,i-2,i,i-stride);
                    buffer.Quad(Interior,i-stride-1,i-stride+1,i+1,i-1);
                }
            }
            if (panel)
            {
                for (int y=y0;y<y1;++y)
                {
                    Break(x0,y,x0,y+1);
                    Break(x1,y+1,x1,y);
                }
            }
            for (int x=x0;x<x1;++x)
            {
                if (y0>0) Break(x+1,y0,x,y0);
                else
                {
                    var a=grid[x,0];var b=grid[x+1,0];
                    buffer.Disc(Clay,Vector3.zero,a.outside,b.outside,Vector3.down);
                    buffer.Disc(Interior,Vector3.up*a.inside.y,b.inside,a.inside,Vector3.up);
                }
                if (y1<last) Break(x,y1,x+1,y1);
                else
                {
                    var a=grid[x,last];var b=grid[x+1,last];
                    buffer.Face(Glaze,a.inside,b.inside,b.outside,a.outside);
                }
            }
            return buffer.Finish(parent,title+" "+index,palette);
        }
    }

    sealed class Geometry
    {
        readonly List<Vector3> positions=new(), normals=new();
        readonly List<Vector2> uvs=new();
        readonly Dictionary<int,List<int>> submeshes=new();

        public int Vertex(Vector3 position,Vector3 normal,Vector2 uv)
        {
            positions.Add(position);normals.Add(normal);uvs.Add(uv);
            return positions.Count-1;
        }
        void Triangle(int material,int a,int b,int c)
        {
            if (!submeshes.TryGetValue(material,out var list))
                submeshes.Add(material,list=new List<int>());
            list.Add(a);list.Add(b);list.Add(c);
        }
        public void Quad(int material,int a,int b,int c,int d)
        {
            Triangle(material,a,b,c);
            Triangle(material,c,d,a);
        }
        public void Face(int material,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            Vector3 n=Vector3.Cross(c-a,d-b).normalized;
            int i=Vertex(a,n,default);
            Vertex(b,n,default);Vertex(c,n,default);Vertex(d,n,default);
            Quad(material,i,i+1,i+2,i+3);
        }
        public void Disc(int material,Vector3 center,Vector3 a,Vector3 b,Vector3 n)
        {
            int i=Vertex(center,n,default);
            Vertex(a,n,default);Vertex(b,n,default);
            Triangle(material,i,i+1,i+2);
        }
        public GameObject Finish(Transform parent,string name,Material[] palette)
        {
            var bounds=new Bounds(positions[0],Vector3.zero);
            foreach(var p in positions)bounds.Encapsulate(p);
            Vector3 pivot=bounds.center;
            for(int i=0;i<positions.Count;++i) positions[i]-=pivot;
            var mesh=new Mesh { name=name,subMeshCount=submeshes.Count };
            mesh.SetVertices(positions);
            mesh.SetUVs(0,uvs);
            mesh.SetNormals(normals);
            var materials=new List<Material>();
            foreach(var pair in submeshes)
            {
                mesh.SetTriangles(pair.Value,materials.Count,false);
                materials.Add(palette[pair.Key]);
            }
            mesh.RecalculateBounds();
            var go=new GameObject(name);
            go.transform.SetParent(parent,false);
            go.transform.localPosition=pivot;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
            return go;
        }
    }
}
