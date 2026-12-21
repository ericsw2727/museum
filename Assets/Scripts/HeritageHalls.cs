using UnityEngine;

// Architectural models and the instrument collection. All coordinates are relative
// to the top of a gallery plinth, with the main viewing side towards -Z.
public static class HeritageHalls
{
    public static readonly string[] Names = {
        "궁궐문", "오층석탑", "육각정", "범종각", "단청전", "무지개다리",
        "장구", "대북", "가야금", "편종", "대나무피리", "징"
    };

    const int Lacquer=0xaa372d, Red=0xe35535, Pine=0x175757, Jade=0x3a9979, Mint=0x93d9a1,
        Ink=0x293745, Tile=0x405368, Edge=0x60798a, Stone=0xdbc8ad, Ash=0x9e9286,
        Cream=0xffebbe, Gold=0xffb941, Brass=0xd98c36, Bell=0x708f70, Blue=0x2276a7,
        Wood=0xa8532a, Bark=0x612e25, Honey=0xe99c4e, Skin=0xf7d9a0, InkBlue=0x24386a;

    public static void Build(HallMesh m,int theme,int index)
    {
        switch(theme*6+index){
            case 0: Gate(m); break;
            case 1: Pagoda(m); break;
            case 2: Gazebo(m); break;
            case 3: Belfry(m); break;
            case 4: Palace(m); break;
            case 5: Bridge(m); break;
            case 6: Janggu(m); break;
            case 7: Drum(m); break;
            case 8: Strings(m); break;
            case 9: Bells(m); break;
            case 10: Flutes(m); break;
            case 11: Gong(m); break;
        }
    }

    static Vector3 Polar(int n,int count,float radius,float y) {
        float a=(n+.5f)*2*Mathf.PI/count;
        return new Vector3(Mathf.Sin(a)*radius,y,Mathf.Cos(a)*radius);
    }

    static void Column(HallMesh m,float x,float z,float height,float start=0) {
        m.Cyl(new(x,start+height*.5f,z),.102f,height,Lacquer,10);
        m.Frustum(new(x,start+.092f,z),.166f,.138f,.184f,Stone,8);
        m.Cyl(new(x,start+.20f,z),.12f,.056f,Bark,8);
        float y=start+height;
        m.Cyl(new(x,y-.19f,z),.114f,.07f,Jade,8);
        m.Cyl(new(x,y-.14f,z),.12f,.035f,Gold,8);
        m.Box(new(x,y-.075f,z),new(.31f,.12f,.31f),Pine);
        m.Box(new(x,y+.005f,z),new(.41f,.06f,.39f),Mint);
    }

    // Glazed hip roof. Each rib crosses a shallow concave slope,
    // ending at a raised corner or a small circular tile cap.
    static void Roof(HallMesh m,float y,float size,float rise) {
        m.Box(new(0,y-.11f,0),new(size*1.73f,.18f,size*.96f),Pine);
        m.Box(new(0,y-.085f,0),new(size*1.76f,.035f,size*.98f),Gold);
        for(int i=-5;i<=5;i++) {
            float x=size*i*.14f;
            m.Box(new(x,y-.045f,0),new(.098f,.112f,size*1.143f),Jade);
            for(int s=-1;s<=1;s+=2)
                m.Box(new(x,y-.035f,s*size*.566f),new(.074f,.087f,.05f),i%2==0?Red:Cream);
        }
        for(int side=0;side<4;side++){
            bool front=side%2==0;
            int steps=front?12:6;
            int sign=side<2?1:-1;
            Vector3 At(int i,int j) {
                float u=i*2f/steps-1f,t=j/4f;
                float lift=.128f*u*u;
                float h=y+rise*(t*.39f+t*t*.61f)+Mathf.Lerp(lift,.128f,t);
                float x=size*Mathf.Lerp(1f,.49f,t),z=size*.61f*(1f-t);
                return front?new Vector3(u*x,h,z*sign):new Vector3(x*sign,h,u*z);
            }
            for(int i=0;i<steps;i++) {
                m.Rod(At(i,0),At(i+1,0),.063f,Ink,6);
                for(int j=0;j<4;j++){
                    Vector3 a=At(i,j),b=At(i+1,j),c=At(i+1,j+1),d=At(i,j+1);
                    if(!front && j==3)m.Tri(a,b,At(steps,4),Tile);
                    else m.Quad(a,b,c,d,Tile);
                    if(j<3||front)m.Rod(a,d,i==0?.064f:.021f,i==0?Edge:Ink,6);
                }
                if(i%2==0)m.Ball(At(i,0),new(.087f,.087f,.087f),Stone,default,6);
            }
        }
        m.Rod(new(-size*.54f,y+rise+.14f,0),new(size*.54f,y+rise+.14f,0),.086f,Edge);
        for(int s=-1;s<=1;s+=2) {
            m.Frustum(new(size*.51f*s,y+rise+.224f,0),.092f,.044f,.21f,Ink,8);
            m.Ball(new(size*.51f*s,y+rise+.346f,0),new(.096f,.104f,.096f),Gold,default,6);
        }
    }

