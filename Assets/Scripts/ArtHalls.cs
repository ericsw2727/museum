using UnityEngine;

// Sculptures for two wings. The wall colours and captions are supplied by the hall.
public static class ArtHalls
{
    const int Ink=0x223248, Iron=0x475870, Brass=0xd79935, Gold=0xffcb39,
        Sun=0xffe582, Cream=0xfff3db, Coral=0xff573c, Mint=0x47d9b4, Azure=0x2061dc,
        Pink=0xff7697, Violet=0x7556e2;
    static readonly int[] Water={0x1184bf,0x3ac5df,0x88e7fb,0xcdfbff,0xf3ffff};
    static readonly int[] Wine={0x752272,0xb50942,0xff264e,0xff6972,0xffcdb8};
    static readonly int[] Purple={0x432094,0x7538c3,0xa359ea,0xcc89fd,0xf6d9ff};
    static readonly int[] Green={0x034655,0x047c62,0x03b585,0x1ae6a4,0x9affca};
    static readonly int[] Paint={Coral,Gold,Azure,Mint,Violet,Pink};

    public static void Build(HallMesh m,int theme,int index) {
        var finish=m.Finish;
        m.Finish=HallMesh.Surface.Solid;
        switch((theme-6)*6+index){
            case 0: Cave(m);break;
            case 1: Emerald(m);break;
            case 2: Lode(m);break;
            case 3: Cluster(m);break;
            case 4: Ice(m);break;
            case 5: Ruby(m);break;
            case 6: Tower(m);break;
            case 7: Orbit(m);break;
            case 8: Wind(m);break;
            case 9: Balance(m);break;
            case 10: Wave(m);break;
            case 11: Bloom(m);break;
        }
        m.Finish=finish;
    }

    static Vector3 Rad(float a)=>new(Mathf.Cos(a),0,Mathf.Sin(a));
    static Vector3 Disk(float a)=>new(Mathf.Cos(a),Mathf.Sin(a),0);
    static void Bed(HallMesh m,int rock,int rim){
        m.Frustum(new(0,.19f,0),1.751f,1.552f,.38f,rock,10);
        for(int i=0;i<13;i++){
            float r=i%3==0?.67f:.506f;
            m.Ball(Rad(i*2*Mathf.PI/13)*1.422f+Vector3.up*.316f,
                new(.923f,r*.87f,.85f),i%3==0?rock:rim,Quaternion.Euler(0,i*169,0),6);
        }
    }

    // Six distinct colour bands across a prismatic shard. Double taper on raw corundum.
    static void Point(HallMesh m,Vector3 a,Vector3 b,float radius,int[] colours,bool blunt=false) {
        Quaternion q=Quaternion.FromToRotation(Vector3.up,b-a);
        Vector3 At(int i,int level) {
            float t=level==0?0:level==1?.36f:level==2?(blunt?.89f:.713f):1;
            float r=level==0?.82f:level==1?1:level==2?.887f:blunt?.615f:0f;
            return Vector3.Lerp(a,b,t)+q*Rad(i*Mathf.PI/3)*(radius*r);
        }
        for(int i=0;i<6;i++){
            int k=i%3;
            m.Tri(a,At(i,0),At(i+1,0),colours[0]);
            for(int j=0;j<3;j++){
                var p=At(i,j);var r=At(i+1,j);
                var s=At(i+1,j+1);var t=At(i,j+1);
                m.Tri(p,r,s,colours[k+j]);
                if(j<2||blunt)m.Tri(p,s,t,colours[(k+1)%3+j]);
            }
            if(blunt)m.Tri(b,At(i+1,3),At(i,3),colours[i%2+2]);
        }
    }

