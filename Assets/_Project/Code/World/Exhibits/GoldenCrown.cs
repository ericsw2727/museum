using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// A stylised Silla crown in five independently pickable fragments. All ornament
// belongs to its sheet of metal, even the little gold clasps and commas of jade.
public static class GoldenCrown
{
    const int Gold=0xffbc36, Bright=0xffe182, Shade=0xbd6116, Recess=0x71381c,
        Jade=0x20c7ac, Green=0x08786c, Glint=0xfff7cd;
    const float Rx=.442f, Rz=.367f;
    static readonly Dictionary<int,Material> finishes = new();

    // The viewer stands on the negative Z axis, so left and right follow X.
    public static GameObject[] Create(Transform parent)
    {
        return new[] {
            Band(-1).Make(parent,"왼쪽 관테"),
            Band( 1).Make(parent,"오른쪽 관테"),
            Tree(-1).Make(parent,"왼쪽 나뭇가지"),
            Tree( 0).Make(parent,"중앙 나뭇가지"),
            Tree( 1).Make(parent,"오른쪽 나뭇가지")
        };
    }

    static Material Finish(int rgb)
    {
        if(finishes.TryGetValue(rgb,out var m) && m) return m;
        m=new Material(Resources.Load<Material>("MuseumBase"));
        m.name="Silla_"+rgb.ToString("X6");
        m.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        bool stone=rgb==Jade || rgb==Green;
        m.SetFloat("_Metallic",stone?.045f:.23f);
        m.SetFloat("_Glossiness",stone?.58f:.47f);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor",m.color*(stone?.065f:.14f));
        return finishes[rgb]=m;
    }

    static Vector3 Ellipse(float a) => new(Rx*Sin(a),0,-Rz*Cos(a));

    static Sheet Band(int side)
    {
        var m=new Sheet();
        // Each rail has an actual rolled edge. Both halves share a zigzag cut
        // through their thickness, with just enough clearance for the joint.
        (float y,float r,float shear,int metal)[] section={
            (0,-.025f,0,Shade),(0,.001f,0,Gold),(.009f,.012f,0,Bright),
            (.023f,.012f,0,Shade),(.029f,.002f,0,Recess),
            (.047f,.002f,.022f,Gold),(.055f,.009f,.034f,Bright),
            (.067f,.009f,.055f,Shade),(.074f,0,.06f,Gold),
            (.132f,0,-.04f,Gold),(.177f,0,.019f,Bright),
            (.184f,.009f,.011f,Gold),(.196f,.009f,0,Shade),
            (.201f,.001f,-.01f,Recess),(.22f,.001f,0,Gold),
            (.227f,.012f,0,Bright),(.244f,.012f,0,Gold),
            (.255f,0,0,Gold),(.255f,-.025f,0,Shade)
        };
        const int segments=32;
        Vector3 Point(int i,int j,bool inner=false)
        {
            var s=section[j];
            float t=i/(float)segments;
            float a=(t*PI+.0016f*(1-2*t))*side+s.shear;
            float r=inner?-.025f:s.r;
            return new Vector3((Rx+r)*Sin(a),s.y,-(Rz+r)*Cos(a));
        }
        for(int j=0;j<section.Length-1;j++)
        {
            for(int i=0;i<segments;i++)
            {
                // Traversing the section from the underside to the top gives
                // the outward winding, reversed on the opposite half.
                m.Quad(section[j].metal,Point(i,j),Point(i,j+1),Point(i+1,j+1),Point(i+1,j),side<0);
                if(section[j].y<section[j+1].y)
                    m.Quad(Shade,Point(i,j,true),Point(i+1,j,true),Point(i+1,j+1,true),Point(i,j+1,true),side<0);
            }
            if(section[j].y==section[j+1].y)continue;
            foreach(int i in new[]{0,segments})
                m.Quad(Shade,Point(i,j),Point(i,j,true),Point(i,j+1,true),Point(i,j+1),(i==0)!=(side>0));
        }

        for(int k=0;k<10;k++)
        {
            float a=side*PI*(k+.5f)/10;
            m.Frame(Ellipse(a),Atan2(Sin(a)/Rx,Cos(a)/Rz));
            const float y=.125f;
            m.Kite(Shade,0,y,.058f,.050f,.001f,.010f);
            m.Kite(Bright,0,y,.049f,.043f,.011f,.006f);
            if(k%2==0)
            {
                m.Disc(Green,0,y,.031f,.017f);
                m.Kite(Jade,0,y,.022f,.025f,.022f,.012f);
                m.Disc(Glint,-.007f,y+.009f,.004f,.036f);
            }
            else
            {
                m.Disc(Shade,0,y,.030f,.018f);
                m.Disc(Gold,0,y,.024f,.024f);
                m.Disc(Bright,0,y,.012f,.029f);
            }
            foreach(float rail in new[]{.038f,.211f})
            {
                m.Disc(Bright,-.028f,rail,.007f,.006f);
                m.Disc(Bright,.028f,rail,.007f,.006f);
            }
        }
        // The two ends have different finials and make recognisable floor pieces.
        float accentAngle=side*.59f;
        m.Frame(Ellipse(accentAngle),accentAngle);
        m.Charm(0,.23f,side,.99f,.033f);
        m.Disc(Bright,0,.228f,.017f,.040f);
        return m;
    }

