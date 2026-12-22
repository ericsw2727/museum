using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Hand-drawn HUD stamps. Coordinates below are in a 96 x 96 top-left canvas.</summary>
public sealed class MuseumIcons : IDisposable
{
    private const int Ink = 0x442922, Cream = 0xfff5d6, Sun = 0xffd343, Honey = 0xed9021;
    private readonly Dictionary<string, Texture2D> icons = new();

    public MuseumIcons()
    {
        var brush = new Brush();
        void Add(string name, Action<Brush> draw)
        {
            var baked=Application.isPlaying ? Resources.Load<Texture2D>("Stamps/"+name) : null;
            if(baked){ icons.Add(name,baked);return; }
            draw(brush);
            icons.Add(name, brush.Print(name));
        }
        Add("broom", Broom);
        Add("cloth", Cloth);
        Add("jar", Jar);
        Add("coin", Coin);
        Add("box", Box);
        Add("sparkle", Sparkle);
        Add("star", Star);
        Add("check", Check);
    }

    public Texture2D Get(string key) => icons.TryGetValue(key, out var icon) ? icon : null;

    public void Dispose()
    {
        foreach (var icon in icons.Values)
            if (icon && icon.name.StartsWith("Museum ")) UnityEngine.Object.Destroy(icon);
        icons.Clear();
    }

    private static void Broom(Brush b)
    {
        b.Line(Ink, 19, 42,54, 82,13);
        b.Line(0xbf6731, 10, 42,54, 82,13);
        b.Line(0xffbd63, 5, 41,52, 80,12);
        b.Disc(0xffde91, 82,13, 5,5);
        b.Disc(Ink, 82,13, 2,2);
        b.Shape(0xffce64, 5,58, 19,54, 32,46, 43,37, 59,53, 52,68, 49,78,
            48,90, 37,88, 31,85, 32,78, 26,83, 16,76, 10,69);
        b.Poly(0xec9737, 38,85, 45,64, 51,56, 56,55, 50,70, 46,87);
        b.Line(0xffef9b, 5, 13,61, 25,57, 35,51);
        b.Line(0xac5d2c, 3.5f, 19,72, 32,61);
        b.Line(0xac5d2c, 3, 31,77, 39,65);
        b.Shape(0xe65235, 31,44, 40,35, 46,34, 62,50, 61,56, 52,65);
        b.Line(0xffad64, 4, 39,43, 46,50);
        Glint(b, 18,25, 10,15, Cream);
    }

    private static void Cloth(Brush b)
    {
        // The dark turned-under corner and the woven stripe stay visible at 28 px.
        b.Shape(0x258f87, 8,46, 19,28, 77,42, 88,60, 87,69, 69,85, 14,76, 7,66);
        b.Line(0x92e6c3, 4, 14,65, 66,74, 81,62);
        b.Shape(0x7ce0c3, 7,49, 16,38, 26,19, 37,14, 83,24, 89,34, 82,46,
            70,65, 64,69, 17,61, 8,58);
        b.Poly(0x45b8a8, 10,51, 55,58, 66,55, 85,33, 87,35, 68,63, 63,66, 15,58, 10,56);
        b.Poly(Cream, 25,26, 75,38, 70,45, 21,33);
        b.Line(0xb1f8d7, 4, 34,20, 56,25);
        Glint(b, 67,18, 11,14, Sun);
    }

    private static void Jar(Brush b)
    {
        b.Shape(0x468779, 31,76, 65,76, 67,88, 29,88);
        b.Line(0xeed691, 3, 35,84, 61,84);
        b.Shape(0x78c4a9, 35,21, 61,21, 60,29, 64,35, 74,41, 80,49, 81,60,
            77,70, 69,78, 60,81, 36,81, 27,78, 19,70, 15,60, 16,49, 22,41, 32,35, 36,29);
        b.Poly(0x428779, 51,78, 64,71, 72,62, 74,52, 71,42, 77,49, 78,59,
            74,69, 68,75, 60,78);
        b.Line(0xb3edc8, 4, 28,43, 41,39, 54,39, 65,42);
        b.Line(Cream, 5, 23,53, 26,48);
        b.Disc(Cream, 24,62, 2.8f,2.8f);
        b.Poly(Cream, 48,69, 37,66, 32,55, 42,59, 48,49, 54,59, 65,55, 59,66);
        b.Line(0x4b9883, 2.5f, 41,58, 48,67, 54,58);
        b.Line(Ink, 12, 34,23, 62,23);
        b.Line(0xffda83, 4, 34,23, 62,23);
        b.Disc(Ink, 48,11, 8,7);
        b.Disc(0x8ed3b2, 48,11, 4,3);
        b.Shape(0x85c9ae, 31,20, 37,14, 45,12, 51,12, 59,14, 65,20);
        b.Line(0xe0fbd9, 2.5f, 40,16, 47,15);
    }

