using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Flat, vertex-coloured geometry. One mesh and one material per room instead of
// creating GameObjects for all the pieces of woodwork, fixtures and sculptures.
public sealed class HallMesh
{
    readonly List<Vector3> vertices=new(18000), normals=new(18000);
    readonly List<int> indices=new(28000);
    readonly List<Color32> colours=new(18000);
    Vector3 origin;
    float scale=1;
    public int Triangles=>indices.Count/3;
    Quaternion frame=Quaternion.identity;
    public enum Surface : byte { Solid=255, Light=200, Timber=150, Paving=100, Sky=50 }
    public Surface Finish;
    public HallMesh(){ Finish=Surface.Solid; }

    public void Frame(Vector3 position,float yaw=0,float size=1){
        origin=position;scale=size;frame=Quaternion.Euler(0,yaw,0);
    }
    public Vector3 Point(Vector3 v)=>origin+frame*(v*scale);
    public Quaternion Rotation=>frame;

    void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,bool quad){
        Vector3 n=frame*Vector3.Cross(b-a,c-a).normalized;
        if(n.sqrMagnitude<.1f)return;
        int k=vertices.Count;
        var tint=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,(byte)Finish);
        vertices.Add(Point(a));vertices.Add(Point(b));vertices.Add(Point(c));
        normals.Add(n);normals.Add(n);normals.Add(n);
        colours.Add(tint);colours.Add(tint);colours.Add(tint);
        indices.Add(k);indices.Add(k+1);indices.Add(k+2);
        if(!quad)return;
        vertices.Add(Point(d));normals.Add(n);colours.Add(tint);
        indices.Add(k);indices.Add(k+2);indices.Add(k+3);
    }
    public void Tri(Vector3 a,Vector3 b,Vector3 c,int hexColor)=>Face(a,b,c,default,hexColor,false);
    public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int hexColor)=>Face(a,b,c,d,hexColor,true);
    static Quaternion Rot(Quaternion r)=>r.Equals(default(Quaternion))?Quaternion.identity:r;

    public void Box(Vector3 center,Vector3 fullSize,int hexColor,Quaternion rotation=default){
        var q=Rot(rotation);
        Vector3 x=q*Vector3.right*(fullSize.x*.5f),y=q*Vector3.up*(fullSize.y*.5f),
                z=q*Vector3.forward*(fullSize.z*.5f),a=center-z,b=center+z;
        Quad(a-x-y,a-x+y,a+x+y,a+x-y,hexColor);
        Quad(b+x-y,b+x+y,b-x+y,b-x-y,hexColor);
        Quad(a-x+y,b-x+y,b+x+y,a+x+y,hexColor);
        Quad(b-x-y,a-x-y,a+x-y,b+x-y,hexColor);
        Quad(b-x-y,b-x+y,a-x+y,a-x-y,hexColor);
        Quad(a+x-y,a+x+y,b+x+y,b+x-y,hexColor);
    }
    public void Cyl(Vector3 center,float radius,float height,int hexColor,int sides=16,Quaternion rotation=default)
        =>Frustum(center,radius,radius,height,hexColor,sides,rotation);
    public void Frustum(Vector3 center,float bottomRadius,float topRadius,float height,int hexColor,int sides=16,Quaternion rotation=default){
        var q=Rot(rotation);
        var t=q*Vector3.up*(height*.5f);
        var a=center-t;var b=center+t;
        var u=q*Vector3.forward;
        for(int i=1;i<=sides;i++){
            float angle=i*2*Mathf.PI/sides;
            var v=q*new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
            Vector3 p=a+u*bottomRadius,r=a+v*bottomRadius,s=b+v*topRadius,w=b+u*topRadius;
            if(bottomRadius>0)Tri(a,r,p,hexColor);
            if(topRadius>0)Tri(b,w,s,hexColor);
            if(topRadius==0)Tri(p,r,b,hexColor);
            else if(bottomRadius==0)Tri(a,s,w,hexColor);
            else Quad(p,r,s,w,hexColor);
            u=v;
        }
    }
    public void Rod(Vector3 a,Vector3 b,float radius,int hexColor,int sides=8){
        var d=b-a;
        if(d.sqrMagnitude>.0000001f)Cyl((a+b)*.5f,radius,d.magnitude,hexColor,sides,Quaternion.FromToRotation(Vector3.up,d));
    }
    public void Ball(Vector3 center,Vector3 fullSize,int hexColor,Quaternion rotation=default,int sides=12){
        var q=Rot(rotation);
        int rows=Mathf.Max(3,sides/2);
        Vector3 At(int j,int i){
            float angle=i*2*Mathf.PI/sides;
            float lat=(j/(float)rows-.5f)*Mathf.PI;
            float d=Mathf.Cos(lat);
            Vector3 n=new(Mathf.Sin(angle)*d,Mathf.Sin(lat),Mathf.Cos(angle)*d);
            return center+q*Vector3.Scale(n,fullSize)*.5f;
        }
        for(int j=0;j<rows;j++){
            var a=At(j,0);var b=At(j+1,0);
            for(int i=1;i<=sides;i++){
                var p=At(j,i);var r=At(j+1,i);
                if(j==0)Tri(a,r,b,hexColor);
                else if(j==rows-1)Tri(a,p,b,hexColor);
                else Quad(a,p,r,b,hexColor);
                a=p;b=r;
            }
        }
    }

    // Narrow solid inlay ring or rim lying in the local XZ plane.
    public void Ring(Vector3 center,float radius,float width,float h,int color,int count=32,Quaternion rotation=default){
        Quaternion q=Rot(rotation);
        float len=2*radius*Mathf.Tan(Mathf.PI/count);
        for(int i=0;i<count;i++){
            var r=q*Quaternion.Euler(0,i*360f/count,0);
            Box(center+r*Vector3.forward*radius,new(len+width*.18f,h,width),color,r);
        }
    }
    public Mesh FinishMesh(string name,bool readable=false){
        var m=new Mesh{name=name,indexFormat=vertices.Count>=65535?IndexFormat.UInt32:IndexFormat.UInt16};
        m.SetVertices(vertices);m.SetNormals(normals);m.SetColors(colours);
        m.SetTriangles(indices,0);
        m.UploadMeshData(!readable);
        vertices.Clear();indices.Clear();normals.Clear();colours.Clear();
        Frame(default);Finish=Surface.Solid;
        return m;
    }
}