    static Sheet Tree(int side)
    {
        var m=new Sheet();
        float angle=side*.908f;
        m.Frame(Ellipse(angle),side*.36f);
        float s=side==0?1f:.863f;
        float Y(float h) => .25f+(h-.25f)*s;
        float X(float y) => side*.105f*(y-.25f);
        float top=Y(1.054f);
        m.Bar(Gold,0,.198f,X(top),top,.071f*s,-.017f,.041f);
        m.Bar(Bright,0,.24f,X(top),top,.014f,.022f,.006f);
        m.Kite(Shade,0,.267f,.062f,.072f,.022f,.012f);
        m.Kite(Bright,0,.27f,.051f,.057f,.034f,.008f);
        m.Disc(Green,0,.27f,.031f,.041f);
        m.Disc(Jade,0,.27f,.024f,.047f);
        m.Disc(Glint,-.007f,.278f,.006f,.052f);
        m.Finial(X(top),top,.050f*s,.066f*s);

        // Three stepped branches on either side of a tapered gilt stem.
        for(int i=0;i<3;i++)
        {
            float y=Y(.419f+.202f*i);
            float w=(.143f-.016f*i)*s;
            m.Disc(Shade,X(y),y,.035f*s,.032f);
            m.Disc(Bright,X(y),y,.029f*s,.038f);
            m.Disc(i==1?Jade:Gold,X(y),y,.019f*s,.045f);
            foreach(int sign in new[]{-1,1})
            {
                float tipX=X(y)+sign*w;
                float joint=y+.015f*s, tip=joint+.103f*s;
                m.Bar(Gold,X(y),y,tipX,joint,.043f*s,-.012f,.032f);
                m.Bar(Bright,tipX,joint-.016f*s,tipX,tip,.046f*s,-.017f,.040f);
                m.Finial(tipX,tip,.034f*s,.045f*s);
                m.Disc(Bright,tipX,joint,.025f*s,.029f);
                m.Disc(Shade,tipX,joint,.012f*s,.036f);
                m.Disc(Glint,tipX,joint,.007f*s,.042f);
                // Comma jewels hang by a gold pin. The flat gold spangles on the
                // opposite side of a branch give it a second, distinct rhythm.
                if(i!=1 || sign==side)
                    m.Charm(tipX,joint-.012f*s,sign,s,.033f);
                else
                {
                    m.Bar(Bright,tipX,joint-.009f,tipX,joint-.081f*s,.010f,.029f,.008f);
                    m.Disc(Shade,tipX,joint-.083f*s,.032f*s,.033f);
                    m.Disc(Bright,tipX,joint-.083f*s,.029f*s,.037f);
                    m.Disc(Gold,tipX,joint-.083f*s,.020f*s,.044f);
                }
            }
        }
        return m;
    }

    // Points are expressed in a local jeweller's frame. Positive depth is
    // towards the audience. A sheet is a single multi-material mesh.
    sealed class Sheet
    {
        readonly List<Vector3> points=new();
        readonly List<Vector2> uv=new();
        readonly Dictionary<int,List<int>> faces=new();
        Vector3 origin, right, outward;

        public void Frame(Vector3 p,float yaw)
        {
            origin=p;
            right=new Vector3(Cos(yaw),0,Sin(yaw));
            outward=new Vector3(Sin(yaw),0,-Cos(yaw));
        }
        Vector3 P(float x,float y,float d) => origin+right*x+Vector3.up*y+outward*d;
        int Add(Vector3 v)
        {
            int index=points.Count;
            points.Add(v);
            uv.Add(new Vector2(v.x*.875f+.5f,v.y*.875f));
            return index;
        }
        List<int> Face(int c)
        {
            if(!faces.TryGetValue(c,out var f))faces[c]=f=new List<int>();
            return f;
        }
        void Tri(int c,Vector3 a,Vector3 b,Vector3 d)
        {
            var f=Face(c);
            f.Add(Add(a));f.Add(Add(b));f.Add(Add(d));
        }
        public void Quad(int c,Vector3 a,Vector3 b,Vector3 d,Vector3 e,bool reverse=false)
        {
            if(reverse)(b,e)=(e,b);
            var f=Face(c);
            int start=Add(a);
            Add(b);Add(d);Add(e);
            f.Add(start);f.Add(start+1);f.Add(start+2);
            f.Add(start);f.Add(start+2);f.Add(start+3);
        }
        // Convex, clockwise outline. A raised face, sloped rim and darker
        // reverse keep the pieces readable even when lying upside down.
        void Press(int c, float depth,float thickness,params Vector2[] outline)
        {
            var mid=Vector2.zero;
            foreach(var v in outline)mid+=v;
            mid/=outline.Length;
            float shoulder=depth+thickness*.73f;
            float top=depth+thickness;
            var front=P(mid.x,mid.y,top+thickness*.10f);
            var back=P(mid.x,mid.y,depth);
            for(int i=0;i<outline.Length;i++)
            {
                var a=outline[i];var b=outline[(i+1)%outline.Length];
                var a1=P(a.x,a.y,depth);var b1=P(b.x,b.y,depth);
                var a2=P(a.x,a.y,shoulder);var b2=P(b.x,b.y,shoulder);
                var u=Vector2.Lerp(a,mid,.16f);var v=Vector2.Lerp(b,mid,.16f);
                var a3=P(u.x,u.y,top);var b3=P(v.x,v.y,top);
                Tri(c,back,b1,a1);
                Quad(c==Jade?Green:Shade,a1,b1,b2,a2);
                Quad(c==Jade||c==Green?c:(b.x>a.x?Bright:Gold),a2,b2,b3,a3);
                Tri(c,front,a3,b3);
            }
        }
        public void Bar(int c,float x,float y,float x2,float y2,float width,float depth,float thickness)
        {
            var a=new Vector2(x,y);var b=new Vector2(x2,y2);
            Vector2 w=new Vector2(y-y2,x2-x).normalized*(width*.5f);
            Press(c,depth,thickness,a+w,b+w,b-w,a-w);
        }
        public void Kite(int c,float x,float y,float w,float h,float depth,float thickness) =>
            Press(c,depth,thickness,new(x-w,y),new(x,y+h),new(x+w,y),new(x,y-h));