    static void Cave(HallMesh m) {
        Bed(m,0x293c5a,0x576487);
        const int L=18;
        Vector3 pivot=new(0,2.155f,.04f);
        Vector3 P(int i,int band) {
            float a=i*2f*Mathf.PI/L;
            float r=band==0?.57f:band==1?.965f:band==2?1:band==3?.814f:band==4?.756f:.45f;
            float z=band==0?1.102f:band==1?.49f:band==2?-.398f:band==3?-.47f:band==4?-.376f:.532f;
            r*=1+.046f*Mathf.Sin(a*5)+.029f*Mathf.Sin(3*a+band);
            return pivot+new Vector3(Mathf.Cos(a)*1.791f*r,Mathf.Sin(a)*1.987f*r,z);
        }
        int[] crust={0x26395c,0x465179,0xb8cbea,0xe8f9ff,0x215178,0x163153};
        for(int i=0;i<L;i++){
            for(int j=0;j<5;j++)
                m.Quad(P(i,j),P(i+1,j),P(i+1,j+1),P(i,j+1),crust[j]);
            m.Tri(P(i,0),P(i+1,0),pivot+Vector3.forward*1.135f,Ink);
            m.Tri(P(i,5),P(i+1,5),pivot+Vector3.forward*.76f,crust[5]);
            for(int j=0;j<3;j++){
                var root=Vector3.Lerp(P(i,4),P(i,5),j*.35f);
                var direction=(pivot-root).normalized;
                float h=.415f+.175f*Mathf.Sin(i*17+j*3);
                Point(m,root-direction*.07f,root+direction*h-Vector3.forward*.38f,.186f,Water);
            }
        }
        for(int i=-3;i<=3;i++)
            Point(m,new(i*.263f,.239f,-.836f),new(i*.406f,.879f+.176f*Mathf.Cos(i*4),-1.074f),.238f,Water);
    }

    static void Emerald(HallMesh m) {
        // Large emerald cut on a brass display cradle. Alternating facets on the bevels.
        var origin=new Vector3(0,2.391f,0);
        var tilt=Quaternion.Euler(8,-9,-15);
        Vector3[] shape={new(-.802f,1.806f,0),new(.802f,1.806f,0),new(1.361f,1.22f,0),
            new(1.361f,-1.22f,0),new(.802f,-1.806f,0),new(-.802f,-1.806f,0),
            new(-1.361f,-1.22f,0),new(-1.361f,1.22f,0)};
        float[] scales={.22f,.748f,.979f,1,.949f,.809f,.623f};
        float[] depth={.873f,.521f,.078f,-.087f,-.203f,-.417f,-.558f};
        Vector3 P(int i,int j)=>origin+tilt*(shape[i%8]*scales[j]+Vector3.forward*depth[j]);
        for(int i=0;i<8;i++){
            for(int j=0;j<6;j++){
                var p=P(i,j);var q=P(i+1,j);var r=P(i+1,j+1);var s=P(i,j+1);
                m.Tri(p,q,r,Green[(i+j*2)%5]);
                m.Tri(p,r,s,Green[(i+j*2+1)%5]);
            }
            m.Tri(P(i,0),P(i+1,0),origin+tilt*Vector3.forward,Green[i%2]);
            m.Tri(P(i,6),P(i+1,6),origin-tilt*(Vector3.forward*.616f),Green[i%2+1]);
        }
        m.Cyl(new(0,.114f,0),1.41f,.228f,Ink,24);
        m.Cyl(new(0,.241f,0),1.332f,.061f,Gold,24);
        for(int s=-1;s<=1;s+=2){
            m.Rod(new(s*.732f,.23f,0),new(s*.941f,1.152f,.10f),.088f,Brass);
            m.Rod(new(s*.829f,.641f,0),new(s*.79f,1.065f,-.546f),.068f,Gold);
            m.Ball(new(s*.79f,1.065f,-.546f),new(.194f,.194f,.194f),Sun);
        }
    }

