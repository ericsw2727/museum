using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Shared crack profiles keep opposite pieces coincident at assembly time. No
// scene objects or recentering here: all vertices stay in model coordinates.
public static class FractureCut
{
    struct Vertex
    {
        public Vector3 p, n;
        public Color32 color;
        public float u, h;
        public static Vertex Lerp(Vertex a,Vertex b,float t)
        {
            return new Vertex {
                p=Vector3.LerpUnclamped(a.p,b.p,t),
                n=Vector3.LerpUnclamped(a.n,b.n,t).normalized,
                color=Color32.Lerp(a.color,b.color,t),
                u=Mathf.LerpUnclamped(a.u,b.u,t),
                h=Mathf.LerpUnclamped(a.h,b.h,t)
            };
        }
    }

    sealed class Part
    {
        readonly List<Vector3> positions, normals;
        readonly List<Color32> tint;
        readonly List<int> indices;
        public bool Empty=>indices.Count==0;
        public Part(int size)
        {
            positions=new(size);normals=new(size);
            tint=new(size);indices=new(size);
        }
        void Add(Vertex v){
            positions.Add(v.p);normals.Add(v.n);tint.Add(v.color);
        }
        public void Triangle(Vertex a,Vertex b,Vertex c){
            int k=positions.Count;
            Add(a);Add(b);Add(c);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
        }
        public void Polygon(Vertex[] face,int count)
        {
            int k=positions.Count;
            for(int j=1;j<count-1;j++){
                if(Vector3.Cross(face[j].p-face[0].p,face[j+1].p-face[0].p).sqrMagnitude<1e-18f)continue;
                if(positions.Count==k)for(int i=0;i<count;i++)Add(face[i]);
                indices.Add(k);indices.Add(k+j);indices.Add(k+j+1);
            }
        }
        public Mesh Finish(string name){
            var mesh=new Mesh{name=name};
            if(positions.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetNormals(normals);
            mesh.SetColors(tint);
            mesh.SetTriangles(indices,0,true);
            return mesh;
        }
    }

    // A section can contain dozens of separate rings (spokes, columns, fingers).
    // Match edges by geometric position rather than unwelded hard-edge indices.
    sealed class Section
    {
        struct Link { public Vertex from; public Vector3Int to; public int next; }
        struct Span { public Vector3 a,b; public float lateral; }
        readonly Dictionary<Vector3Int,int> heads=new();
        readonly List<Link> links=new();
        readonly List<Vertex> loop=new();
        readonly List<float> stations=new();
        readonly List<Span> spans=new();

        static Vector3Int Key(Vector3 pos)=>Vector3Int.RoundToInt(pos*2500f);
        void LinkTo(Vector3Int start,Vertex v,Vector3Int end){
            int next=heads.TryGetValue(start,out int first)?first:-1;
            heads[start]=links.Count;
            links.Add(new Link{from=v,to=end,next=next});
        }
        public void Segment(Vertex a,Vertex b){
            var from=Key(a.p);var to=Key(b.p);
            if(from==to)return;
            LinkTo(from,a,to);LinkTo(to,b,from);
        }
        public void Seal(Part lower,Part upper,Vector3 across){
            if(links.Count==0)return;
            // Two evaluations of a shared edge at a profile bend can round to
            // adjacent hash cells. Join only nearly identical open endpoints.
            List<Vector3Int> open=null;
            foreach(var pair in heads)if(links[pair.Value].next<0){
                open??=new List<Vector3Int>();
                open.Add(pair.Key);
            }
            if(open!=null)foreach(var key in open){
                Link a=links[heads[key]];
                if(a.next>=0)continue;
                bool joined=false;
                for(int dx=-1;dx<=1&&!joined;dx++)
                for(int dy=-1;dy<=1&&!joined;dy++)
                for(int dz=-1;dz<=1;dz++){
                    var other=key+new Vector3Int(dx,dy,dz);
                    if(other==key||!heads.TryGetValue(other,out int id))continue;
                    Link b=links[id];
                    if(b.next>=0||(a.from.p-b.from.p).sqrMagnitude>1e-8f)continue;
                    Segment(a.from,b.from);
                    joined=true;break;
                }
            }
            var used=new bool[links.Count/2];
            for(int i=0;i<links.Count;i+=2){
                if(used[i/2])continue;
                loop.Clear();
                var start=Key(links[i].from.p);
                int j=i;
                while(j>=0){
                    var edge=links[j];
                    used[j/2]=true;
                    loop.Add(edge.from);
                    if(edge.to==start){
                        if(loop.Count>=3)Fill(lower,upper,across);
                        break;
                    }
                    j=heads[edge.to];
                    while(j>=0&&used[j/2])j=links[j].next;
                    // An open sheet has no enclosed cross-section to fill.
                }
            }
        }
        // Split even concave loops into trapezoids at all profile bends. The
        // two cap surfaces are identical triangles with opposite winding.
        void Fill(Part lower,Part upper,Vector3 across){
            stations.Clear();
            foreach(var v in loop)stations.Add(v.u);
            stations.Sort();
            for(int i=1;i<stations.Count;i++){
                float a=stations[i-1],b=stations[i];
                if(b-a<.000001f)continue;
                float mid=(a+b)*.5f;
                spans.Clear();
                for(int j=0;j<loop.Count;j++){
                    Vertex start=loop[j],end=loop[(j+1)%loop.Count];
                    if((start.u<=mid)==(end.u<=mid))continue;
                    float step=1f/(end.u-start.u);
                    var p=Vector3.Lerp(start.p,end.p,(a-start.u)*step);
                    var q=Vector3.Lerp(start.p,end.p,(b-start.u)*step);
                    var span=new Span{a=p,b=q,lateral=Vector3.Dot(p+q,across)};
                    int index=spans.Count;
                    while(index>0&&spans[index-1].lateral>span.lateral)index--;
                    spans.Insert(index,span);
                }
                for(int j=0;j+1<spans.Count;j+=2){
                    var l=spans[j];var r=spans[j+1];
                    Cap(lower,upper,l.a,l.b,r.b);
                    Cap(lower,upper,l.a,r.b,r.a);
                }
            }
        }
        static void Cap(Part lower,Part upper,Vector3 a,Vector3 b,Vector3 c){
            Vector3 normal=Vector3.Cross(b-a,c-a);
            float len=normal.magnitude;
            if(len<1e-9f)return;
            normal/=len;
            if(normal.y<0){(b,c)=(c,b);normal=-normal;}
            var bronze=normal.x>.03f?new Color32(226,158,83,255):new Color32(239,192,126,255);
            Vertex va=new(){p=a,n=normal,color=bronze},vb=new(){p=b,n=normal,color=bronze},vc=new(){p=c,n=normal,color=bronze};
            lower.Triangle(va,vb,vc);
            va.n=vb.n=vc.n=-normal;
            upper.Triangle(va,vc,vb);
        }
    }