    static void Gate(HallMesh m) {
        for(int i=-1;i<=1;i++) {
            float x=i*.99f;
            m.Box(new(x,1.445f,0),new(1f,.305f,1.51f),Stone);
            for(int side=-1;side<=1;side+=2){
                m.Box(new(x+side*.428f,.65f,0),new(.148f,1.3f,1.51f),Stone);
                for(int j=0;j<5;j++){
                    float h=(j+1)*.07f;
                    float gap=Mathf.Sqrt(Mathf.Max(0,.35f*.35f-h*h));
                    m.Box(new(x+side*(.351f+gap)*.5f,.952f+h-.035f,0),
                        new(.351f-gap,.071f,1.51f),j%2==0?Stone:0xc4b49d);
                }
            }
        }
        m.Box(new(0,1.64f,0),new(3.17f,.115f,1.65f),Ash);
        for(int level=0;level<2;level++){
            float y=level==0?1.68f:2.84f,w=level==0?1.19f:.86f;
            m.Box(new(0,y+.32f,0),new(w*2,.61f,.86f),Pine);
            m.Box(new(0,y+.30f,0),new(w*2,.35f,.91f),Red);
            for(int j=-6;j<=6;j++)
                m.Box(new(w*j/6,y+.31f,0),new(.052f,.418f,.96f),Jade);
            for(int s=-1;s<=1;s+=2)
                for(int j=-3;j<=3;j+=2)
                    Column(m,j*w/3f,s*.535f,.804f,y);
            Roof(m,y+.812f,level==0?1.815f:1.57f,level==0?.43f:.54f);
        }
    }

    static void Pagoda(HallMesh m) {
        m.Box(new(0,.10f,0),new(3f,.20f,3f),Ash);
        m.Box(new(0,.302f,0),new(2.56f,.30f,2.56f),Stone);
        m.Box(new(0,.5f,0),new(2.87f,.12f,2.87f),Cream);
        float y=.56f;
        for(int i=0;i<5;i++){
            float w=2.65f-i*.355f,h=.697f-i*.071f;
            m.Box(new(0,y+h*.5f,0),new(w*.506f,h,w*.506f),Stone);
            for(int k=0;k<4;k++){
                var p=Polar(k,4,w*.337f,y+h*.5f);
                m.Box(p,new(.109f,h,.109f),Cream);
            }
            y+=h;
            for(int k=0;k<4;k++){
                float len=w*(.68f+k*.099f);
                m.Box(new(0,y-.147f+k*.046f,0),new(len,.049f,len),k==3?Cream:Ash);
            }
            m.Frustum(new(0,y+.052f,0),w*.69f,w*.416f,.128f,Stone,4,Quaternion.Euler(0,45,0));
            y+=.116f;
        }
        m.Cyl(new(0,y+.298f,0),.045f,.596f,Brass);
        for(int k=0;k<5;k++)
            m.Frustum(new(0,y+.06f+k*.112f,0),.184f-k*.024f,.118f-k*.019f,.094f,k==0?Stone:Gold,8);
        m.Ball(new(0,y+.633f,0),new(.138f,.138f,.138f),Gold);
    }