    static void Lode(HallMesh m) {
        Bed(m,Ink,Iron);
        // Gold veins wind through a dark fractured rock face, with protruding cubic pyrites.
        Vector3 P(int layer,int j) {
            float t=layer/10f;
            float w=1.69f-.67f*t*t+.105f*Mathf.Sin(3.18f*layer+1.2f);
            float split=.438f*Mathf.Sin(layer*1.377f)-.187f+.53f*t;
            float x=j==0||j==7?-w:j==1||j==6?split-.148f:j==2||j==5?split+.136f:w;
            float z=j==0||j==3?-.47f:j==1||j==2?-.906f:.677f;
            return new Vector3(x,.208f+t*3.73f+.164f*Mathf.Cos(j*3f),z+.11f*Mathf.Cos(layer*2+j));
        }
        for(int layer=0;layer<10;layer++){
            for(int j=0;j<8;j++){
                int k=(j+1)%8;
                bool ore=j==1||j==5;
                m.Tri(P(layer,j),P(layer,k),P(layer+1,j),ore?Gold:(layer+j)%2==0?Ink:0x454057);
                m.Tri(P(layer+1,j),P(layer,k),P(layer+1,k),ore?Sun:Iron);
            }
            var p=(P(layer,1)+P(layer,2))*.5f;
            var rotation=Quaternion.Euler(29+layer*8,27*layer,46*layer);
            m.Box(p,new(.362f,.421f,.367f),layer%2==0?Gold:Brass,rotation);
            if(layer%3==1)
                m.Rod(p,P(layer+1,layer%2==0?3:0),.052f,Gold,5);
        }
        for(int j=0;j<3;j++)
            m.Quad(P(10,j),P(10,j+1),P(10,6-j),P(10,7-j),j==1?Gold:Iron);
        for(int i=0;i<12;i++){
            float size=.26f+.164f*Mathf.Sin(i*5);
            m.Box(Rad(i*2*Mathf.PI/12)*1.483f+Vector3.up*.509f,Vector3.one*size,
                i%2==1?Sun:Gold,Quaternion.Euler(36,i*31,i*91));
        }
    }

    static void Cluster(HallMesh m){
        Bed(m,0x493467,0x745985);
        Point(m,new(-.24f,.294f,.259f),new(.382f,4.508f,.327f),.778f,Purple);
        for(int i=0;i<7;i++){
            var v=Rad(i*2*Mathf.PI/7);
            float height=2.743f+.525f*Mathf.Sin(i*4)+.32f*v.z;
            Point(m,v*.654f+Vector3.up*.29f,v*1.56f+Vector3.up*height,.476f,Purple);
        }
        for(int i=0;i<15;i++){
            var v=Rad(i*2*Mathf.PI/15);
            Point(m,v*1.22f+Vector3.up*.27f,v*1.696f+Vector3.up*(1.143f+.291f*Mathf.Sin(i*13)),.297f,Purple);
        }
    }

    static void Ice(HallMesh m){
        m.Frustum(new(0,.142f,0),1.466f,1.15f,.284f,0x429abb,12);
        m.Frustum(new(0,.305f,0),1.15f,.938f,.067f,Cream,12);
        m.Rod(new(0,.317f,0),new(0,1.056f,0),.091f,Water[0]);
        Vector3 center=new(0,2.355f,0);
        for(int i=0;i<6;i++){
            var turn=Quaternion.Euler(0,0,i*60);
            Vector3 P(float x,float y,float z=0)=>center+turn*new Vector3(x,y,z);
            Point(m,center,P(0,2.162f),.214f,Water);
            m.Rod(P(0,.681f),P(.591f,.341f),.077f,Water[3],6);
            for(int side=-1;side<=1;side+=2){
                Point(m,P(0,1.012f),P(side*.561f,1.60f),.142f,Water);
                Point(m,P(0,1.408f),P(side*.32f,1.762f),.091f,Water);
                Point(m,P(0,.456f),P(side*.434f,.821f,-.084f),.093f,Water);
            }
        }
        Point(m,center,center-Vector3.forward*.591f,.499f,Water);
        Point(m,center,center+Vector3.forward*.591f,.499f,Water);
    }

    static void Ruby(HallMesh m){
        Bed(m,0xbca498,0xebd0b3);
        Point(m,new(.389f,.47f,.04f),new(-.643f,3.948f,.061f),1.085f,Wine,true);
        Point(m,new(.384f,.481f,.12f),new(1.362f,2.871f,.409f),.747f,Wine,true);
        Point(m,new(-.539f,.388f,-.552f),new(-1.231f,2.061f,-.539f),.578f,Wine,true);
        for(int i=0;i<18;i++){
            var v=Rad(i*2*Mathf.PI/18);
            float h=1.041f+.29f*Mathf.Cos(i*8);
            Point(m,v*1.058f+Vector3.up*.277f,v*1.547f+Vector3.up*h,.341f,i%3==0?Wine:Water,true);
        }
    }