        public void Finial(float x,float y,float w,float h)
        {
            Kite(Gold,x,y,w,h,-.014f,.043f);
            Kite(Bright,x,y,w*.61f,h*.67f,.029f,.007f);
            Disc(Shade,x,y,.010f,.038f);
            Disc(Glint,x,y,.006f,.043f);
        }
        public void Disc(int c,float x,float y,float r,float depth)
        {
            var path=new Vector2[r<.015f?6:10];
            for(int i=0;i<path.Length;i++)
            {
                float a=i*2*PI/path.Length;
                path[i]=new Vector2(x+r*Cos(a),y-r*Sin(a));
            }
            Press(c,depth,.005f,path);
        }
        public void Charm(float x,float y,int sign,float size,float d)
        {
            float hook=y-size*.048f;
            Bar(Bright,x,y,x,hook,.009f,d-.005f,.010f);
            Disc(Gold,x,y-size*.027f,.012f*size,d+.005f);
            // Tapered comma swept around the carved stone's centre line.
            Vector3[] path={
                new(0,.022f,.001f),new(-.003f,.015f,.019f),new(-.006f,0,.027f),
                new(-.007f,-.018f,.026f),new(.002f,-.039f,.020f),
                new(.018f,-.050f,.014f),new(.039f,-.053f,.008f),new(.053f,-.048f,.001f)
            };
            Vector3[] prev=null;
            const int n=10;
            for(int j=0;j<path.Length;j++)
            {
                var v=path[j];
                Vector2 tangent=path[Min(j+1,path.Length-1)]-path[Max(0,j-1)];
                var normal=new Vector2(-tangent.y,tangent.x).normalized;
                var ring=new Vector3[n];
                for(int i=0;i<n;i++)
                {
                    float a=i*2*PI/n;
                    var rim=normal*(Cos(a)*v.z);
                    ring[i]=P(x+sign*size*(v.x+rim.x),hook+size*(v.y+rim.y),d+size*.78f*v.z*Sin(a));
                }
                if(j!=0)
                {
                    for(int i=0;i<n;i++)
                    {
                        int k=(i+1)%n;
                        Quad(i>=5?Green:Jade,prev[i],prev[k],ring[k],ring[i],sign>0);
                    }
                }
                prev=ring;
            }
            Disc(Recess,x,hook,.009f*size,d+.020f*size);
            Disc(Bright,x,hook,.005f*size,d+.024f*size);
            Disc(Glint,x-sign*.014f*size,hook+.007f*size,.004f*size,d+.021f*size);
        }

        public GameObject Make(Transform parent,string label)
        {
            Bounds bounds=new Bounds(points[0],Vector3.zero);
            foreach(var v in points)bounds.Encapsulate(v);
            for(int i=0;i<points.Count;i++)points[i]-=bounds.center;
            var mesh=new Mesh {name=label, subMeshCount=faces.Count};
            mesh.SetVertices(points);
            mesh.SetUVs(0,uv);
            var paints=new List<Material>();
            foreach(var pair in faces)
            {
                mesh.SetTriangles(pair.Value,paints.Count,false);
                paints.Add(Finish(pair.Key));
            }
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            var piece=new GameObject(label);
            piece.transform.SetParent(parent,false);
            piece.transform.localPosition=bounds.center;
            piece.AddComponent<MeshFilter>().sharedMesh=mesh;
            piece.AddComponent<MeshRenderer>().sharedMaterials=paints.ToArray();
            return piece;
        }
    }
}