    static void Gazebo(HallMesh m) {
        var spin=Quaternion.Euler(0,30,0);
        m.Cyl(new(0,.15f,0),1.808f,.3f,Ash,6,spin);
        m.Cyl(new(0,.351f,0),1.735f,.144f,Honey,6,spin);
        m.Cyl(new(0,2.68f,0),1.785f,.151f,Pine,6,spin);
        m.Cyl(new(0,2.771f,0),1.904f,.068f,Mint,6,spin);
        for(int j=0;j<6;j++){
            var pos=Polar(j,6,1.405f,0);
            Column(m,pos.x,pos.z,2.25f,.4f);
            var a=Polar(j,6,1.405f,1.014f);
            var b=Polar(j+1,6,1.405f,1.014f);
            if(j!=2){
                m.Rod(a,b,.061f,Red);
                for(int i=1;i<8;i++){
                    var p=Vector3.Lerp(a,b,i/8f);
                    m.Rod(p,p-Vector3.up*.607f,.032f,Pine);
                }
            }
            var low=Polar(j,6,2.104f,2.898f);
            var next=Polar(j+1,6,2.104f,2.898f);
            m.Rod(low,next,.088f,Edge);
            for(int i=0;i<7;i++){
                var point=Vector3.Lerp(low,next,i/7f);
                var mid=Polar(j,6,.91f,3.259f);
                var join=Vector3.Lerp(mid,Polar(j+1,6,.91f,3.259f),i/7f);
                m.Rod(point,join,i==0?.083f:.025f,Edge);
                m.Rod(join,new(0,4.024f,0),i==0?.065f:.024f,Edge);
            }
            m.Rod(low,low+pos*.079f+Vector3.up*.218f,.049f,Gold);
        }
        m.Frustum(new(0,3.078f,0),2.104f,.91f,.361f,InkBlue,6,spin);
        m.Frustum(new(0,3.64f,0),.91f,.059f,.766f,Tile,6,spin);
        m.Ball(new(0,4.065f,0),new(.274f,.338f,.274f),Gold);
        m.Frustum(new(0,4.29f,0),.068f,.005f,.231f,Brass);
    }
    static void CastBell(HallMesh m,Vector3 origin,float scale){
        void Ring(float y,float bottom,float top,float h,int color) =>
            m.Frustum(origin+Vector3.up*(y*scale),bottom*scale,top*scale,h*scale,color,12);
        Ring(.345f,.393f,.345f,.69f,Bell);
        Ring(.75f,.345f,.215f,.12f,Bell);
        Ring(.099f,.389f,.378f,.081f,Brass);
        Ring(.57f,.36f,.364f,.05f,Brass);
        Ring(.019f,.413f,.406f,.038f,Gold);
        Ring(.805f,.225f,.153f,.072f,Gold);
        for(int i=0;i<6;i++)
            m.Ball(origin+Polar(i,6,.364f,.334f)*scale,new Vector3(.131f,.125f,.13f)*scale,Gold,default,6);
    }

    static void Belfry(HallMesh m) {
        for(int i=0;i<4;i++){
            var a=Polar(i,4,1.55f,0);
            Column(m,a.x,a.z,3.24f);
        }
        m.Box(new(0,3.10f,0),new(2.53f,.127f,.265f),Wood);
        m.Rod(new(0,2.28f,0),new(0,3.11f,0),.084f,Brass);
        CastBell(m,new(0,.46f,0),2.389f);
        for(int i=0;i<16;i++){
            var v=Polar(i,16,.795f,2.006f);
            m.Ball(v,new(.129f,.127f,.125f),Mint,default,6);
        }
        Roof(m,3.27f,1.853f,.776f);
    }