    static void Tower(HallMesh m) {
        // A stack of colourful blocks, with windows through every other layer.
        m.Cyl(new(0,.159f,0),1.573f,.318f,Azure,32);
        for(int i=0;i<4;i++){
            var spin=Quaternion.Euler(0,i*33-12,0);
            float y=.323f+i*.956f;
            float w=1.36f-i*.135f;
            Vector3 P(float x,float h,float z)=>new Vector3(0,y,0)+spin*new Vector3(x,h,z);
            int col=Paint[(i*5)%6];
            m.Box(P(0,.136f,0),new(2*w+.341f,.29f,1.37f),col,spin);
            m.Box(P(-w*.792f,.613f,0),new(.428f,.686f,1.372f),col,spin);
            m.Cyl(P(w*.731f,.613f,0),.344f,.686f,Paint[i+1],16);
            m.Ball(P(-.063f,.621f,.239f),new(.602f,.671f,.614f),Paint[i+2]);
        }
        m.Cyl(new(0,4.197f,0),1.135f,.168f,Gold,24);
        m.Ball(new(0,4.301f,0),new(.732f,.587f,.771f),Coral);
    }

    static void Orbit(HallMesh m) {
        m.Cyl(new(0,.11f,0),1.546f,.22f,Ink,32);
        m.Cyl(new(0,.233f,0),1.389f,.045f,Brass,32);
        Vector3 Curve(float t)=>new(1.713f*Mathf.Sin(2*t),2.289f+1.967f*Mathf.Sin(t),.708f*Mathf.Cos(t));
        // Tubular vertical lemniscate. The lobes pass in front of and behind one another.
        Vector3 Skin(float t,int k){
            var tangent=(Curve(t+.021f)-Curve(t-.021f)).normalized;
            var side=Vector3.Cross(tangent,Vector3.forward).normalized;
            var normal=Vector3.Cross(side,tangent);
            float a=k*2f*Mathf.PI/12;
            return Curve(t)+(.161f+.053f*Mathf.Sin(t))*(side*Mathf.Cos(a)+normal*Mathf.Sin(a));
        }
        for(int i=0;i<100;i++){
            float a=i*Mathf.PI/50,b=(i+1)*Mathf.PI/50;
            for(int k=0;k<12;k++)
                m.Quad(Skin(a,k),Skin(a,k+1),Skin(b,k+1),Skin(b,k),
                    k==0||k==6?Sun:i<50?Mint:Azure);
            if(i%10==4)
                m.Ball(Curve(a),Vector3.one*.524f,i%20==4?Coral:Gold,default,14);
        }
        m.Rod(new(0,.217f,0),new(0,.541f,0),.177f,Brass);
    }

    static void Wind(HallMesh m) {
        m.Frustum(new(0,.174f,0),1.255f,.646f,.348f,Azure,12);
        m.Cyl(new(0,1.56f,.38f),.098f,2.529f,Gold);
        m.Rod(new(0,2.494f,.433f),new(0,2.494f,-.301f),.11f,Ink);
        Vector3 center=new(0,2.494f,0);
        for(int i=0;i<6;i++){
            var q=Quaternion.Euler(0,0,60*i+12);
            Vector3 P(float x,float y,float z)=>center+q*new Vector3(x,y,z);
            int color=Paint[i],accent=Paint[(i+1)%6];
            Vector3 a=P(.211f,.994f,.415f),b=P(-.274f,1.933f,.158f);
            Vector3 c=P(-1.282f,1.416f,-.398f),d=P(-.482f,.622f,-.529f);
            m.Tri(center,a,b,color);
            m.Tri(center,b,c,color);
            m.Tri(center,c,d,accent);
            m.Tri(center,d,P(.025f,.115f,-.149f),Cream);
            m.Rod(b,c,.026f,Cream,6);
            m.Rod(center,a,.023f,color,6);
        }
        m.Ball(center-Vector3.forward*.31f,new(.596f,.596f,.425f),Gold);
        m.Ball(center-Vector3.forward*.503f,new(.193f,.193f,.125f),Coral);
    }

