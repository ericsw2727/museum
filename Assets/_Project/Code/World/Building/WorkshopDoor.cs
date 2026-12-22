using UnityEngine;
using UnityEngine.Rendering;

// The leaves retract into the existing jambs between 01 and the north lobby.
// Both sides of each leaf carry half of the same sun-and-mountain inlay.
public sealed class WorkshopDoor
{
    const float Width=2.11f, Height=3.71f, Z=MuseumPlan.Entry+.04f;
    const int Ink=0x123a40, Jade=0x21726c, Brass=0xf2b552, Light=0xffe8a7;
    readonly Transform left, right;
    readonly Material finish;
    readonly Mesh panel;

    public WorkshopDoor(Transform parent)
    {
        finish=new Material(Resources.Load<Shader>("GrandHall"));
        var m=new HallMesh();
        m.Box(new(Width*.5f,Height*.5f,0),new(Width,Height,.114f),Ink);
        Inlay(m,1);
        Inlay(m,-1);
        panel=m.FinishMesh("산수문 금박 미닫이");
        left=Leaf(parent,180);
        right=Leaf(parent,0);
        SetOpen(0);
    }

    Transform Leaf(Transform parent,float yaw)
    {
        var obj=new GameObject("중앙 대회랑 자동문");
        obj.transform.SetParent(parent,false);
        obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
        obj.AddComponent<MeshFilter>().sharedMesh=panel;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=finish;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        var door=obj.AddComponent<BoxCollider>();
        door.center=new(Width*.5f,Height*.5f,0);
        door.size=new(Width+.004f,Height,.228f);
        return obj.transform;
    }

    public void SetOpen(float t)
    {
        float gap=Width*Mathf.Clamp01(t);
        left.localPosition=new(-gap,0,Z);
        right.localPosition=new(gap,0,Z);
        // Once inside the wall, remove both render and collision cost.
        bool visible=gap<Width;
        if(left.gameObject.activeSelf==visible)return;
        left.gameObject.SetActive(visible);
        right.gameObject.SetActive(visible);
    }

    static void Inlay(HallMesh m,int side)
    {
        void Strip(float x,float y,float width,float height,float z,int colour,float roll=0) =>
            m.Box(new(x,y,z*side),new(width,height,.008f),colour,Quaternion.Euler(0,0,roll));

        Strip(1.05f,1.85f,1.96f,3.46f,.06f,Jade);
        Strip(1.05f,1.85f,1.76f,3.26f,.067f,0x175757);
        Strip(.052f,1.85f,.023f,3.7f,.067f,Brass);
        Strip(1.93f,1.85f,.027f,3.29f,.072f,Brass);
        Strip(1.87f,1.85f,.013f,3.16f,.072f,Brass);
        Strip(1.05f,.09f,2.06f,.116f,.072f,0xb97c36);
        Strip(1.05f,.15f,2.06f,.024f,.078f,Light);
        for(int sign=-1;sign<=1;sign+=2){
            float Y(float h)=>1.85f+sign*h;
            Strip(1.049f,Y(1.632f),1.78f,.025f,.074f,Brass);
            Strip(1.034f,Y(1.58f),1.68f,.013f,.074f,Brass);
            Strip(1.72f,Y(1.433f),.30f,.024f,.074f,Brass);
            Strip(1.57f,Y(1.51f),.024f,.17f,.074f,Brass);
            Strip(1.72f,Y(1.285f),.024f,.31f,.074f,Brass);
            Strip(1.80f,Y(1.13f),.17f,.024f,.074f,Brass);
            Strip(1.79f,Y(1.51f),.061f,.061f,.077f,Light,45);
            Strip(.19f,Y(1.273f),.019f,.616f,.074f,Brass);
            Strip(.19f,Y(.958f),.082f,.082f,.076f,Light,45);
        }
        Strip(1.35f,1.85f,.834f,.022f,.077f,Brass);
        Strip(1.31f,1.85f,.149f,.149f,.081f,Brass,45);
        Strip(1.31f,1.85f,.096f,.096f,.085f,Ink,45);
        Strip(1.31f,1.85f,.047f,.047f,.089f,Light,45);

        // Flat concentric semicircles keep the artwork inside the wall pocket.
        Vector3 At(float x,float y,float z)=>new(x,1.85f+y,z*side);
        void Disc(float radius,float y,float depth,int color){
            Vector3 P(int i){
                float a=i*Mathf.PI/32;
                return At(radius*Mathf.Sin(a),y+radius*Mathf.Cos(a),depth);
            }
            for(int i=0;i<32;i++)
                m.Tri(At(0,y,depth),P(i),P(i+1),color);
        }
        Disc(.928f,0,.085f,Brass);
        Disc(.904f,0,.087f,Ink);
        Disc(.843f,0,.089f,Light);
        Disc(.791f,0,.091f,0x103e46);
        for(int i=1;i<=7;i++){
            float a=i*18*Mathf.Deg2Rad;
            float x=Mathf.Sin(a), y=Mathf.Cos(a);
            Strip(.607f*x,.607f*y+1.85f,.014f,.192f,.095f,Brass,-i*18);
        }
        Disc(.34f,.085f,.098f,Light);
        Disc(.313f,.085f,.100f,0xf57837);
        m.Tri(At(0,-.273f,.102f),At(.331f,.219f,.102f),At(.685f,-.273f,.102f),0x5da991);
        m.Tri(At(.231f,.07f,.104f),At(.331f,.22f,.104f),At(.437f,.07f,.104f),Light);
        m.Quad(At(0,.017f,.106f),At(.534f,-.301f,.106f),At(.492f,-.414f,.106f),At(0,-.414f,.106f),Jade);
        Strip(.334f,1.565f,.669f,.035f,.109f,Brass);
        Strip(.246f,1.413f,.493f,.028f,.109f,Light);
        Strip(.135f,1.281f,.271f,.024f,.109f,Brass);
        Strip(.008f,1.85f,.016f,3.69f,.115f,Ink);
    }

    public void Dispose()
    {
        if(left)Object.Destroy(left.gameObject);
        if(right)Object.Destroy(right.gameObject);
        if(panel)Object.Destroy(panel);
        if(finish)Object.Destroy(finish);
    }
}