    private static void Coin(Brush b)
    {
        b.Disc(Ink, 49,51, 42,41);
        b.Disc(0xda691d, 49,51, 37,36);
        b.Disc(Ink, 46,46, 41,41);
        b.Disc(Sun, 46,46, 36.5f,36.5f);
        b.Disc(0xd87119, 46,46, 29,29);
        b.Disc(0xffb626, 46,48, 26,25);
        b.Line(0xfff396, 4, 17,39, 21,30, 29,21, 39,17);
        b.Line(0xf5881a, 3, 75,54, 71,63, 65,69);
        b.Poly(0x963f14, 46,24, 54,38, 69,40, 58,52, 60,68, 46,61, 32,68, 34,52, 23,40, 38,38);
        b.Poly(0xfff198, 46,24, 53,38, 68,40, 57,50, 59,63, 46,56, 33,63, 35,50, 24,40, 39,38);
        Glint(b, 77,19, 10,14, Cream);
    }

    private static void Box(Brush b)
    {
        b.Shape(0xbe713a, 13,36, 74,28, 86,38, 84,73, 67,86, 16,79);
        b.Shape(0xf4b565, 13,34, 69,39, 67,86, 16,79);
        b.Poly(0xde8c44, 17,48, 66,53, 66,42, 16,37);
        b.Poly(Sun, 34,38, 49,39, 48,81, 36,79);
        b.Line(0xffeb80, 3, 37,42, 38,73);
        b.Shape(0xe1924e, 13,34, 30,14, 78,17, 87,28, 69,39);
        b.Shape(0xffc879, 13,34, 6,17, 59,20, 69,39);
        b.Poly(Sun, 34,33, 47,34, 41,22, 28,21);
        b.Shape(0xffc879, 69,39, 76,16, 91,10, 86,29);
        b.Line(Ink, 4, 21,49, 30,47);
        b.Line(Ink, 4, 54,49, 62,53);
        b.Disc(Ink, 27,58, 4.4f,6);
        b.Disc(Ink, 56,61, 4.4f,6);
        b.Disc(0xf3724d, 24,68, 5,2.9f);
        b.Disc(0xf3724d, 58,71, 5,2.9f);
    }

    private static void Glint(Brush b, float x, float y, float w, float h, int fill)
    {
        b.Shape(fill, x,y-h, x+.30f*w,y-.30f*h, x+w,y, x+.30f*w,y+.30f*h,
            x,y+h, x-.30f*w,y+.30f*h, x-w,y, x-.30f*w,y-.30f*h);
    }

    private static void Sparkle(Brush b)
    {
        Glint(b, 35,53, 30,38, Sun);
        b.Line(Cream, 5, 22,53, 31,48, 35,37);
        Glint(b, 72,22, 17,19, Cream);
        Glint(b, 77,73, 12,16, 0xa8f2da);
    }

    private static void Star(Brush b)
    {
        b.Shape(Sun, 48,5, 61,32, 91,36, 69,57, 75,87, 48,73, 21,87, 27,57, 5,36, 35,32);
        b.Poly(Honey, 27,80, 47,64, 66,55, 83,38, 67,56, 71,82, 48,70);
        b.Line(Cream, 5, 21,41, 38,38, 46,22);
    }