    static void Balance(HallMesh m){
        m.Frustum(new(-.413f,.641f,0),.89f,.115f,1.282f,Coral,3);
        m.Ball(new(-.413f,1.338f,0),Vector3.one*.246f,Ink);
        var tilt=Quaternion.Euler(0,0,9);
        m.Box(new(0,1.605f,0),new(3.807f,.175f,.681f),Ink,tilt);
        m.Ball(new(-1.302f,2.115f,0),Vector3.one*1.265f,Gold,default,20);
        m.Cyl(new(.67f,2.016f,0),.434f,.469f,Azure,22);
        m.Cyl(new(.67f,2.364f,0),.974f,.222f,Mint,22);
        var spin=Quaternion.Euler(90,0,0);
        m.Ring(new(.665f,3.366f,0),.828f,.163f,.373f,Coral,36,spin);
        m.Rod(new(.667f,2.484f,0),new(.667f,3.256f,0),.034f,Brass);
        m.Ball(new(.667f,3.333f,0),Vector3.one*.574f,Violet);
        m.Rod(new(-1.471f,4.197f,0),new(1.772f,4.339f,0),.056f,Ink);
        m.Rod(new(-1.29f,4.193f,0),new(-1.29f,3.624f,0),.024f,Ink);
        m.Frustum(new(-1.29f,3.504f,0),.47f,.073f,.452f,Azure,8);
        m.Ball(new(1.771f,4.341f,0),Vector3.one*.279f,Gold);
    }

    static void Wave(HallMesh m){
        // Curved, separated metal slats. Different sinusoidal crests read through one another.
        m.Box(new(0,.117f,0),new(3.624f,.234f,1.965f),Ink);
        for(int layer=0;layer<3;layer++){
            for(int i=0;i<23;i++){
                float u=i/22f,t=u*5.68f+layer*1.89f;
                float height=2.30f+layer*.458f+.986f*Mathf.Sin(t);
                Vector3 P(float v)=>new((u-.5f)*3.334f+.214f*Mathf.Sin(v*4+layer)*v,
                    .218f+height*v,(layer-1)*.602f+.186f*Mathf.Cos(v*6+t));
                int color=layer==0?Azure:layer==1?Mint:Violet;
                for(int k=0;k<9;k++){
                    var start=P(k/9f);var end=P((k+1)/9f);
                    if(k==8)m.Finish=HallMesh.Surface.Light;
                    var q=Quaternion.FromToRotation(Vector3.up,end-start);
                    m.Box((start+end)*.5f,new(.106f,(end-start).magnitude+.021f,.117f),
                        k==8?Sun:k==7?Gold:color,q);
                    m.Finish=HallMesh.Surface.Solid;
                }
            }
        }
    }

    static void Bloom(HallMesh m){
        m.Cyl(new(0,.118f,0),1.141f,.236f,Ink,20);
        m.Frustum(new(0,.487f,0),.683f,.325f,.522f,Gold,14);
        var globe=new Vector3(0,2.199f,0);
        m.Ball(globe,Vector3.one*3.033f,Azure,default,24);
        var orbit=Quaternion.Euler(22,0,23);
        m.Ring(globe,2.094f,.098f,.068f,Gold,48,orbit);
        for(int j=0;j<13;j++){
            float u=(j+.5f)/13f;
            float y=1-2*u;
            var outward=Rad(2.40f*j-.958f)*Mathf.Sqrt(1-y*y)+Vector3.up*y;
            var q=Quaternion.FromToRotation(Vector3.forward,outward);
            var center=globe+outward*1.564f;
            float scale=j%3==0?1:.724f;
            int colour=j%3==0?Coral:j%3==1?Pink:Cream;
            for(int i=0;i<6;i++){
                var spin=q*Quaternion.Euler(0,0,60*i);
                var offset=spin*Vector3.up*(.335f*scale);
                m.Ball(center+offset,new Vector3(.372f,.548f,.222f)*scale,colour,spin,8);
            }
            m.Ball(center+outward*(.103f*scale),Vector3.one*(.426f*scale),Gold,default,8);
        }
        m.Ball(globe+orbit*Rad(-.84f)*2.094f,Vector3.one*.359f,Sun);
    }
}