    static void Palace(HallMesh m) {
        m.Box(new(0,.266f,0),new(3.22f,.532f,1.854f),Stone);
        for(int k=0;k<4;k++)
            m.Box(new(0,.067f+.133f*k,-1.538f+.169f*k),new(1.287f,.134f,.245f),k%2==0?Ash:Stone);
        m.Box(new(0,1.811f,0),new(2.616f,2.56f,1.253f),Lacquer);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<4;i++)Column(m,(i-1.5f)*.935f,.817f*s,2.636f,.531f);
            for(int i=-1;i<2;i++) {
                float x=i*.93f;
                m.Box(new(x,1.707f,.662f*s),new(.856f,2.15f,.087f),Pine);
                m.Box(new(x,1.932f,.715f*s),new(.758f,1.41f,.047f),Skin);
                for(int j=-2;j<=2;j++)
                    m.Box(new(x+j*.134f,1.935f,.747f*s),new(.036f,1.458f,.033f),Jade);
                for(int j=-3;j<=3;j++)
                    m.Box(new(x,1.935f+j*.186f,.749f*s),new(.793f,.042f,.035f),Jade);
                m.Box(new(x,.965f,.72f*s),new(.672f,.333f,.045f),Lacquer);
                m.Ball(new(x,1.177f,.753f*s),new(.101f,.101f,.10f),Gold);
            }
        }
        m.Box(new(0,2.918f,0),new(2.927f,.329f,1.371f),Jade);
        for(int i=-4;i<=4;i++)
            m.Box(new(i*.326f,2.921f,0),new(.17f,.17f,1.433f),Gold,Quaternion.Euler(0,0,45));
        Roof(m,3.198f,1.867f,.814f);
    }

    static void Bridge(HallMesh m) {
        m.Cyl(new(0,.062f,0),2.184f,.124f,Blue,32);
        for(int i=0;i<14;i++){
            float a=i*2.4f;
            m.Ball(new(Mathf.Cos(a)*1.466f,.128f,Mathf.Sin(a)*.536f),new(.497f,.06f,.133f),Mint,default,8);
        }
        for(int s=-1;s<=1;s+=2) {
            m.Box(new(s*1.49f,.251f,0),new(.583f,.502f,1.574f),Ash);
            for(int j=0;j<6;j++){
                float x=j*.376f-.94f;
                m.Ball(new(x,.135f,s*(1.14f+.29f*Mathf.Sin(j*3.371f))),
                    new(.37f,.234f,.445f),j%2==0?Jade:Pine,default,8);
                if(j%2==0)m.Ball(new(x,.277f,s*(1.14f+.29f*Mathf.Sin(j*3.371f))),new(.2f,.228f,.20f),0xff9d98);
            }
        }
        Vector3 Step(int i)=>new(i*.234f,1.73f-1.208f*i*i/64,0);
        for(int i=-8;i<=8;i++){
            var p=Step(i);
            var ang=Quaternion.Euler(0,0,-i*4.913f);
            m.Box(p,new(.298f,.149f,1.6f),Honey,ang);
            for(int s=-1;s<=1;s+=2){
                var q=p+Vector3.forward*s*.683f;
                if(i%2==0) {
                    m.Rod(q,q+Vector3.up*.609f,.053f,Lacquer);
                    m.Ball(q+Vector3.up*.647f,new(.14f,.143f,.143f),Gold,default,6);
                }
                if(i==8)continue;
                var next=q+Step(i+1)-p;
                m.Rod(q-Vector3.up*.094f,next-Vector3.up*.094f,.126f,Bark);
                m.Rod(q+Vector3.up*.535f,next+Vector3.up*.535f,.057f,Red);
            }
        }
    }

    static void Janggu(HallMesh m) {
        Quaternion cross=Quaternion.Euler(0,0,90);
        for(int s=-1;s<=1;s+=2) {
            m.Box(new(.905f*s,.106f,0),new(.518f,.212f,1.92f),Bark);
            for(int d=-1;d<=1;d+=2)
                m.Rod(new(.915f*s,.124f,.749f*d),new(.915f*s,1.351f,-.43f*d),.106f,Wood);
            m.Frustum(new(s*.918f,1.778f,0),s>0?.965f:.266f,s>0?.266f:.965f,1.488f,Lacquer,20,cross);
            m.Cyl(new(s*1.609f,1.778f,0),1.039f,.104f,Gold,24,cross);
            m.Cyl(new(s*1.678f,1.778f,0),.984f,.068f,Skin,24,cross);
        }
        m.Cyl(new(0,1.778f,0),.263f,.427f,Bark,12,cross);
        Vector3 Loop(int i) {
            float a=i*Mathf.PI/10;
            return new Vector3(i%2==0?-1.601f:1.601f,1.778f+Mathf.Sin(a)*1.022f,Mathf.Cos(a)*1.022f);
        }
        for(int i=0;i<20;i++){
            var a=Loop(i);var b=Loop(i+1);
            m.Rod(a,b,.025f,Cream,6);
            m.Rod(Vector3.Lerp(a,b,.40f),Vector3.Lerp(a,b,.49f),.061f,i%2==0?Blue:Jade);
            m.Ball(a,new(.095f,.096f,.10f),Brass,default,6);
        }
        m.Rod(new(-1.727f,2.79f,-.225f),new(1.681f,2.79f,.462f),.058f,Honey);
        m.Ball(new(1.696f,2.804f,.462f),new(.291f,.282f,.283f),Bark);
    }

    static void Drum(HallMesh m) {
        var vertical=Quaternion.Euler(90,0,0);
        for(int s=-1;s<=1;s+=2){
            m.Box(new(s*.81f,.125f,0),new(.65f,.25f,1.975f),Bark);
            m.Rod(new(s*1.039f,.153f,0),new(-s*.588f,.984f,0),.138f,Pine);
        }
        m.Cyl(new(0,2.41f,0),1.583f,1.387f,Lacquer,32,vertical);
        for(int i=0;i<28;i++){
            var p=Polar(i,28,1.582f,0);
            m.Rod(new(p.x,p.z+2.41f,-.602f),new(p.x,p.z+2.41f,.602f),.036f,Red);
        }
        for(int s=-1;s<=1;s+=2){
            Vector3 Face(float x,float y,float z)=>new(x,2.41f+y,s*z);
            m.Cyl(Face(0,0,.636f),1.61f,.134f,Brass,36,vertical);
            m.Cyl(Face(0,0,.716f),1.537f,.062f,Skin,36,vertical);
            m.Cyl(Face(0,0,.751f),1.25f,.017f,Pine,36,vertical);
            m.Cyl(Face(0,0,.766f),1.178f,.019f,Cream,36,vertical);
            for(int k=0;k<36;k++){
                var p=Polar(k,36,1.42f,0);
                m.Ball(Face(p.x,p.z,.745f),new(.113f,.113f,.091f),Gold,default,6);
            }
            for(int i=0;i<40;i++){
                float x0=i*.05f-1,x1=x0+.05f;
                float Y(float x)=>Mathf.Sqrt(Mathf.Max(0,1-x*x));
                float S(float x)=>Mathf.Sign(x)*Mathf.Sqrt(Mathf.Max(0,.25f-Mathf.Pow(Mathf.Abs(x)-.5f,2)));
                for(int d=-1;d<=1;d+=2)
                    m.Quad(Face(x0,d*Y(x0),.79f),Face(x1,d*Y(x1),.79f),
                        Face(x1,S(x1),.79f),Face(x0,S(x0),.79f),d==1?Red:InkBlue);
            }
        }
    }
    static void Strings(HallMesh m) {
        var q=Quaternion.Euler(16,0,-13);
        Vector3 P(float x,float y,float z)=>new Vector3(0,2.176f,0)+q*new Vector3(x,y,z);
        m.Box(new(-.38f,.074f,-.421f),new(2.05f,.148f,1.62f),Bark);
        m.Box(new(.20f,.847f,.21f),new(.22f,1.604f,.28f),Wood);
        m.Rod(new(.20f,1.593f,.21f),P(.32f,-.63f,.092f),.095f,Wood);
        m.Box(P(0,0,0),new(1.43f,4.045f,.295f),Honey,q);
        m.Box(P(0,0,-.15f),new(1.263f,3.85f,.071f),0xf5c16b,q);
        for(int s=-1;s<=1;s+=2){
            m.Box(P(s*.709f,0,0),new(.058f,4.054f,.329f),Bark,q);
            m.Box(P(0,1.907f*s,-.031f),new(1.461f,.239f,.336f),Wood,q);
            m.Box(P(0,1.779f*s,-.238f),new(1.412f,.116f,.143f),Bark,q);
            m.Box(P(0,1.877f*s,-.221f),new(1.439f,.042f,.072f),Gold,q);
        }
        for(int i=0;i<12;i++){
            float x=(i-5.5f)*.107f,y=(i-5.5f)*.145f;
            m.Box(P(x,y,-.262f),new(.082f,.114f,.176f),Bark,q);
            m.Rod(P(x,-1.8f,-.308f),P(x,y,-.365f),.011f,Cream,6);
            m.Rod(P(x,y,-.365f),P(x,1.82f,-.308f),.011f,Cream,6);
            m.Ball(P(x,1.894f,-.248f),new(.075f,.075f,.101f),Gold,q,6);
            m.Rod(P(x,-1.794f,-.303f),P(x*.76f,-2.068f,-.207f),.026f,i%2==0?Red:Blue);
        }
    }

    static void Frame(HallMesh m){
        for(int s=-1;s<=1;s+=2){
            float x=s*1.681f;
            m.Box(new(x,.119f,0),new(.551f,.238f,1.62f),Pine);
            Column(m,x,0,3.984f,.189f);
            for(int d=-1;d<=1;d+=2){
                m.Rod(new(x,.282f,d*.616f),new(x,.771f,0),.075f,Jade);
                m.Rod(new(x,3.29f,0),new(x+d*.431f,3.881f,0),.057f,Jade);
            }
            m.Rod(new(x,4.013f,0),new(x*1.222f,4.351f,0),.121f,Red);
            m.Ball(new(x*1.222f,4.351f,0),new(.217f,.237f,.217f),Gold);
        }
        m.Box(new(0,3.925f,0),new(4.186f,.192f,.35f),Pine);
        m.Box(new(0,4.055f,0),new(4.284f,.098f,.377f),Jade);
        for(int i=-6;i<=6;i++)
            m.Box(new(i*.244f,3.922f,0),new(.116f,.116f,.381f),i%2==0?Gold:Mint,Quaternion.Euler(0,0,45));
    }

    static void Bells(HallMesh m) {
        Frame(m);
        m.Box(new(0,2.207f,0),new(3.646f,.175f,.225f),Jade);
        m.Box(new(0,.59f,0),new(3.646f,.163f,.225f),Pine);
        for(int j=0;j<2;j++)
            for(int i=0;i<8;i++){
                float x=(i-3.5f)*.373f,y=1.202f+j*1.642f;
                m.Rod(new(x,y,0),new(x,y+.91f,0),.032f,Gold);
                CastBell(m,new(x,y,0),.42f);
                m.Cyl(new(x,y+.546f,0),.066f,.139f,Red,8);
                m.Cyl(new(x,y+.691f,0),.061f,.101f,Gold,8);
            }
    }

    static void Flutes(HallMesh m) {
        m.Box(new(0,.136f,0),new(3.514f,.272f,1.241f),Bark);
        m.Box(new(0,.298f,0),new(3.407f,.075f,1.176f),Gold);
        for(int i=-2;i<=2;i++){
            var q=Quaternion.Euler(0,0,-i*6);
            float h=3.964f-.48f*Mathf.Abs(i);
            Vector3 P(float y,float z)=>new Vector3(i*.531f,.329f,0)+q*new Vector3(0,y,z);
            m.Cyl(P(h*.5f,0),.191f,h,i%2==0?Honey:0xe6b557,14,q);
            m.Cyl(P(h,0),.143f,.016f,Bark,14,q);
            for(int j=0;j<5;j++){
                float y=.067f+j*(h-.134f)*.25f;
                m.Cyl(P(y,0),.209f,.083f,Bark,14,q);
                m.Cyl(P(y-.008f,0),.215f,.033f,Brass,14,q);
            }
            for(int j=0;j<6;j++)
                m.Ball(P(h*(.204f+.071f*j),-.184f),new(.124f,.127f,.029f),Ink,q,8);
            m.Ball(P(h*.837f,-.183f),new(.159f,.19f,.028f),Bark,q,8);
            m.Cyl(P(h*.704f,0),.20f,.143f,i%2==0?Pine:Red,14,q);
        }
    }

    static void Gong(HallMesh m) {
        Frame(m);
        var q=Quaternion.Euler(90,0,0);
        for(int i=-1;i<=1;i+=2){
            m.Rod(new(i*.536f,3.258f,0),new(i*.736f,3.87f,0),.046f,Red);
            m.Ball(new(i*.65f,3.594f,0),new(.117f,.15f,.117f),Gold);
        }
        m.Cyl(new(0,2.034f,0),1.416f,.297f,Brass,40,q);
        m.Cyl(new(0,2.034f,-.16f),1.363f,.096f,Gold,40,q);
        m.Cyl(new(0,2.034f,-.22f),1.118f,.036f,0xe99c39,40,q);
        m.Cyl(new(0,2.034f,-.241f),1.076f,.029f,0xffc85b,40,q);
        m.Ball(new(0,2.034f,-.255f),new(.786f,.786f,.339f),Brass,default,20);
        m.Rod(new(1.373f,.707f,-.613f),new(.432f,1.629f,-.751f),.078f,Wood);
        m.Ball(new(.432f,1.629f,-.751f),new(.441f,.466f,.446f),Red);
        m.Rod(new(1.373f,.707f,-.613f),new(1.562f,.311f,-.715f),.059f,Pine);
        m.Rod(new(1.373f,.707f,-.613f),new(1.254f,.23f,-.637f),.047f,Gold);
        m.Rod(new(1.373f,.707f,-.613f),new(1.665f,.883f,0),.046f,Brass);
    }
}