    // Split a convex polygon once, reusing each intersection on both sides.
    // The input and output buffers are shared across all triangles in a model.
    static void Divide(Vertex[] face,int size,float plane,Section section,
                       Vertex[] below,out int lo,Vertex[] above,out int hi)
    {
        lo=hi=0;
        Vertex first=default;
        bool found=false;
        Vertex a=face[size-1];
        float sa=(section==null?a.u:a.h)-plane;
        for(int j=0;j<size;j++){
            Vertex b=face[j];
            float sb=(section==null?b.u:b.h)-plane;
            if((sa<0)!=(sb<0)){
                // Choose the same interpolation direction on adjacent faces.
                Vertex v=sa<0?Vertex.Lerp(a,b,sa/(sa-sb)):Vertex.Lerp(b,a,sb/(sb-sa));
                if(section==null)v.u=plane;
                else {
                    v.h=plane;
                    if(found)section.Segment(first,v);
                    else {first=v;found=true;}
                }
                below[lo++]=v;
                if(sa!=0 && sb!=0)above[hi++]=v;
            }
            if(sb<0)below[lo++]=b;
            else above[hi++]=b;
            a=b;sa=sb;
        }
    }

    public static Mesh[] Split(Mesh source,int count,int seed)
    {
        if(!source||!source.isReadable)throw new ArgumentException("Fracture source must be readable.",nameof(source));
        if(count<1)throw new ArgumentOutOfRangeException(nameof(count));
        var positions=source.vertices;
        var normals=source.normals;
        var colors=source.colors32;
        var idx=source.triangles;
        if(idx.Length<3)throw new ArgumentException("Fracture source has no triangles.",nameof(source));
        int reserve=idx.Length/count+96;
        var parts=new Part[count];
        var seams=new Section[count-1];
        for(int i=0;i<count;i++)parts[i]=new Part(reserve);
        for(int i=0;i<seams.Length;i++)seams[i]=new Section();

        var rng=new System.Random(seed);
        float Rand()=>(float)rng.NextDouble();
        float angle=(Rand()-.5f)*1.5f;
        var along=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
        var across=new Vector3(-along.z,0,along.x);
        var bounds=source.bounds;
        float unit=Mathf.Max(bounds.size.y/count,1e-5f);
        float bottom=bounds.min.y;
        float span=Mathf.Max(.0001f,Mathf.Abs(along.x)*bounds.extents.x+Mathf.Abs(along.z)*bounds.extents.z);
        float depth=Mathf.Max(.0001f,Mathf.Abs(across.x)*bounds.extents.x+Mathf.Abs(across.z)*bounds.extents.z);
        int folds=6+rng.Next(4);
        var profile=new float[folds+1];
        float tilt=(Rand()-.5f)*.32f;
        float lean=(.065f+.065f*Rand())*(rng.Next(2)==1?-1:1);
        for(int i=0;i<=folds;i++)
            profile[i]=unit*((i%2==0?-1:1)*(.056f+.11f*Rand())+tilt*(2f*i/folds-1));
        var vertices=new Vertex[positions.Length];
        for(int i=0;i<positions.Length;i++){
            var p=positions[i];
            Vector3 offset=p-bounds.center;
            vertices[i]=new Vertex {
                p=p, n=normals.Length==positions.Length?normals[i]:Vector3.up,
                color=colors.Length==positions.Length?colors[i]:new Color32(255,255,255,255),
                u=Mathf.Clamp((Vector3.Dot(offset,along)/span+1)*.5f*folds,0,folds),
                h=p.y+unit*lean*Vector3.Dot(offset,across)/depth
            };
        }
        int Band(float h)=>Mathf.Clamp(Mathf.FloorToInt((h-bottom)/unit),0,count-1);
        // A strip is the intersection of a triangle and two parallel planes.
        // Two further clips by the seam planes give at most seven vertices.
        var a=new Vertex[12];var b=new Vertex[12];var strip=new Vertex[12];
        var loFace=new Vertex[12];var hiFace=new Vertex[12];
        for(int i=0;i<idx.Length;i+=3){
            Vertex v0=vertices[idx[i]],v1=vertices[idx[i+1]],v2=vertices[idx[i+2]];
            float low=Mathf.Min(v0.h,Mathf.Min(v1.h,v2.h));
            float high=Mathf.Max(v0.h,Mathf.Max(v1.h,v2.h));
            int dest=Band(low-unit*.33f);
            if(dest==Band(high+unit*.33f)){
                parts[dest].Triangle(v0,v1,v2);
                continue;
            }
            int start=Mathf.Min(folds-1,(int)Mathf.Min(v0.u,Mathf.Min(v1.u,v2.u)));
            int end=Mathf.Min(folds-1,(int)Mathf.Max(v0.u,Mathf.Max(v1.u,v2.u)));
            a[0]=v0;a[1]=v1;a[2]=v2;
            int len=3;
            for(int k=start;k<=end&&len>=3;k++){
                int n;
                if(k==end){n=len;Array.Copy(a,strip,n);}
                else {
                    Divide(a,len,k+1,null,strip,out n,b,out len);
                    (a,b)=(b,a);
                }
                if(n<3)continue;
                float min=float.PositiveInfinity,max=float.NegativeInfinity;
                for(int j=0;j<n;j++){
                    float h=strip[j].h+=strip[j].u==k+1?profile[k+1]:Mathf.Lerp(profile[k],profile[k+1],strip[j].u-k);
                    min=Mathf.Min(min,h);max=Mathf.Max(max,h);
                }
                int band=Band(min),last=Band(max);
                while(band<last&&n>=3){
                    Divide(strip,n,bottom+(band+1)*unit,seams[band],loFace,out int below,hiFace,out n);
                    parts[band++].Polygon(loFace,below);
                    (strip,hiFace)=(hiFace,strip);
                }
                if(n>=3)parts[band].Polygon(strip,n);
            }
        }
        bool gap=false;
        for(int i=0;i<count;i++)gap|=parts[i].Empty;
        if(gap)Redistribute(parts,vertices,idx);
        else for(int i=0;i<seams.Length;i++)seams[i].Seal(parts[i],parts[i+1],across);
        var meshes=new Mesh[count];
        for(int i=0;i<count;i++)meshes[i]=parts[i].Finish(source.name+" · "+(i+1));
        return meshes;
    }

    // A disconnected exhibit can have a completely empty height interval.
    // Partition its visible faces by centre height without duplicating geometry.
    static void Redistribute(Part[] parts,Vertex[] vertices,int[] indices){
        int count=parts.Length;
        var tris=new List<(Vertex a,Vertex b,Vertex c)>(Mathf.Max(indices.Length/3,count));
        for(int i=0;i<indices.Length;i+=3)
            tris.Add((vertices[indices[i]],vertices[indices[i+1]],vertices[indices[i+2]]));
        for(int i=0;tris.Count<count;i++){
            var t=tris[i];
            var mid=Vertex.Lerp(t.a,t.b,.5f);
            tris[i]=(t.a,mid,t.c);
            tris.Add((mid,t.b,t.c));
        }
        tris.Sort((x,y)=>(x.a.h+x.b.h+x.c.h).CompareTo(y.a.h+y.b.h+y.c.h));
        for(int i=0;i<count;i++)parts[i]=new Part(indices.Length/count+3);
        for(int i=0;i<tris.Count;i++){
            var t=tris[i];
            parts[(int)((long)i*count/tris.Count)].Triangle(t.a,t.b,t.c);
        }
    }
}