    private static void Check(Brush b)
    {
        b.Line(Ink, 25, 15,49, 37,72, 81,23);
        b.Line(0x56daa5, 15, 15,49, 37,72, 81,23);
        b.Line(0xcaffdb, 5, 16,46, 37,67, 80,20);
    }

    // A small scanline rasterizer supersamples opaque shapes, then resolves
    // coverage once. No font, vector-graphics package or GPU readback is needed.
    internal sealed class Brush
    {
        private const int Side = 96, Samples = 3, Size = Side * Samples;
        private readonly Color32[] pixels = new Color32[Size*Size];
        private readonly List<float> crossings = new();
        private static Color32 RGB(int hex) => new((byte)(hex>>16), (byte)(hex>>8), (byte)hex, 255);

        private void Span(int y, float x0, float x1, Color32 color)
        {
            int from = Mathf.Max(0, Mathf.CeilToInt(x0*Samples-.5f));
            int to = Mathf.Min(Size, Mathf.CeilToInt(x1*Samples-.5f));
            int row = y*Size;
            for (int x=from; x<to; x++) pixels[row+x] = color;
        }

        public void Disc(int fill, float x, float y, float rx, float ry)
        {
            var color = RGB(fill);
            int start = Mathf.Max(0, Mathf.FloorToInt((y-ry)*Samples));
            int end = Mathf.Min(Size, Mathf.CeilToInt((y+ry)*Samples));
            for (int row=start; row<end; row++)
            {
                float v = ((row+.5f)/Samples-y)/ry;
                float dx = rx*Mathf.Sqrt(Mathf.Max(0,1-v*v));
                Span(row, x-dx, x+dx, color);
            }
        }

        public void Poly(int fill, params float[] p)
        {
            var color = RGB(fill);
            int end = p.Length - 2;
            for (int row=0; row<Size; row++)
            {
                float y = (row+.5f)/Samples;
                crossings.Clear();
                for (int i=0,j=end; i<=end; j=i,i+=2)
                {
                    if ((p[i+1]>y) == (p[j+1]>y)) continue;
                    float t = (y-p[i+1])/(p[j+1]-p[i+1]);
                    crossings.Add(p[i]+(p[j]-p[i])*t);
                }
                if (crossings.Count == 0) continue;
                crossings.Sort();
                for (int i=0; i<crossings.Count; i+=2)
                    Span(row, crossings[i], crossings[i+1], color);
            }
        }

        public void Line(int color, float width, params float[] p)
        {
            float r = width/2;
            for (int i=0; i<p.Length; i+=2)
            {
                float x = p[i], y = p[i+1];
                Disc(color,x,y,r,r);
                if (i==0) continue;
                float u = p[i-2], v = p[i-1];
                var n = new Vector2(y-v,u-x).normalized * r;
                Poly(color, u+n.x,v+n.y, x+n.x,y+n.y, x-n.x,y-n.y, u-n.x,v-n.y);
            }
        }

        public void Shape(int fill, params float[] p)
        {
            Poly(fill,p);
            Line(Ink, 4.6f, p);
            Line(Ink, 4.6f, p[p.Length-2],p[p.Length-1],p[0],p[1]);
        }

        public Texture2D Print(string name)
        {
            var output = new Color32[Side*Side];
            for (int y=0; y<Side; y++)
            for (int x=0; x<Side; x++)
            {
                int r=0, g=0, b=0, coverage=0;
                for (int k=0; k<Samples; k++)
                for (int j=0; j<Samples; j++)
                {
                    Color32 p=pixels[(y*Samples+k)*Size+x*Samples+j];
                    if (p.a==0) continue;
                    r+=p.r; g+=p.g; b+=p.b; coverage++;
                }
                if (coverage!=0) output[(Side-1-y)*Side+x] = new Color32(
                    (byte)(r/coverage),(byte)(g/coverage),(byte)(b/coverage),(byte)(255*coverage/(Samples*Samples)));
            }
            Array.Clear(pixels,0,pixels.Length);
            var tex = new Texture2D(Side,Side,TextureFormat.RGBA32,true)
            {
                name = "Museum " + name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
            };
            tex.SetPixels32(output);
            tex.Apply(true,Application.isPlaying);
            return tex;
        }
    }
}
